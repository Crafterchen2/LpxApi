using LpxApi.midi;

namespace LpxApi.launchpad;

public abstract class Launchpad : IDisposable
{
    //Technical information about Launchpad object
    #region TechInfo
    
    public abstract bool Invalid { get; }

    #endregion
    
    //Technical functions for Launchpad object
    #region TechFunc

    public abstract void Dispose();

    public delegate void MidiReceivedDelegate(ChannelStatus status, UInt7 data1, UInt7 data2);
    public delegate void ButtonAnyDelegate(ChannelStatus status, ButtonIndex index, UInt7 velocity);
    public delegate void ButtonPressedDelegate(MidiChannel channel, ButtonIndex index, UInt7 velocity);
    public delegate void ButtonHoldDelegate(MidiChannel channel, ButtonIndex index, UInt7 pressure);
    public delegate void ButtonReleasedDelegate(MidiChannel channel, ButtonIndex index);
    
    public event MidiReceivedDelegate? MidiReceived;
    public event ButtonAnyDelegate? ButtonAny;
    public event ButtonPressedDelegate? ButtonPressed;
    public event ButtonHoldDelegate? ButtonHold;
    public event ButtonReleasedDelegate? ButtonReleased;

    protected void InvokeMidiReceived(ChannelStatus status, UInt7 data1, UInt7 data2)
    {
        Task.Run(() => MidiReceived?.Invoke(status, data1, data2));
    }
    
    protected void InvokeButtonAny(ChannelStatus status, ButtonIndex index, UInt7 velocity)
    {
        Task.Run(() => ButtonAny?.Invoke(status, index, velocity));
    }

    protected void InvokeButtonPressed(MidiChannel channel, ButtonIndex index, UInt7 velocity)
    {
        Task.Run(() => ButtonPressed?.Invoke(channel, index, velocity));
    }

    protected void InvokeButtonHold(MidiChannel channel, ButtonIndex index, UInt7 pressure)
    {
        Task.Run(() => ButtonHold?.Invoke(channel, index, pressure));
    }

    protected void InvokeButtonReleased(MidiChannel channel, ButtonIndex index)
    {
        Task.Run(() => ButtonReleased?.Invoke(channel, index));
    }

    #endregion
    
    //Convenience functions
    #region ConvFunc

    public virtual void ResetStartupAnimation() => SetStartupAnimation(0x1e, new StartupRgb[]
    {
        new(0x04, 0x00, 0x00), new(0x0c, 0x00, 0x00),
        new(0x25, 0x00, 0x00), new(0x4e, 0x04, 0x00),
        new(0x7f, 0x0c, 0x00), new(0x7f, 0x25, 0x25),
        new(0x00, 0x4e, 0x4e), new(0x04, 0x25, 0x7f),
        new(0x0c, 0x0c, 0x7f), new(0x25, 0x04, 0x4e),
        new(0x4e, 0x4e, 0x00), new(0x25, 0x7f, 0x00),
        new(0x0c, 0x7f, 0x00), new(0x04, 0x4e, 0x00),
        new(0x00, 0x25, 0x25), new(0x00, 0x00, 0x0c),
        new(0x00, 0x00, 0x04)
    });

    #endregion

    #region SysExFunc

    public abstract void TextScrolling();
    public abstract void TextScrolling(LpxBool loop);
    public abstract void TextScrolling(LpxBool loop, LpxSignedByte speed);
    public abstract void TextScrolling(LpxBool loop, LpxSignedByte speed, Palette palette);
    public abstract void TextScrolling(LpxBool loop, LpxSignedByte speed, UInt7 r, UInt7 g, UInt7 b);
    public abstract void TextScrolling(LpxBool loop, LpxSignedByte speed, Palette palette, string asciiText);
    public abstract void TextScrolling(LpxBool loop, LpxSignedByte speed, UInt7 r, UInt7 g, UInt7 b, string asciiText);
    public abstract void ClearDawState(LpxBool clearSession, LpxBool clearDrumRack, LpxBool clearControlChanges);

    #endregion

    #region SysExSet
    
