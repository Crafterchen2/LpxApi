namespace LpxApi.launchpad;

public readonly record struct LpxSignedByte : IByteTransmittable
{
    public byte Value { get; }

    public LpxSignedByte(byte b)
    {
        SignedByteOutOfRange.Test(b);
        Value = b;
    }

    public LpxSignedByte(sbyte sb)
    {
        SignedByteOutOfRange.Test(sb);
        Value = (byte)(sb & 0b0111_1111);
    }

    public static implicit operator byte(LpxSignedByte b) => b.Value;
    public static explicit operator LpxSignedByte(byte b) => new(b);
    public static explicit operator sbyte(LpxSignedByte b) => (sbyte)b.Value;
    public static implicit operator LpxSignedByte(sbyte b) => new(b);

    public byte[] ToBytes() => [Value];
}