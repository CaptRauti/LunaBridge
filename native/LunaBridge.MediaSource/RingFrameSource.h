#pragma once

#include <vector>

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

private:
	bool Open(unsigned long timeoutMs);
	void Close();

	HANDLE _hMap;
	const unsigned char* _base;
	SIZE_T _viewSize;
	unsigned long long _frames;
};