    public abstract void SetLayout(Layout layout);
    public abstract void SetDawFader(LpxBool horizontal, Fader[] faders);
    public abstract void SetLedLighting(Colorspec[] colors);
    public abstract void SetVelocityCurve(Curve curve, UInt7? fixedVelocity = null);
    // See functions for Text Scrolling
    public abstract void SetBrightness(UInt7 brightness);
    public abstract void SetLedSleep(LpxBool ledOn);
    public abstract void SetLedFeedback(LpxBool internalOn, LpxBool externalOn);
    public abstract void SetAftertouchConfig(AftertouchType type, AftertouchThreshold threshold);
    public abstract void SetFaderVelocitySensitive(LpxBool velocitySensitive);
    public abstract void SetProgrammerMode(LpxBool enter);
    public abstract void SetDawNoteDrumRackMode(NoteDrumRackMode mode);
    public abstract void SetDawMode(LpxBool enter);
    // See functions for Clear DAW State
    public abstract void SetDrumRackPosition(LpxHalfByte offset);
    public abstract void SetSessionButtonColor(Palette paletteActive, Palette paletteInactive);
    public abstract void SetNoteModeScaleMode(LpxBool scaleMode);
    public abstract void SetNoteModeConfig(LpxBool scaleMode, LpxSignedByte octave, Transposition transposition);
    public abstract void SetNoteModeConfig(LpxBool scaleMode, LpxSignedByte octave, Transposition transposition, MidiChannel channel, NoOverlapWidth width, Scale scale);
    public abstract void SetDawNoteActiveColor(Palette palette);
    public abstract void SetNoteModeColors(Palette paletteActive, Palette paletteRoot, Palette paletteInScale, Palette paletteOutOfScale);
    public abstract void SetRotation(LpxBool enable);
    public abstract void SetStartupAnimation(UInt7 interval, StartupRgb[] rgbs);
    
    #endregion

    #region SysExRequest
    
    // The comment represents an example message that can be sent by the launchpad.
    public abstract void DeviceInquiry();
    
    public abstract void RequestLayout(); // [Header F0 00 20 29 02 0C] [Command 00] [layout 01] [Footer F7]
    public abstract void RequestDawFader(); // [Header F0 00 20 29 02 0C] [Command 01] 00 [orientation 01] [fader #0 00 00 00 00] [fader #1 01 00 00 00] [fader #2 02 00 00 00] [fader #3 03 00 00 00] [fader #4 04 00 00 00] [fader #5 05 00 00 00] [fader #6 06 00 00 00] [fader #7 07 00 00 00] [Footer F7]
    // No read back for Led Lighting
    public abstract void RequestVelocityCurve(); // [Header F0 00 20 29 02 0C] [Command 04] [curve 03] [fixedVelocity 40] [Footer F7]
    // No read back for Text Scrolling
    public abstract void RequestBrightness(); // [Header F0 00 20 29 02 0C] [Command 08] [brightness 7F] [Footer F7]
    public abstract void RequestLedSleep(); // [Header F0 00 20 29 02 0C] [Command 09] [isLedOn 01] [Footer F7]
    public abstract void RequestLedFeedback(); // [Header F0 00 20 29 02 0C] [Command 0A] [internal 01] [external 01] [Footer F7]
    public abstract void RequestAftertouchConfig(); // [Header F0 00 20 29 02 0C] [Command 0B] [type 00] [threshold 01] [Footer F7]
    public abstract void RequestFaderVelocitySensitive(); // [Header F0 00 20 29 02 0C] [Command 0D] [velocitySensitive 01] [Footer F7]
    public abstract void RequestProgrammerMode(); // [Header F0 00 20 29 02 0C] [Command 0E] [isProgrammerMode 01] [Footer F7]
    public abstract void RequestDawNoteDrumRackMode(); // [Header F0 00 20 29 02 0C] [Command 0F] [noteDrumRackMode 00] [Footer F7]
    public abstract void RequestDawMode(); // [Header F0 00 20 29 02 0C] [Command 10] [isDawModeEnabled 01] [Footer F7]
    // No read back for Clear DAW State
    public abstract void RequestDrumRackPosition(); // [Header F0 00 20 29 02 0C] [Command 13] [position 24] [Footer F7]
    public abstract void RequestSessionButtonColor(); // [Header F0 00 20 29 02 0C] [Command 14] [active 20] [inactive 30] [Footer F7]
    public abstract void RequestNoteModeScaleMode(); // [Header F0 00 20 29 02 0C] [Command 15] [isNoteMode 01] [Footer F7]
    public abstract void RequestNoteModeConfig(); // [Header F0 00 20 29 02 0C] [Command 16] [scaleMode 00] [octave 06] [transposition 74] [midiChannel 08] [width 05] 01 [definition 00 00 00 01 01 01 00 00 00 01 01] [Footer F7]
    public abstract void RequestDawNoteActiveColor(); //[Header F0 00 20 29 02 0C] [Command 17] [color 66] [Footer F7]
    public abstract void RequestNoteModeColors(); // [Header F0 00 20 29 02 0C] [Command 22] [paletteActive 11] [paletteRoot 33] [paletteInScale 44] [paletteOutOfScale 55] [Footer F7]
    public abstract void RequestRotation(); // [Header F0 00 20 29 02 0C] [Command 23] [isRotated 01] [Footer F7]
    public abstract void RequestStartupAnimation(); // [Header F0 00 20 29 02 0C] [Command 78] [intervall 1E] [rgb.r #0 04] [rgb.g #0 00] [rgb.b #0 00] [rgb.r #1 0c] ... [Footer F7]

    #endregion

    #region SysExCallback

    public event Action<LpxVersion>? DeviceInquiryReceived;
    
