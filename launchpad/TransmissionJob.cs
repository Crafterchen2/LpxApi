namespace LpxApi.launchpad;

public readonly struct TransmissionJob(IntPtr target, byte[] bytes) : IByteTransmittable
{
    public readonly IntPtr Target = target;
    public readonly byte[] Bytes = bytes;

    public byte[] ToBytes() => Bytes;
}