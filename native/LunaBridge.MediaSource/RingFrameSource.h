#pragma once

#include <string>
#include <vector>

// Basisname des Rings, wenn nichts anderes gesetzt wird (Spiegel von FrameRing.cs).
// Ein zweiter Quell-CLSID setzt z.B. LunaBridgeFrames2, damit zwei Kameras
// unabhaengig voneinander lesen (siehe dllmain.cpp: kSources[]).
#define LB_DEFAULT_RING_BASE L"LunaBridgeFrames"

class RingFrameReader; // native/common/RingFrameReader.h

// Liest die NV12-Frames, die lunabridge-service in den Shared-Memory-Ring
// schreibt (Layout identisch zu FrameRing.cs). Der eigentliche Leser ist
// RingFrameReader aus native/common/ - dieselbe Klasse benutzt der
// DirectShow-Filter, inklusive Erkennung eines stehenden Rings und
// selbsttaetigem Wechsel auf den Ring, der tatsaechlich geschrieben wird.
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

	// Geometrie des Rings, ohne einen Frame zu lesen: fuer die Aushandlung des
	// Medien-Typs, die VOR dem ersten Frame stattfindet. Oeffnet den Ring bei
	// Bedarf kurz selbst. false = (noch) kein Ring, Aufrufer nutzt seine Vorgabe.
	bool TryGetGeometry(int& width, int& height, int& stride);

	// Anzahl der erfolgreich gelesenen Ring-Frames (Diagnose).
	unsigned long long FrameCount() const;

	// Legt fest, welchen Ring diese Instanz liest (Basisname ohne Namensraum,
	// z.B. L"LunaBridgeFrames2"). Muss VOR dem ersten ReadFrame gesetzt werden.
	// Leerer Name wird ignoriert, damit ein fehlender Parameter nicht versehentlich
	// den Standardring ueberschreibt.
	void SetRingBaseName(const std::wstring& name);

	const std::wstring& RingBaseName() const { return _baseName; }

private:
	RingFrameReader* _reader;
	std::wstring _baseName;
};
