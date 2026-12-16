using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace AppleMidi.WindowsMultimedia.Midi
{
    [NativeMarshalling(typeof(MidiOutCapsMarshaller))]
    public struct MidiOutCaps
    {
        public ushort Mid { get; init; }
        public ushort Pid { get; init; }
        public uint DriverVersion { get; init; }
        public string szPname { get; init; }
        public ushort Technology { get; init; }
        public ushort Voices { get; init; }
        public ushort Notes { get; init; }
        public ushort ChannelMask { get; init; }
        public uint Support { get; init; }
    }

    [CustomMarshaller(typeof(MidiOutCaps), MarshalMode.ManagedToUnmanagedOut, typeof(MidiOutCapsMarshaller))]
    [CustomMarshaller(typeof(MidiOutCaps), MarshalMode.UnmanagedToManagedIn, typeof(MidiOutCapsMarshaller))]
    internal static unsafe class MidiOutCapsMarshaller
    {
        internal unsafe struct MidiOutCapsUnmanaged
        {
            public ushort wMid;
            public ushort wPid;
            public uint vDriverVersion;
            public fixed byte szPname[32];
            public ushort wTechnology { get; init; }
            public ushort wVoices { get; init; }
            public ushort wNotes { get; init; }
            public ushort wChannelMask { get; init; }
            public uint dwSupport;
        }

        public static MidiOutCaps ConvertToManaged(MidiOutCapsUnmanaged unmanaged)
        {
            return new MidiOutCaps
            {
                Mid = unmanaged.wMid,
                Pid = unmanaged.wPid,
                DriverVersion = unmanaged.vDriverVersion,
                Support = unmanaged.dwSupport,
                szPname = Utf8StringMarshaller.ConvertToManaged(unmanaged.szPname) ?? "",
                Technology = unmanaged.wTechnology,
                Voices = unmanaged.wVoices,
                Notes = unmanaged.wNotes,
                ChannelMask = unmanaged.wChannelMask
            };
        }
    }
}
