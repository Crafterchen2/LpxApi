using LpxApi.windows;
using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using static AppleMidi.WindowsMultimedia.Midi.MidiHeaderMarshaller;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AppleMidi.WindowsMultimedia.Midi
{
    public unsafe class MidiDevice
    {
        private static readonly int bufferSize = 1024;
        
        public MidiInConnection midiInChannel { get; init; }
        public MidiOutConnection midiOutChannel { get; init; }
        private bool[] outputBufferInUse;
        private MidiHeader[] midiOutputHeaders;
        private MidiHeaderUnmanaged*[] midiInputHeaders;

        public MidiDevice(MidiInConnection midiInChannel, MidiOutConnection midiOutChannel)
        {
            this.midiInChannel = midiInChannel;
            this.midiOutChannel = midiOutChannel;
            this.midiOutChannel.HeaderFinished += HeaderFinished;

            createOutputBuffer(5, bufferSize);
            createInputBuffer(5, bufferSize);
        }

        private void HeaderFinished(MidiConnection channel, MidiHeader header)
        {
            outputBufferInUse[header.UserData] = false;
        }

        private unsafe void createOutputBuffer(int count, int size)
        {
            midiOutputHeaders = new MidiHeader[count];
            outputBufferInUse = new bool[count];

            for(int i = 0;i<count;i++)
            {
                midiOutputHeaders[i] = new MidiHeader
                {
                    Data = (byte*)Marshal.AllocCoTaskMem(size),
                    BytesRecorded = 0,
                    BufferLength = (uint)size,
                    Flags = 0,
                    UserData = (ulong)i
                };

                MidiHeader header = midiOutputHeaders[i];
                for (int n = 0; n < size; n++)
                    header.Data[n] = 0;

                MmResult prepareError = Winmm.midiOutPrepareHeader(midiOutChannel.channelHandle, ref midiOutputHeaders[i], (uint)Marshal.SizeOf<MidiHeaderMarshaller.MidiHeaderUnmanaged>());
                if(prepareError.Error)
                {
                    Console.WriteLine("Error Preparing Buffer for MidiDevice!");
                }
            }
        }

        private unsafe void createInputBuffer(int count, int size)
        {
            midiInputHeaders = new MidiHeaderUnmanaged*[count];

            for (int i = 0; i < count; i++)
            {
                MidiHeaderUnmanaged* currentPointer = (MidiHeaderUnmanaged*) Marshal.AllocCoTaskMem(Marshal.SizeOf<MidiHeaderUnmanaged>());
                currentPointer->lpData = (byte*)Marshal.AllocCoTaskMem(size);
                for (int n = 0; n < size; n++)
                    currentPointer->lpData[n] = 0;
                currentPointer->dwBytesRecorded = 0;
                currentPointer->dwBufferLength = (uint)size;
                currentPointer->dwFlags = 0;
                currentPointer->dwUser = (ulong)i;

                MmResult prepareError = Winmm.midiInPrepareHeader(midiInChannel.channelHandle, currentPointer, (uint)Marshal.SizeOf<MidiHeaderUnmanaged>());
                if (prepareError.Error)
                {
                    Console.WriteLine("Error Preparing Buffer for MidiDevice!");
                }

                MmResult addError = Winmm.midiInAddBuffer(midiInChannel.channelHandle, currentPointer, (uint)Marshal.SizeOf<MidiHeaderUnmanaged>());
                if (addError.Error)
                {
                    Console.WriteLine("Error Adding Input Buffer for MidiDevice!");
                }

                midiInputHeaders[i] = currentPointer;
            }
        }

        private int getNextFreeBufferSlot()
        {
            for (int i = 0; i < midiOutputHeaders.Length; i++)
            {
                if (!outputBufferInUse[i])
                {
                    outputBufferInUse[i] = true;
                    return i;
                }
            }

            Console.WriteLine("No Free Buffer for MidiDevice Found!");
            return -1;
        }

        public void StartInput()
        {
            midiInChannel.Start();
        }

        public unsafe void Close()
        {
            MmResult stopResult = new MmResult(0);
            do
            {
                stopResult = midiInChannel.Reset();
            } while (stopResult);
            do
            {
                stopResult = midiInChannel.Stop();
            } while (stopResult);

            for (int i = 0; i < midiOutputHeaders.Length; i++)
            {
                MmResult result = Winmm.midiOutUnprepareHeader(midiOutChannel.channelHandle, ref midiOutputHeaders[i], (uint)Marshal.SizeOf<MidiHeaderMarshaller.MidiHeaderUnmanaged>());
                if (result.NoError)
                    Marshal.FreeCoTaskMem((nint)midiOutputHeaders[i].Data);
                else
                {
                    Thread.Sleep(1);
                    i--;
                }
            }

            for (int i = 0; i < midiInputHeaders.Length; i++)
            {
                MmResult result = Winmm.midiInUnprepareHeader(midiInChannel.channelHandle, midiInputHeaders[i], (uint)Marshal.SizeOf<MidiHeaderMarshaller.MidiHeaderUnmanaged>());

                if (result.NoError)
                {
                    Marshal.FreeCoTaskMem((nint)midiInputHeaders[i]->lpData);
                    Marshal.FreeCoTaskMem((nint)midiInputHeaders[i]);
                }
                else
                {
                    Thread.Sleep(1);
                    i--;
                }
            }

            midiInChannel.Close();
            midiOutChannel.Close();
        }

        public unsafe void SendData(byte[] data)
        {
            if(data.Length > bufferSize)
            {
                Console.WriteLine("Buffer is To Large to Send!");
                return;
            }

            int bufferSlot = getNextFreeBufferSlot();
            if (bufferSlot == - 1)
                return;

            MidiHeader midiHeader = midiOutputHeaders[bufferSlot];

            uint lastSize = midiHeader.BytesRecorded;
            midiHeader.BytesRecorded = (uint) data.Length;
            Marshal.Copy(data, 0, (nint)midiHeader.Data, data.Length);

            for (int i = data.Length; i < lastSize; i++)
                midiHeader.Data[i] = 0;

            midiOutChannel.SendHeader(midiHeader);
        }
    }
}
