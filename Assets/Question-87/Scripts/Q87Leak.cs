using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The three things that grow with time, all real: a static registry nothing
/// removes from, event subscribers nothing unsubscribes, and textures nothing
/// destroys. The counters and the heap are read, not modelled.
/// </summary>
public class Q87Leak
{
    // The classic: a static list that outlives everything put in it.
    static readonly List<object> Registry = new List<object>();

    event Action OnSceneLoaded;

    readonly List<Texture2D> _textures = new List<Texture2D>();

    public bool CleanUp;
    public int Rounds;
    public long HeapAtStart;
    public float Started;

    public int RegistryCount { get { return Registry.Count; } }
    public int TextureCount { get { return _textures.Count; } }

    public int Subscribers
    {
        get
        {
            var d = OnSceneLoaded;
            return d == null ? 0 : d.GetInvocationList().Length;
        }
    }

    public void Begin()
    {
        Reset();
        HeapAtStart = GC.GetTotalMemory(false);
        Started = Time.unscaledTime;
    }

    public void Reset()
    {
        Registry.Clear();
        OnSceneLoaded = null;
        for (int i = 0; i < _textures.Count; i++)
            if (_textures[i] != null) UnityEngine.Object.Destroy(_textures[i]);
        _textures.Clear();
        Rounds = 0;
        HeapAtStart = GC.GetTotalMemory(false);
        Started = Time.unscaledTime;
    }

    /// <summary>One "wave" - the sort of thing that happens over and over as you play.</summary>
    public void Round()
    {
        Rounds++;

        // 1 - twenty enemies register themselves somewhere central.
        for (int i = 0; i < 20; i++) Registry.Add(new float[64]);

        // 2 - something subscribes to an event on scene load.
        OnSceneLoaded += Handler;

        // 3 - and a texture is created for the new content.
        var t = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        t.name = "Q87 Round " + Rounds;
        _textures.Add(t);

        if (!CleanUp) return;

        // The tidy version - what every one of those three needs, and what gets
        // forgotten exactly once.
        Registry.RemoveRange(Registry.Count - 20, 20);
        OnSceneLoaded -= Handler;
        UnityEngine.Object.Destroy(_textures[_textures.Count - 1]);
        _textures.RemoveAt(_textures.Count - 1);
    }

    static void Handler() { }

    public long HeapNow { get { return GC.GetTotalMemory(false); } }
    public long HeapGrowth { get { return HeapNow - HeapAtStart; } }
    public float Minutes { get { return (Time.unscaledTime - Started) / 60f; } }
}
