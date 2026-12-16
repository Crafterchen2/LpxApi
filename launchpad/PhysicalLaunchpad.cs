using AppleMidi.WindowsMultimedia;
using AppleMidi.WindowsMultimedia.Midi;
using LpxApi.midi;
using LpxApi.windows;
using System.Runtime.InteropServices;
using System.Text;

namespace LpxApi.launchpad;

public sealed class PhysicalLaunchpad : Launchpad
{
    private bool _disposeCalled;

    public override bool Invalid => _disposeCalled;

    private MidiDevice midiDevice;

    public PhysicalLaunchpad()
    {
        MmResult error = MidiDevices.OpenDevice(MidiDevices.LaunchPadInMidiChannelName, MidiDevices.LaunchPadOutMidiChannelName, out MidiDevice? device);

        if (error)
            throw new LpxApiException("Error Contructing Launchpad: " + error);

        midiDevice = device!;

        midiDevice.midiInChannel.MidiData += (channel, status, data1, data2) => { InvokeMidiReceived(status, data1, data2); };
        midiDevice.midiInChannel.AnyButton += (channel, status, data1, data2) => { InvokeButtonAny(status, data1, data2); };
        midiDevice.midiInChannel.ButtonDown += (channel, status, data1, data2) => { InvokeButtonPressed(status, data1, data2); };
        midiDevice.midiInChannel.ButtonHold += (channel, status, data1, data2) => { InvokeButtonHold(status, data1, data2); };
        midiDevice.midiInChannel.ButtonReleased += (channel, status, data1) => { InvokeButtonReleased(status, data1); };
        midiDevice.StartInput();
    }

    public PhysicalLaunchpad(uint standaloneInId, uint standaloneOutId)
    {
        MmResult error = MidiDevices.OpenDevice(standaloneInId, standaloneOutId, out MidiDevice? device);

        if (error)
            throw new LpxApiException("Error Contructing Launchpad: " + error);

        midiDevice = device!;

        midiDevice.StartInput();
    }

    public override void Dispose()
    {
        _disposeCalled = true;

        midiDevice.Close();
    }

    private void SendReadBack(byte command)
    {
        midiDevice.SendData(new byte[] { 0xf0, 0x00, 0x20, 0x29, 0x02, 0x0c, command, 0xf7 });
    }

    public override void TextScrolling()
    {
        SendReadBack(0x07);
    }

    public override void TextScrolling(LpxBool loop)
    {
        midiDevice.SendData(new byte[] { 0xf0, 0x00, 0x20, 0x29, 0x02, 0x0c, 0x07, loop, 0xf7 });
    }

    public override void TextScrolling(LpxBool loop, LpxSignedByte speed)
    {
        midiDevice.SendData(new byte[] { 0xf0, 0x00, 0x20, 0x29, 0x02, 0x0c, 0x07, loop, speed, 0xf7 });
    }

    public override void TextScrolling(LpxBool loop, LpxSignedByte speed, Palette palette)
    {
        midiDevice.SendData(new byte[] { 0xf0, 0x00, 0x20, 0x29, 0x02, 0x0c, 0x07, loop, speed, 0x0, palette, 0xf7 });
    }

    public override void TextScrolling(LpxBool loop, LpxSignedByte speed, UInt7 r, UInt7 g, UInt7 b)
    {
        midiDevice.SendData(new byte[] { 0xf0, 0x00, 0x20, 0x29, 0x02, 0x0c, 0x07, loop, speed, 0x1, r, g, b, 0xf7 });
    }

    public override void TextScrolling(LpxBool loop, LpxSignedByte speed, Palette palette, string asciiText)
    {
        byte[] textArray = PrepForScroll(asciiText);
        byte[] newArray = new byte[textArray.Length + 12];
        Array.Copy(textArray, 0, newArray, 11, textArray.Length);

        newArray[0] = 0xf0;
        newArray[1] = 0x00;
        newArray[2] = 0x20;
        newArray[3] = 0x29;
        newArray[4] = 0x02;
        newArray[5] = 0x0c;
        newArray[6] = 0x07;
        newArray[7] = loop;
        newArray[8] = speed;
        newArray[9] = 0x0;
        newArray[10] = palette;
        newArray[newArray.Length - 1] = 0xf7;

        midiDevice.SendData(newArray);
    }

    public override void TextScrolling(LpxBool loop, LpxSignedByte speed, UInt7 r, UInt7 g, UInt7 b, string asciiText)
    {
        byte[] textArray = PrepForScroll(asciiText);
        byte[] newArray = new byte[textArray.Length + 14];
        Array.Copy(textArray, 0, newArray, 13, textArray.Length);

        newArray[0] = 0xf0;
        newArray[1] = 0x00;
        newArray[2] = 0x20;
        newArray[3] = 0x29;
        newArray[4] = 0x02;
        newArray[5] = 0x0c;
        newArray[6] = 0x07;
        newArray[7] = loop;
        newArray[8] = speed;
        newArray[9] = 0x1;
        newArray[10] = r;
        newArray[11] = g;
        newArray[12] = b;
        newArray[newArray.Length - 1] = 0xf7;

        midiDevice.SendData(newArray);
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
        int colorSpecSize = 0;
        for (int i = 0; i < colors.Length; i++)
            colorSpecSize += colors[i].ToBytesSize();

        byte[] newArray = new byte[colorSpecSize + 8];
        newArray[0] = 0xf0;
        newArray[1] = 0x00;
        newArray[2] = 0x20;
        newArray[3] = 0x29;
        newArray[4] = 0x02;
        newArray[5] = 0x0c;
        newArray[6] = 0x03;

        int startIndex = 7;
        for(int i = 0;i<colors.Length;i++)
        {
            byte[] data = colors[i].ToBytes();
            Array.Copy(data, 0, newArray, startIndex, data.Length);
            startIndex += data.Length;
        }

        newArray[newArray.Length - 1] = 0xf7;

        midiDevice.SendData(newArray);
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
        midiDevice.SendData(new byte[] { 0xf0, 0x00, 0x20, 0x29, 0x02, 0x0c, 0x0e, enter.Value, 0xf7 });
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

    private static byte[] PrepForScroll(string text)
    {
        var l = new List<byte>();
        foreach (var b in Encoding.ASCII.GetBytes(text))
        {
            if (b is >= 0x20 and <= 0x7e) l.Add(b);
        }

        return l.ToArray();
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