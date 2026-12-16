using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
using LpxApi.launchpad;
using LpxApi.midi;
using LpxApi.windows;
using AppleMidi.WindowsMultimedia.Midi;

namespace LpxApi;

public static class LpxApi
{
    public const string Version = "0.6.0";

    public static long GetDeviceCount(IoType? type = null)
    {
        // TODO
        return 0;
    }

    public static MidiInCaps?[] GetAllInCaps()
    {
        // TODO
        return null;
    }

    public static MidiOutCaps?[] GetAllOutCaps()
    {
        // TODO
        return null;
    }
}