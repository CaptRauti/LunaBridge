#include "pch.h"
#include "RingFrameSource.h"
#include "VcamLog.h"
#include "../common/RingFrameReader.h"

// Der eigentliche Ring-Leser liegt in native/common/RingFrameReader.h und wird
// mit dem DirectShow-Filter geteilt: gleiche Auswahl des Ringnamens, gleiche
// Erkennung eines stehenden Rings, gleicher selbsttaetiger Wechsel auf den
// Ring, der tatsaechlich geschrieben wird.

RingFrameSource::RingFrameSource() :
	_reader(new RingFrameReader(LB_DEFAULT_RING_BASE, &VcamLog)),
	_baseName(LB_DEFAULT_RING_BASE)
{
}

RingFrameSource::~RingFrameSource()
{
	delete _reader;
	_reader = nullptr;
}

unsigned long long RingFrameSource::FrameCount() const
{
	return _reader ? _reader->FrameCount() : 0;
}

void RingFrameSource::SetRingBaseName(const std::wstring& name)
{
	if (name.empty() || name == _baseName)
		return;
	if (_reader)
		_reader->SetBaseName(name.c_str()); // anderer Ring => neu oeffnen
	_baseName = name;
}

bool RingFrameSource::ReadFrame(std::vector<unsigned char>& dest, int& width, int& height, int& stride)
{
	if (!_reader)
	{
		width = height = stride = 0;
		return false;
	}
	return _reader->ReadFrame(dest, width, height, stride);
}
