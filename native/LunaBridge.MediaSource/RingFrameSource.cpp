#include "pch.h"
#include "RingFrameSource.h"
#include "VcamLog.h"

// --- Ring-Layout (Spiegel von FrameRing.cs) -------------------------------
static const int kHeaderRegion = 4096;
static const int kRingMagic = 0x3142524C; // 'LBR1'

#pragma pack(push, 1)
struct RingHeader
{
	int magic;            // 0
	int version;          // 4
	int width;            // 8
	int height;           // 12
	int stride;           // 16
	int frameBytes;       // 20
	int slots;            // 24
	int reserved;         // 28
	__int64 writeSeq;     // 32
	__int64 timestampMs;  // 40
	__int64 frameIndex;   // 48
};
#pragma pack(pop)

RingFrameSource::RingFrameSource() :
	_hMap(nullptr),
	_base(nullptr),
	_viewSize(0),
	_frames(0),
	_baseName(LB_DEFAULT_RING_BASE)
{
}

RingFrameSource::~RingFrameSource()
{
	Close();
}

void RingFrameSource::Close()
{
	if (_base)
	{
		UnmapViewOfFile(_base);
		_base = nullptr;
	}
	if (_hMap)
	{
		CloseHandle(_hMap);
		_hMap = nullptr;
	}
	_viewSize = 0;
}

bool RingFrameSource::Open(unsigned long timeoutMs)
{
	const DWORD start = GetTickCount();
	// Namensraum-Praefix je Durchlauf: der Ring wird von einem Dienst in Global\
	// erzeugt; von Hand gestartet liegt er nur in der Sitzung des Erzeugers.
	// Der Basisname ist pro Instanz einstellbar (zwei Kameras => zwei Ringe).
	const std::wstring names[] = { L"Global\\" + _baseName, _baseName };
	for (;;)
	{
		for (int i = 0; i < _countof(names); i++)
		{
			Close();
			HANDLE h = OpenFileMappingW(FILE_MAP_READ, FALSE, names[i].c_str());
			if (!h)
			{
				static bool loggedOpenFail = false;
				if (!loggedOpenFail)
				{
					loggedOpenFail = true;
					VcamLog("RingFrameSource: OpenFileMapping('%S') fehlgeschlagen, GetLastError=%lu "
						"(2 = anderer Namensraum, 5 = DACL)",
						names[i].c_str(), GetLastError());
				}
				continue;
			}

			// Erst einen header-grossen Blick validieren, dann die ganze Region
			// mappen - sonst zeigt _base auf ungueltigen Speicher.
			const RingHeader* probe = (const RingHeader*)MapViewOfFile(h, FILE_MAP_READ, 0, 0, sizeof(RingHeader));
			if (!probe)
			{
				CloseHandle(h);
				continue;
			}

			const bool ours = (probe->magic == kRingMagic && probe->slots > 0 && probe->frameBytes > 0);
			const int probeWidth = probe->width;
			const int probeHeight = probe->height;
			const int probeStride = probe->stride;
			const int probeSlots = probe->slots;
			const int probeMagic = probe->magic;
			SIZE_T need = 0;
			if (ours)
				need = (SIZE_T)((long long)kHeaderRegion + (long long)probe->frameBytes * probe->slots);
			UnmapViewOfFile((LPCVOID)probe);

			if (!ours)
			{
				static bool loggedForeign = false;
				if (!loggedForeign)
				{
					loggedForeign = true;
					VcamLog("RingFrameSource: Mapping '%S' existiert, hat aber Magic 0x%08X statt 0x%08X",
						names[i].c_str(), (unsigned)probeMagic, (unsigned)kRingMagic);
				}
				CloseHandle(h); // existiert, ist aber nicht unser Ring
				continue;
			}

			_hMap = h;
			_base = (const unsigned char*)MapViewOfFile(h, FILE_MAP_READ, 0, 0, need);
			if (!_base)
			{
				CloseHandle(h);
				_hMap = nullptr;
				continue;
			}
			_viewSize = need;
			VcamLog("RingFrameSource: Ring geoeffnet (Name '%S', %dx%d, stride=%d, %d Slots, %llu Bytes)",
				names[i].c_str(), probeWidth, probeHeight, probeStride, probeSlots, (unsigned long long)need);
			return true;
		}

		if (timeoutMs != INFINITE && GetTickCount() - start > timeoutMs)
			return false;
		Sleep(250);
	}
}

bool RingFrameSource::ReadFrame(std::vector<unsigned char>& dest, int& width, int& height, int& stride)
{
	width = height = stride = 0;

	// Bis der Dienst den Ring angelegt hat: einmal pro Frame guenstig erneut versuchen.
	if (!_base && !Open(0))
		return false;

	const RingHeader* hdr = (const RingHeader*)_base;
	if (hdr->magic != kRingMagic || hdr->slots <= 0 || hdr->frameBytes <= 0)
		return false;

	const long long viewNeeded = (long long)kHeaderRegion + (long long)hdr->frameBytes * hdr->slots;
	if (viewNeeded <= 0)
		return false;
	if (_viewSize < (SIZE_T)viewNeeded)
	{
		// Geometrie hat sich geaendert - neu mappen.
		Close();
		if (!Open(0))
			return false;
		hdr = (const RingHeader*)_base;
		if (hdr->magic != kRingMagic || hdr->slots <= 0 || hdr->frameBytes <= 0)
			return false;
	}

	if (dest.size() < (size_t)hdr->frameBytes)
		dest.resize((size_t)hdr->frameBytes);

	// Konsistenter Schnappschuss: writeSeq vor und nach dem Kopieren vergleichen.
	for (int attempt = 0; attempt < 16; attempt++)
	{
		const __int64 s1 = hdr->writeSeq;
		if (s1 == 0)
			return false;

		const int slot = (int)((s1 - 1) % hdr->slots);
		const unsigned char* src = _base + kHeaderRegion + (size_t)slot * hdr->frameBytes;
		memcpy(dest.data(), src, (size_t)hdr->frameBytes);

		if (s1 == hdr->writeSeq)
		{
			width = hdr->width;
			height = hdr->height;
			stride = hdr->stride;
			_frames++;
			return true;
		}
	}
	return false;
}
