using LpxApi.midi;
using LpxApi.windows;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using static AppleMidi.WindowsMultimedia.Midi.MidiHeaderMarshaller;
using static AppleMidi.WindowsMultimedia.Midi.MidiOutCapsMarshaller;

namespace AppleMidi.WindowsMultimedia.Midi
{
    public abstract class MidiConnection
    {
        public bool open { get; protected set; }
        public uint id { get; }
        public UIntPtr channelHandle { get; protected set; }

        public MidiConnection(uint id)
        {
            this.id = id;
            this.open = false;
        }

        public abstract MmResult Open();
        public abstract MmResult Close();

        public delegate void ChannelOpenDelegate(MidiConnection connection);
        public delegate void ChannelCloseDelegate(MidiConnection connection);
        public delegate void MidiDataDelegate(MidiConnection connection, StatusByte status, byte data1, byte data2);
        public delegate void HeaderFinishedDelegate(MidiConnection connection, MidiHeader header);
        public delegate void AnyButtonDelegate(MidiConnection connection, StatusByte status, byte data1, byte data2);
        public delegate void ButtonReleasedDelegate(MidiConnection connection, MidiChannel channel, byte data1);
        public delegate void ButtonDownDelegate(MidiConnection connection, MidiChannel channel, byte data1, byte data2);
        public delegate void ButtonHoldDelegate(MidiConnection connection, MidiChannel channel, byte data1, byte data2);

        public event ChannelOpenDelegate? ChannelOpen;
        public event ChannelCloseDelegate? ChannelClose;
        public event MidiDataDelegate? MidiData;
        public event HeaderFinishedDelegate? HeaderFinished;
        public event AnyButtonDelegate? AnyButton;
        public event ButtonReleasedDelegate? ButtonReleased;
        public event ButtonDownDelegate? ButtonDown;
        public event ButtonHoldDelegate? ButtonHold;

        protected void MidiProc(UIntPtr hMidiIn, MidiMessageType wMsg, ulong dwInstance, ulong dwParam1, ulong dwParam2)
        {
            switch (wMsg)
            {
                case MidiMessageType.MIM_OPEN:
                case MidiMessageType.MOM_OPEN:
                    open = true;
                    ChannelOpen?.Invoke(this);
                    break;

                case MidiMessageType.MIM_CLOSE:
                case MidiMessageType.MOM_CLOSE:
                    open = true;
                    ChannelClose?.Invoke(this);
                    break;

                case MidiMessageType.MOM_DONE:
                    MidiHeader header = Marshal.PtrToStructure<MidiHeader>((nint)dwParam1);
                    HeaderFinished?.Invoke(this, header);

                    break;

                    ///*
                case MidiMessageType.MIM_DATA:
                    uint data = (uint)dwParam1;
                    StatusByte status = (StatusByte)(data & 0xFF);
                    byte data1 = (byte)((data >> 8) & 0xFF);
                    byte data2 = (byte)((data >> 16) & 0xFF);

                    MidiData?.Invoke(this, status, data1, data2);
                    ChannelStatus chStatus = status;
                    if (chStatus.Type
                        is ChannelStatusType.NoteOn
                        or ChannelStatusType.PolyAftertouch
                        or ChannelStatusType.NoteOff
                        or ChannelStatusType.CmChange)
                    {
                        AnyButton?.Invoke(this, status, data1, data2);
                        switch (chStatus.Type)
                        {
                            case ChannelStatusType.NoteOn or ChannelStatusType.NoteOff or ChannelStatusType.CmChange when data2 == 0:
                                ButtonReleased?.Invoke(this, chStatus.Channel, data1);
                                break;
                            case ChannelStatusType.NoteOn or ChannelStatusType.CmChange:
                                ButtonDown?.Invoke(this, chStatus.Channel, data1, data2);
                                break;
                            case ChannelStatusType.PolyAftertouch:
                                ButtonHold?.Invoke(this, chStatus.Channel, data1, data2);
                                break;
                        }
                    }

                    break;
                //*/

                case MidiMessageType.MIM_LONGDATA:
                case MidiMessageType.MIM_LONGERROR:
                    unsafe
                    {
                        MidiHeaderUnmanaged* dataHeader = (MidiHeaderUnmanaged*)dwParam1;

                        Console.WriteLine(dataHeader->dwUser + ": " + dataHeader->dwBytesRecorded + " / " + dataHeader->dwBufferLength);
                        for (int i = 0; i < dataHeader->dwBytesRecorded; i++)
                            Console.Write(", " + dataHeader->lpData[i]);
                        Console.WriteLine("");


                    }

                    break;

                default:
                    Console.WriteLine("Midi Callback: " + wMsg);
                    break;
            }
        }
    }

    public class MidiInConnection : MidiConnection
    {
        public MidiInCaps capabilities { get; init; }

        public MidiInConnection(uint id, MidiInCaps capabilities) : base(id)
        {            
            this.capabilities = capabilities;
        }
        
        public override MmResult Close()
        {
            if (!open)
                return new MmResult(0);

            MmResult openError = Winmm.midiInClose(channelHandle);
            if (openError.Error)
                return openError;

            return new MmResult(0);
        }

        public override MmResult Open()
        {
            if (open)
                return new MmResult(0);
            
            MmResult openError = Winmm.midiInOpen(out UIntPtr handle, id, MidiProc, 0, Winmm.CALLBACK_FUNCTION);
            if (openError.Error)
                return openError;

            channelHandle = handle;

            return new MmResult(0);
        }

        public MmResult Start()
        {
            return Winmm.midiInStart(channelHandle);
        }

        public MmResult Stop()
        {
            return Winmm.midiInStop(channelHandle);
        }

        public MmResult Reset()
        {
            return Winmm.midiInReset(channelHandle);
        }
    }

    public class MidiOutConnection : MidiConnection
    {
        public MidiOutCaps capabilities { get; init; }

        public MidiOutConnection(uint id, MidiOutCaps capabilities) : base(id)
        {
            this.capabilities = capabilities;
        }

        public override MmResult Close()
        {
            if (!open)
                return new MmResult(0);

            MmResult openError = Winmm.midiOutClose(channelHandle);
            if (openError.Error)
                return openError;

            return new MmResult(0);
        }

        public override MmResult Open()
        {
            if (open)
                return new MmResult(0);

            MmResult openError = Winmm.midiOutOpen(out UIntPtr handle, id, MidiProc, 0, Winmm.CALLBACK_FUNCTION);
            if (openError.Error)
                return openError;

            channelHandle = handle;

            return new MmResult(0);
        }
         
        public MmResult SendHeader(MidiHeader header)
        {
            MmResult sendError = Winmm.midiOutLongMsg(channelHandle, header, (uint)Marshal.SizeOf<MidiHeaderMarshaller.MidiHeaderUnmanaged>());
            return sendError;
        }
    }
}
