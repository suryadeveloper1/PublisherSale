using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The classic "manager that survives scene changes".
///
/// Guarded = the Awake check that destroys a duplicate. Turn it off and this
/// behaves exactly like the version every project ships once.
/// </summary>
public class Q11Manager : MonoBehaviour
{
    public static Q11Manager Instance;

    /// <summary>Every manager that is currently alive, so the panel can count them.</summary>
    public static readonly List<Q11Manager> Alive = new List<Q11Manager>();

    /// <summary>Set before the object is enabled. False reproduces the bug.</summary>
    public static bool Guarded = true;

    void Awake()
    {
        if (Guarded && Instance != null && Instance != this)
        {
            // I am the duplicate. Stand down.
            Destroy(gameObject);
            return;                       // the return matters - without it the
        }                                 // rest of Awake still runs on a dead object

        Instance = this;
        Alive.Add(this);
        // The real call would be DontDestroyOnLoad(gameObject). The panel models
        // scene changes rather than loading real scenes, so it keeps the object
        // itself and only destroys what a scene change would have taken.
    }

    void OnDestroy()
    {
        Alive.Remove(this);
        if (Instance == this) Instance = null;
    }

    public static void Clear()
    {
        for (int i = Alive.Count - 1; i >= 0; i--)
            if (Alive[i] != null) Destroy(Alive[i].gameObject);
        Alive.Clear();
        Instance = null;
    }
}