    public event Action<Layout>? LayoutReceived;
    public event Action<LpxBool, Fader[]>? DawFaderReceived;
    // No read back for Led Lighting
    public event Action<Curve, UInt7>? VelocityCurveReceived;
    // No read back for Text Scrolling
    public event Action<UInt7>? BrightnessReceived;
    public event Action<LpxBool>? LedSleepReceived;
    public event Action<LpxBool, LpxBool>? LedFeedbackReceived;
    public event Action<AftertouchType, AftertouchThreshold>? AftertouchConfigReceived;
    public event Action<LpxBool>? FaderVelocitySensitiveReceived;
    public event Action<LpxBool>? ProgrammerModeReceived;
    public event Action<NoteDrumRackMode>? DawNoteDrumRackModeReceived;
    public event Action<LpxBool>? DawModeReceived;
    // No read back for Clear DAW State
    public event Action<LpxHalfByte>? DrumRackPositionReceived;
    public event Action<Palette, Palette>? SessionButtonColorReceived;
    public event Action<LpxBool>? NoteModeScaleModeReceived;
    public event Action<LpxBool, LpxSignedByte, Transposition, MidiChannel, NoOverlapWidth, Scale>? NoteModeConfigReceived;
    public event Action<Palette>? DawNoteActiveColorReceived;
    public event Action<Palette, Palette, Palette, Palette>? NoteModeColorsReceived;
    public event Action<LpxBool>? RotationReceived;
    public event Action<UInt7, StartupRgb[]>? StartupAnimationReceived;

    protected void InvokeDeviceInquiryReceived(LpxVersion version) => DeviceInquiryReceived?.Invoke(version);
    
    protected void InvokeLayoutReceived(Layout layout) => LayoutReceived?.Invoke(layout);
    protected void InvokeDawFaderReceived(LpxBool isHorizontal, Fader[] fader) => DawFaderReceived?.Invoke(isHorizontal, fader);
    // No read back for Led Lighting
    protected void InvokeVelocityCurveReceived(Curve curve, UInt7 fixedVelocity) => VelocityCurveReceived?.Invoke(curve, fixedVelocity);
    // No read back for Text Scrolling
    protected void InvokeBrightnessReceived(UInt7 brightness) => BrightnessReceived?.Invoke(brightness);
    protected void InvokeLedSleepReceived(LpxBool isLedOn) => LedSleepReceived?.Invoke(isLedOn);
    protected void InvokeLedFeedbackReceived(LpxBool internalOn, LpxBool externalOn) => LedFeedbackReceived?.Invoke(internalOn, externalOn);
    protected void InvokeAftertouchConfigReceived(AftertouchType type, AftertouchThreshold threshold) => AftertouchConfigReceived?.Invoke(type, threshold);
    protected void InvokeFaderVelocitySensitiveReceived(LpxBool velocitySensitive) => FaderVelocitySensitiveReceived?.Invoke(velocitySensitive);
    protected void InvokeProgrammerModeReceived(LpxBool isProgrammerMode) => ProgrammerModeReceived?.Invoke(isProgrammerMode);
    protected void InvokeDawNoteDrumRackModeReceived(NoteDrumRackMode noteDrumRackMode) => DawNoteDrumRackModeReceived?.Invoke(noteDrumRackMode);
    protected void InvokeDawModeReceived(LpxBool isDawModeEnabled) => DawModeReceived?.Invoke(isDawModeEnabled);
    // No read back for Clear DAW State
    protected void InvokeDrumRackPositionReceived(LpxHalfByte position) => DrumRackPositionReceived?.Invoke(position);
    protected void InvokeSessionButtonColorReceived(Palette active, Palette inactive) => SessionButtonColorReceived?.Invoke(active, inactive);
    protected void InvokeNoteModeScaleModeReceived(LpxBool isNoteMode) => NoteModeScaleModeReceived?.Invoke(isNoteMode);
    protected void InvokeNoteModeConfigReceived(LpxBool scaleMode, LpxSignedByte octave, Transposition transposition, MidiChannel channel, NoOverlapWidth width, Scale scale) => NoteModeConfigReceived?.Invoke(scaleMode, octave, transposition, channel, width, scale);
    protected void InvokeDawNoteActiveColorReceived(Palette color) => DawNoteActiveColorReceived?.Invoke(color);
    protected void InvokeNoteModeColorsReceived(Palette paletteActive, Palette paletteRoot, Palette paletteInScale, Palette paletteOutOfScale) => NoteModeColorsReceived?.Invoke(paletteActive, paletteRoot, paletteInScale, paletteOutOfScale);
    protected void InvokeRotationReceived(LpxBool isRotated) => RotationReceived?.Invoke(isRotated);
    protected void InvokeStartupAnimationReceived(UInt7 interval, StartupRgb[] rgbs) => StartupAnimationReceived?.Invoke(interval, rgbs);

    #endregion
}