using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace AppleMidi.WindowsMultimedia.Midi
{
    [NativeMarshalling(typeof(MidiInCapsMarshaller))]
    public struct MidiInCaps
    {
        public ushort Mid { get; init; }
        public ushort Pid { get; init; }
        public uint DriverVersion { get; init; }
        public string szPname { get; init; }
        public uint Support { get; init; }
    }

    [CustomMarshaller(typeof(MidiInCaps), MarshalMode.ManagedToUnmanagedOut, typeof(MidiInCapsMarshaller))]
    [CustomMarshaller(typeof(MidiInCaps), MarshalMode.UnmanagedToManagedIn, typeof(MidiInCapsMarshaller))]
    internal static unsafe class MidiInCapsMarshaller
    {
        internal unsafe struct MidiInCapsUnmanaged
        {
            public ushort Mid;
            public ushort Pid;
            public uint DriverVersion;
            public fixed byte szPname[32];
            public uint Support;
        }

        public static MidiInCaps ConvertToManaged(MidiInCapsUnmanaged unmanaged)
        {
            return new MidiInCaps
            {
                Mid = unmanaged.Mid,
                Pid = unmanaged.Pid,
                DriverVersion = unmanaged.DriverVersion,
                Support = unmanaged.Support,
                szPname = Utf8StringMarshaller.ConvertToManaged(unmanaged.szPname) ?? ""
            };
        }
    }
}
