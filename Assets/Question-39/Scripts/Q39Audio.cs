using UnityEngine;

/// <summary>
/// A real MonoBehaviour singleton, written the way it should be - with the guard
/// and the OnDestroy null-out both switchable, so the panel can show what each
/// one is actually doing.
/// </summary>
public class Q39Audio : MonoBehaviour
{
    public static Q39Audio Instance { get; private set; }

    /// <summary>Whether Awake refuses duplicates. Off, so you can watch it go wrong.</summary>
    public static bool Guarded = true;

    /// <summary>Whether OnDestroy clears the static field.</summary>
    public static bool ClearOnDestroy = true;

    public static int Alive;
    public static int Rejected;

    void Awake()
    {
        if (Guarded && Instance != null && Instance != this)
        {
            Rejected++;
            Destroy(gameObject);
            return;                       // the line people leave out
        }
        Instance = this;
        Alive++;
    }

    void OnDestroy()
    {
        if (Alive > 0 && Instance == this) Alive--;
        // Without this, a static field can outlive the object it points at.
        if (ClearOnDestroy && Instance == this) Instance = null;
    }

    /// <summary>True when Instance points at something Unity has already destroyed.</summary>
    public static bool InstanceIsStale()
    {
        // The == null on a UnityEngine.Object is the fake-null check from Q4.
        return !ReferenceEquals(Instance, null) && Instance == null;
    }
}
