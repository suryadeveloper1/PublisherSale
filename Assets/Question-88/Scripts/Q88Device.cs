using UnityEngine;

/// <summary>
/// The whole point of the answer: the game knows only this. Which implementation
/// is behind it is decided in exactly one place.
/// </summary>
public interface IQ88Device
{
    string Name { get; }
    float Battery();
    string Share(string text);
    bool CanVibrate();
}

/// <summary>Editor and unknown platforms: fixed values, and a log line.</summary>
public class Q88Fake : IQ88Device
{
    public string Name { get { return "FakeDevice"; } }
    public float Battery() { return 0.75f; }
    public string Share(string text) { return "Debug.Log(\"share: " + text + "\")"; }
    public bool CanVibrate() { return false; }
}

/// <summary>What Unity itself already provides, before any plugin is written.</summary>
public class Q88UnityDevice : IQ88Device
{
    public string Name { get { return "UnityDevice"; } }
    public float Battery() { return SystemInfo.batteryLevel; }
    public string Share(string text) { return "Application.OpenURL(...) - no native sheet"; }
    public bool CanVibrate() { return SystemInfo.supportsVibration; }
}

/// <summary>
/// A stand-in for the Android implementation, so the shape can be shown without
/// a device. The real one calls into Java through AndroidJavaObject.
/// </summary>
public class Q88AndroidShape : IQ88Device
{
    public string Name { get { return "AndroidDevice"; } }
    public float Battery() { return SystemInfo.batteryLevel; }

    public string Share(string text)
    {
        return "new AndroidJavaObject(\"android.content.Intent\") ... startActivity";
    }

    public bool CanVibrate() { return true; }
}

/// <summary>The same, for iOS - a DllImport into an extern \"C\" function.</summary>
public class Q88IosShape : IQ88Device
{
    public string Name { get { return "IosDevice"; } }
    public float Battery() { return SystemInfo.batteryLevel; }
    public string Share(string text) { return "_ShareText(text)  ->  UIActivityViewController"; }
    public bool CanVibrate() { return true; }
}

/// <summary>
/// The one place in the whole project that knows which platform this is. In a
/// real project this is compiled with #if; here every option stays available so
/// the pattern can be shown, and the compiled choice is reported alongside.
/// </summary>
public static class Q88Device
{
    public static IQ88Device Current = Compiled();

    public static IQ88Device Compiled()
    {
#if UNITY_EDITOR
        return new Q88Fake();
#elif UNITY_ANDROID
        return new Q88AndroidShape();
#elif UNITY_IOS
        return new Q88IosShape();
#else
        return new Q88Fake();
#endif
    }

    public static string CompiledName
    {
        get
        {
#if UNITY_EDITOR
            return "UNITY_EDITOR  ->  FakeDevice";
#elif UNITY_ANDROID
            return "UNITY_ANDROID  ->  AndroidDevice";
#elif UNITY_IOS
            return "UNITY_IOS  ->  IosDevice";
#else
            return "no platform matched  ->  FakeDevice";
#endif
        }
    }
}
