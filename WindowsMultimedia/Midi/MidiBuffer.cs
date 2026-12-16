using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace AppleMidi.WindowsMultimedia.Midi
{
    [NativeMarshalling(typeof(MidiHeaderMarshaller))]
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct MidiHeader
    {
        public byte* Data { get; set; }
        public uint BufferLength { get; set; }
        public uint BytesRecorded { get; set; }
        public ulong UserData { get; set; }
        public uint Flags { get; set; }
        public uint Offset { get; set; }

        public ulong Next { get; set; }
        public ulong Reserved { get; set; }
        public ulong[] dwReserved;
    }

    [CustomMarshaller(typeof(MidiHeader), MarshalMode.ManagedToUnmanagedRef, typeof(MidiHeaderMarshaller))]
    [CustomMarshaller(typeof(MidiHeader), MarshalMode.UnmanagedToManagedRef, typeof(MidiHeaderMarshaller))]
    [CustomMarshaller(typeof(MidiHeader), MarshalMode.UnmanagedToManagedIn, typeof(MidiHeaderMarshaller))]
    [CustomMarshaller(typeof(MidiHeader), MarshalMode.ManagedToUnmanagedIn, typeof(MidiHeaderMarshaller))]
    internal static unsafe class MidiHeaderMarshaller
    {
        internal unsafe struct MidiHeaderUnmanaged
        {
            public byte* lpData;
            public uint dwBufferLength;
            public uint dwBytesRecorded;
            public ulong dwUser;
            public uint dwFlags;
            public ulong lpNext;
            public ulong reserved;
            public uint dwOffset;
            public fixed ulong dwReserved[8];
        }

        public static MidiHeaderUnmanaged ConvertToUnmanaged(MidiHeader managed)
        {
            return new MidiHeaderUnmanaged
            {
                //lpData = (byte*)Unsafe.AsPointer(ref MemoryMarshal.GetReference(managed.Data)),
                lpData = managed.Data,
                dwBufferLength = managed.BufferLength,
                dwBytesRecorded = managed.BytesRecorded,
                dwUser = managed.UserData,
                dwFlags = managed.Flags,
                lpNext = managed.Next,
                reserved = managed.Reserved
            };
        }

        public static MidiHeader ConvertToManaged(MidiHeaderUnmanaged managed)
        {
            return new MidiHeader
            {
                //Data =  (managed.lpData, (int)managed.dwBufferLength) ,
                Data = managed.lpData,
                BufferLength = managed.dwBufferLength,
                BytesRecorded = managed.dwBytesRecorded,
                UserData = managed.dwUser,
                Flags = managed.dwFlags,
                Offset = managed.dwOffset,
                Next = managed.lpNext,
                Reserved = managed.reserved
            };
        }
    }
}
