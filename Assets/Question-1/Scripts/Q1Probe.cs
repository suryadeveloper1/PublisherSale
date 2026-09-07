using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A real MonoBehaviour that writes its own lifecycle callbacks into a shared
/// log, so the panel can show the order Unity actually used rather than the
/// order a diagram claims.
/// </summary>
public class Q1Probe : MonoBehaviour
{
    public static readonly List<Entry> Log = new List<Entry>();
    static int _seq;

    public struct Entry
    {
        public int Seq;
        public string Who;
        public string Phase;
        public int Frame;
    }

    public string Who = "?";

    public static void Reset() { Log.Clear(); _seq = 0; }

    void Record(string phase)
    {
        Log.Add(new Entry { Seq = ++_seq, Who = Who, Phase = phase, Frame = Time.frameCount });
    }

    void Awake()    { Record("Awake"); }
    void OnEnable() { Record("OnEnable"); }
    void Start()    { Record("Start"); }
}
