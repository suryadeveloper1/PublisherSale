using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The object the Question-5 sections switch off, disable and destroy.
/// It counts its own Update calls and records every lifecycle event, so the
/// readouts on screen are Unity's behaviour rather than a description of it.
/// </summary>
public class Q5Subject : MonoBehaviour
{
    /// <summary>Counts Update calls across every instance, so it survives the object it belongs to.</summary>
    public static int GlobalUpdateCalls;

    public static readonly List<string> Log = new List<string>();

    public int UpdateCalls;

    static void Record(string what)
    {
        Log.Add("frame " + Time.frameCount + "   " + what);
        while (Log.Count > 7) Log.RemoveAt(0);
    }

    public static void ClearLog() { Log.Clear(); }

    void OnEnable()  { Record("OnEnable"); }
    void OnDisable() { Record("OnDisable"); }
    void OnDestroy() { Record("OnDestroy"); }

    void Update()
    {
        UpdateCalls++;
        GlobalUpdateCalls++;
    }
}
