using AppleMidi.WindowsMultimedia.Midi;
using LpxApi.windows;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace AppleMidi.WindowsMultimedia
{
    internal unsafe partial class Winmm
    {
        public static uint CALLBACK_NULL = 0x00000000;
        public static uint CALLBACK_WINDOW = 0x00010000;
        public static uint CALLBACK_TASK = 0x00020000;
        public static uint CALLBACK_FUNCTION = 0x00030000;

        public static uint MHDR_DONE = 0x00000001;
        public static uint MHDR_PREPARED = 0x00000002;
        public static uint MHDR_INQUEUE = 0x00000004;
        public static uint MHDR_ISSTRM = 0x00000008;

        [LibraryImport("winmm.dll")]
        internal static partial uint midiInGetNumDevs();

        [LibraryImport("winmm.dll")]
        internal static partial uint midiOutGetNumDevs();

        [LibraryImport("winmm.dll")]
        internal static partial MmResult midiInGetDevCapsA(ulong uDeviceID, out MidiInCaps pmic, uint cbmic);

        [LibraryImport("winmm.dll")]
        internal static partial MmResult midiOutGetDevCapsA(ulong uDeviceID, out MidiOutCaps pmic, uint cbmic);

        internal delegate void MidiInProc(UIntPtr hMidiIn, MidiMessageType wMsg, ulong dwInstance, ulong dwParam1, ulong dwParam2);
        [LibraryImport("winmm.dll")]
        internal static partial MmResult midiInOpen(out UIntPtr phmi, uint uDeviceID, MidiInProc dwCallback, ulong dwInstance, uint fdwOpen);

        [LibraryImport("winmm.dll")]
        internal static partial MmResult midiInClose(UIntPtr hmi);

        internal delegate void MidiOutProc(UIntPtr hMidiIn, MidiMessageType wMsg, ulong dwInstance, ulong dwParam1, ulong dwParam2);
        [LibraryImport("winmm.dll")]
        internal static partial MmResult midiOutOpen(out UIntPtr phmi, uint uDeviceID, MidiOutProc dwCallback, ulong dwInstance, uint fdwOpen);

        [LibraryImport("winmm.dll")]
        internal static partial MmResult midiOutClose(UIntPtr hmi);

        [LibraryImport("winmm.dll")]
        internal static partial MmResult midiOutPrepareHeader(UIntPtr hmo, ref MidiHeader midiHeader, uint cbmh);

        [LibraryImport("winmm.dll")]
        internal static partial MmResult midiOutUnprepareHeader(UIntPtr hmo, ref MidiHeader midiHeader, uint cbmh);

        [LibraryImport("winmm.dll")]
        internal static partial MmResult midiInPrepareHeader(UIntPtr hmo, MidiHeader midiHeader, uint cbmh);

        [LibraryImport("winmm.dll")]
        internal static partial MmResult midiInPrepareHeader(UIntPtr hmo, MidiHeaderMarshaller.MidiHeaderUnmanaged* midiHeader, uint cbmh);

        [LibraryImport("winmm.dll")]
        internal static partial MmResult midiInUnprepareHeader(UIntPtr hmo, ref MidiHeader midiHeader, uint cbmh);

        [LibraryImport("winmm.dll")]
        internal static partial MmResult midiInUnprepareHeader(UIntPtr hmo, MidiHeaderMarshaller.MidiHeaderUnmanaged* midiHeader, uint cbmh);

        [LibraryImport("winmm.dll")]
        internal static partial MmResult midiOutLongMsg(UIntPtr hmo, MidiHeader midiHeader, uint cbmh);

        [LibraryImport("winmm.dll")]
        internal static partial MmResult midiInStart(UIntPtr hmi);

        [LibraryImport("winmm.dll")]
        internal static partial MmResult midiInStop(UIntPtr hmi);

        [LibraryImport("winmm.dll")]
        internal static partial MmResult midiInReset(UIntPtr hmi);

        [LibraryImport("winmm.dll")]
        internal static partial MmResult midiInAddBuffer(UIntPtr hmo, MidiHeader midiHeader, uint cbmh);

        [LibraryImport("winmm.dll")]
        internal static partial MmResult midiInAddBuffer(UIntPtr hmo, MidiHeaderMarshaller.MidiHeaderUnmanaged* midiHeader, uint cbmh);
    }
}
