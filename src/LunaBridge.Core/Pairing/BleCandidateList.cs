namespace LunaBridge.Core.Pairing;

/// <summary>
/// The advertisement candidates seen during one BLE scan.
/// </summary>
/// <remarks>
/// The BE80 service UUID is shared across the Insta360 Luna family, so more than
/// one device answers at once (a second Luna unit, a screen accessory). Selection
/// is therefore by signal strength — the nearest device is the camera you are
/// holding — and a device that turned out not to speak the protocol is skipped for
/// the rest of the session instead of being picked again.
/// </remarks>
public sealed class BleCandidateList
{
    private readonly Dictionary<ulong, Candidate> _byAddress = [];
    private readonly HashSet<ulong> _skipped = [];
    private readonly HashSet<string> _skippedNames = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>A device seen advertising the Luna service.</summary>
    public readonly record struct Candidate(ulong Address, string Name, short Rssi);

    /// <summary>Number of devices seen, including skipped ones.</summary>
    public int Count => _byAddress.Count;

    /// <summary>The number of devices that proved not to be a camera.</summary>
    public int SkippedCount => _skipped.Count;

    /// <summary>
    /// The distinct names seen so far, in sighting order. One physical device can
    /// appear under several addresses (rotating RPA), so names identify devices
    /// more reliably than addresses do.
    /// </summary>
    public IReadOnlyList<string> Names
    {
        get
        {
            var names = new List<string>();
            foreach (var candidate in _byAddress.Values)
            {
                if (candidate.Name.Length > 0
                    && !names.Contains(candidate.Name, StringComparer.OrdinalIgnoreCase))
                {
                    names.Add(candidate.Name);
                }
            }

            return names;
        }
    }

    /// <summary>
    /// Records a sighting; returns true only the first time an address is seen.
    /// The strongest RSSI per device is kept, and a later sighting may fill in a
    /// name an earlier, nameless advertisement did not carry.
    /// </summary>
    public bool Add(ulong address, string name, short rssi)
    {
        if (_byAddress.TryGetValue(address, out var known))
        {
            var better = rssi > known.Rssi;
            var named = name.Length > 0 && known.Name.Length == 0;
            if (better || named)
            {
                _byAddress[address] = known with
                {
                    Rssi = better ? rssi : known.Rssi,
                    Name = name.Length > 0 ? name : known.Name,
                };
            }

            return false;
        }

        _byAddress[address] = new Candidate(address, name, rssi);
        return true;
    }

    /// <summary>Remembers that this address does not speak the Luna protocol.</summary>
    public void Skip(ulong address) => _skipped.Add(address);

    /// <summary>
    /// Remembers that this advertised name does not speak the Luna protocol.
    /// </summary>
    /// <remarks>
    /// A device using rotating Bluetooth addresses (an RPA changes every few
    /// minutes) shows up under a new address but the same name — the address-only
    /// skip list would keep re-trying it. Luna names are serial tails and therefore
    /// unique per device, so skipping by name is safe.
    /// </remarks>
    public void SkipName(string name)
    {
        if (!string.IsNullOrEmpty(name))
        {
            _skippedNames.Add(name);
        }
    }

    /// <summary>The strongest candidate that was neither skipped by address nor by name.</summary>
    public Candidate? Strongest()
    {
        Candidate? best = null;
        foreach (var candidate in _byAddress.Values)
        {
            if (_skipped.Contains(candidate.Address) || _skippedNames.Contains(candidate.Name))
            {
                continue;
            }

            if (best is null || candidate.Rssi > best.Value.Rssi)
            {
                best = candidate;
            }
        }

        return best;
    }
}
