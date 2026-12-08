using LpxApi.midi;

namespace LpxApi.launchpad;

public sealed class PhysicalLaunchpad : Launchpad
{
    private IntPtr? _standaloneInPtr, _standaloneOutPtr, _dawInPtr, _dawOutPtr;
    private bool _disposeCalled;

    public override bool Invalid => _disposeCalled || (_standaloneInPtr is null && _standaloneOutPtr is null && _dawInPtr is null && _dawOutPtr is null);

    public PhysicalLaunchpad(uint? standaloneInId = null, uint? standaloneOutId = null, uint? dawInId = null, uint? dawOutId = null)
    {
        if (standaloneInId is null && standaloneOutId is null && dawInId is null && dawOutId is null)
        {
            throw new ArgumentException("At least one parameter must be non-null.");
        }
        throw new NotImplementedException();
    }

    public override void Dispose()
    {
        _disposeCalled = true;
        throw new NotImplementedException();
    }

    private void SendReadBack(byte command)
    {
        throw new NotImplementedException();
    }

    public override void TextScrolling()
    {
        throw new NotImplementedException();
    }

    public override void TextScrolling(LpxBool loop)
    {
        throw new NotImplementedException();
    }

    public override void TextScrolling(LpxBool loop, LpxSignedByte speed)
    {
        throw new NotImplementedException();
    }

    public override void TextScrolling(LpxBool loop, LpxSignedByte speed, Palette palette)
    {
        throw new NotImplementedException();
    }

    public override void TextScrolling(LpxBool loop, LpxSignedByte speed, UInt7 r, UInt7 g, UInt7 b)
    {
        throw new NotImplementedException();
    }

    public override void TextScrolling(LpxBool loop, LpxSignedByte speed, Palette palette, string asciiText)
    {
        throw new NotImplementedException();
    }

    public override void TextScrolling(LpxBool loop, LpxSignedByte speed, UInt7 r, UInt7 g, UInt7 b, string asciiText)
    {
        throw new NotImplementedException();
    }

    public override void ClearDawState(LpxBool clearSession, LpxBool clearDrumRack, LpxBool clearControlChanges)
    {
        throw new NotImplementedException();
    }

    public override void SetLayout(Layout layout)
    {
        throw new NotImplementedException();
    }

    public override void SetDawFader(LpxBool horizontal, Fader[] faders)
    {
        throw new NotImplementedException();
    }

    public override void SetLedLighting(Colorspec[] colors)
    {
        throw new NotImplementedException();
    }

    public override void SetVelocityCurve(Curve curve, UInt7? fixedVelocity = null)
    {
        throw new NotImplementedException();
    }

    public override void SetBrightness(UInt7 brightness)
    {
        throw new NotImplementedException();
    }

    public override void SetLedSleep(LpxBool ledOn)
    {
        throw new NotImplementedException();
    }

    public override void SetLedFeedback(LpxBool internalOn, LpxBool externalOn)
    {
        throw new NotImplementedException();
    }

    public override void SetAftertouchConfig(AftertouchType type, AftertouchThreshold threshold)
    {
        throw new NotImplementedException();
    }

    public override void SetFaderVelocitySensitive(LpxBool velocitySensitive)
    {
        throw new NotImplementedException();
    }

    public override void SetProgrammerMode(LpxBool enter)
    {
        throw new NotImplementedException();
    }

    public override void SetDawNoteDrumRackMode(NoteDrumRackMode mode)
    {
        throw new NotImplementedException();
    }

    public override void SetDawMode(LpxBool enter)
    {
        throw new NotImplementedException();
    }

    public override void SetDrumRackPosition(LpxHalfByte offset)
    {
        throw new NotImplementedException();
    }

    public override void SetSessionButtonColor(Palette paletteActive, Palette paletteInactive)
    {
        throw new NotImplementedException();
    }

    public override void SetNoteModeScaleMode(LpxBool scaleMode)
    {
        throw new NotImplementedException();
    }

    public override void SetNoteModeConfig(LpxBool scaleMode, LpxSignedByte octave, Transposition transposition)
    {
        throw new NotImplementedException();
    }

    public override void SetNoteModeConfig(LpxBool scaleMode, LpxSignedByte octave, Transposition transposition, MidiChannel channel, NoOverlapWidth width, Scale scale)
    {
        throw new NotImplementedException();
    }

    public override void SetDawNoteActiveColor(Palette palette)
    {
        throw new NotImplementedException();
    }

    public override void SetNoteModeColors(Palette paletteActive, Palette paletteRoot, Palette paletteInScale, Palette paletteOutOfScale)
    {
        throw new NotImplementedException();
    }

    public override void SetRotation(LpxBool enable)
    {
        throw new NotImplementedException();
    }

    public override void SetStartupAnimation(UInt7 interval, StartupRgb[] rgbs)
    {
        throw new NotImplementedException();
    }

    public override void DeviceInquiry()
    {
        throw new NotImplementedException();
    }

    public override void RequestLayout() => SendReadBack(0x00);
    public override void RequestDawFader() => SendReadBack(0x01);
    public override void RequestVelocityCurve() => SendReadBack(0x04);
    public override void RequestBrightness() => SendReadBack(0x08);
    public override void RequestLedSleep() => SendReadBack(0x09);
    public override void RequestLedFeedback() => SendReadBack(0x0A);
    public override void RequestAftertouchConfig() => SendReadBack(0x0B);
    public override void RequestFaderVelocitySensitive() => SendReadBack(0x0D);
    public override void RequestProgrammerMode() => SendReadBack(0x0E);
    public override void RequestDawNoteDrumRackMode() => SendReadBack(0x0F);
    public override void RequestDawMode() => SendReadBack(0x10);
    public override void RequestDrumRackPosition() => SendReadBack(0x13);
    public override void RequestSessionButtonColor() => SendReadBack(0x14);
    public override void RequestNoteModeScaleMode() => SendReadBack(0x15);
    public override void RequestNoteModeConfig() => SendReadBack(0x16);
    public override void RequestDawNoteActiveColor() => SendReadBack(0x17);
    public override void RequestNoteModeColors() => SendReadBack(0x22);
    public override void RequestRotation() => SendReadBack(0x23);
    public override void RequestStartupAnimation() => SendReadBack(0x78);
}