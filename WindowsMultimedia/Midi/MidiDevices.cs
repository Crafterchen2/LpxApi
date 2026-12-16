using LpxApi.windows;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using static AppleMidi.WindowsMultimedia.Midi.MidiInCapsMarshaller;
using static AppleMidi.WindowsMultimedia.Midi.MidiOutCapsMarshaller;

namespace AppleMidi.WindowsMultimedia.Midi
{
    public class MidiDevices
    {
        public static string LaunchPadInMidiChannelName { get; } = "MIDIIN2 (LPX MIDI)";
        public static string LaunchPadOutMidiChannelName { get; } = "MIDIOUT2 (LPX MIDI)";

        public static MmResult OpenMidiInputChannel(uint channelId, out MidiInConnection? channel)
        {
            MmResult error = Winmm.midiInGetDevCapsA(channelId, out MidiInCaps caps, (uint)Marshal.SizeOf<MidiInCapsUnmanaged>());
            if (error.Error)
            {
                channel = null;
                return error;
            }

            MidiInConnection midiInChannel = new MidiInConnection(channelId, caps);
            MmResult openResult = midiInChannel.Open();

            channel = midiInChannel;
            return openResult;
        }

        public static MmResult OpenMidiInputChannel(string channelName, out MidiInConnection? channel)
        {
            uint midiInputDevices = Winmm.midiInGetNumDevs();
            for (uint i = 0; i < midiInputDevices; i++)
            {
                MmResult error = Winmm.midiInGetDevCapsA(i, out MidiInCaps caps, (uint)Marshal.SizeOf<MidiInCapsUnmanaged>());
                if (error.Error)
                {
                    channel = null;
                    return error;
                }

                if(caps.szPname == channelName)
                {
                    MidiInConnection midiInChannel = new MidiInConnection(i, caps);
                    MmResult openResult = midiInChannel.Open();

                    channel = midiInChannel;
                    return openResult;
                }
            }

            channel = null;
            return new MmResult(100);
        }

        public static MmResult OpenMidiOutputChannel(uint channelID, out MidiOutConnection? channel)
        {
            MmResult error = Winmm.midiOutGetDevCapsA(channelID, out MidiOutCaps caps, (uint)Marshal.SizeOf<MidiOutCapsUnmanaged>());
            if (error.Error)
            {
                channel = null;
                return error;
            }

            MidiOutConnection midiOutChannel = new MidiOutConnection(channelID, caps);
            MmResult openResult = midiOutChannel.Open();

            channel = midiOutChannel;
            return openResult;
        }

        public static MmResult OpenMidiOutputChannel(string channelName, out MidiOutConnection? channel)
        {
            uint midiInputDevices = Winmm.midiOutGetNumDevs();
            for (uint i = 0; i < midiInputDevices; i++)
            {
                MmResult error = Winmm.midiOutGetDevCapsA(i, out MidiOutCaps caps, (uint)Marshal.SizeOf<MidiOutCapsUnmanaged>());
                if (error.Error)
                {
                    channel = null;
                    return error;
                }

                if (caps.szPname == channelName)
                {
                    MidiOutConnection midiOutChannel = new MidiOutConnection(i, caps);
                    MmResult openResult = midiOutChannel.Open();

                    channel = midiOutChannel;
                    return openResult;
                }
            }

            channel = null;
            return new MmResult(101);
        }

        public static MmResult OpenDevice(string inputChannelName, string outputChannelName, out MidiDevice? device)
        {
            MmResult inputError = OpenMidiInputChannel(inputChannelName, out MidiInConnection? midiInChannel);
            if(inputError.Error)
            {
                device = null;
                return inputError;
            }

            MmResult outputError = OpenMidiOutputChannel(outputChannelName, out MidiOutConnection? midiOutChannel);
            if (outputError.Error)
            {
                midiInChannel?.Close();
                device = null;
                return outputError;
            }

            // THIS SHOULD NEVER BE TRUE, BUT WE DO SANITY CHECK (and the compiler warning goes away)
            if (midiInChannel == null || midiOutChannel == null)
            {
                device = null;
                return new MmResult(0);
            }

            device = new MidiDevice(midiInChannel, midiOutChannel);

            return new MmResult(0);
        }

        public static MmResult OpenDevice(uint inputChannelId, uint outputChannelId, out MidiDevice? device)
        {
            MmResult inputError = OpenMidiInputChannel(inputChannelId, out MidiInConnection? midiInChannel);
            if (inputError.Error)
            {
                device = null;
                return inputError;
            }

            MmResult outputError = OpenMidiOutputChannel(outputChannelId, out MidiOutConnection? midiOutChannel);
            if (outputError.Error)
            {
                midiInChannel?.Close();
                device = null;
                return outputError;
            }

            // THIS SHOULD NEVER BE TRUE, BUT WE DO SANITY CHECK (and the compiler warning goes away)
            if (midiInChannel == null || midiOutChannel == null)
            {
                device = null;
                return new MmResult(0);
            }

            device = new MidiDevice(midiInChannel, midiOutChannel);

            return new MmResult(0);
        }
    }
}
