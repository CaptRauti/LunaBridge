#pragma once

#include <string>
#include <vector>

// Basisname des Rings, wenn nichts anderes gesetzt wird (Spiegel von FrameRing.cs).
// Ein zweiter Quell-CLSID setzt z.B. LunaBridgeFrames2, damit zwei Kameras
// unabhaengig voneinander lesen (siehe dllmain.cpp: kSources[]).
#define LB_DEFAULT_RING_BASE L"LunaBridgeFrames"

// Liest die NV12-Frames, die lunabridge-service in den Shared-Memory-Ring
// schreibt (Layout identisch zu FrameRing.cs und LunaBridgeVirtualCam.cpp:
// Magic 'LBR1', Header 4096 Bytes, Slots mit stride*height*3/2 Bytes).
//
// Der Ring ist optional: ohne laufenden Dienst bzw. ohne publizierten Frame
// liefert ReadFrame() false und der Aufrufer faellt auf das Testmuster zurueck.
class RingFrameSource
{
public:
	RingFrameSource();
	~RingFrameSource();

	// Kopiert den neuesten vollstaendigen Frame nach dest und meldet die
	// Geometrie. false = kein Ring / noch kein Frame / kein konsistenter Schnappschuss.
	bool ReadFrame(std::vector<unsigned char>& dest, int& width, int& height, int& stride);

	// Anzahl der erfolgreich gelesenen Ring-Frames (Diagnose).
	unsigned long long FrameCount() const { return _frames; }

	// Legt fest, welchen Ring diese Instanz liest (Basisname ohne Namensraum,
	// z.B. L"LunaBridgeFrames2"). Muss VOR dem ersten ReadFrame gesetzt werden.
	// Leerer Name wird ignoriert, damit ein fehlender Parameter nicht versehentlich
	// den Standardring ueberschreibt.
	void SetRingBaseName(const std::wstring& name)
	{
		if (!name.empty() && name != _baseName)
		{
			Close(); // anderen Ring lesen => neu oeffnen
			_baseName = name;
		}
	}

	const std::wstring& RingBaseName() const { return _baseName; }

private:
	bool Open(unsigned long timeoutMs);
	void Close();

	HANDLE _hMap;
	const unsigned char* _base;
	SIZE_T _viewSize;
	unsigned long long _frames;
	std::wstring _baseName;
};
