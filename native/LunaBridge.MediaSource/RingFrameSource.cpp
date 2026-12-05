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

bool RingFrameSource::TryGetGeometry(int& width, int& height, int& stride)
{
	width = height = stride = 0;
	if (!_reader)
		return false;
	// Die Medientyp-Aushandlung passiert vor dem ersten Bild; der Dienst hat den
	// Ring aber in aller Regel schon angelegt. Kurz warten, um nicht mit der
	// Vorgabe zu starten, obwohl der Ring gleich danach da ist.
	if (!_reader->IsOpen() && !_reader->Open(1000))
		return false;
	const RingHeader* hdr = _reader->Header();
	if (!hdr || hdr->width <= 0 || hdr->height <= 0 || hdr->stride <= 0)
		return false;
	width = hdr->width;
	height = hdr->height;
	stride = hdr->stride;
	return true;
}
