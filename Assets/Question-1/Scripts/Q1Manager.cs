using UnityEngine;

/// <summary>A perfectly ordinary singleton, claiming Instance in its own Awake.</summary>
public class Q1Manager : MonoBehaviour
{
    public static Q1Manager Instance;

    public int Registered;

    void Awake()  { Instance = this; }
    void OnDestroy() { if (Instance == this) Instance = null; }

    public void Register(string who) { Registered++; }
}
