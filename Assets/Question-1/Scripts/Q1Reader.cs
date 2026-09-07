using UnityEngine;

/// <summary>
/// Asks for someone else's singleton twice - once from Awake, once from Start -
/// and remembers what it got each time. No pretending: these are real lookups.
/// </summary>
public class Q1Reader : MonoBehaviour
{
    public bool Ran;
    public bool NullInAwake;
    public bool NullInStart;

    void Awake()
    {
        NullInAwake = Q1Manager.Instance == null;
        if (!NullInAwake) Q1Manager.Instance.Register(name);
    }

    void Start()
    {
        NullInStart = Q1Manager.Instance == null;
        if (!NullInStart) Q1Manager.Instance.Register(name);
        Ran = true;
    }
}
