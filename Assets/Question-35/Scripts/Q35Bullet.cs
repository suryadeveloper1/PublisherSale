using UnityEngine;

/// <summary>
/// A deliberately ordinary pooled object: it carries state, so forgetting to
/// reset it is visible rather than theoretical.
/// </summary>
public class Q35Bullet : MonoBehaviour
{
    public static int AwakeCount;      // how many times Awake has actually run
    public static int LiveCount;

    public Vector3 Velocity;
    public float   Life;
    public int     Pierce;
    public bool    InPool;

    void Awake() { AwakeCount++; }

    void OnEnable()  { LiveCount++; }
    void OnDisable() { LiveCount--; }

    /// <summary>What every pooled object needs and half of them do not have.</summary>
    public void ResetState()
    {
        Velocity = Vector3.forward * 30f;
        Life     = 2f;
        Pierce   = 1;
    }

    /// <summary>Fire it without resetting - the number-one pooling bug.</summary>
    public void UseDirty()
    {
        Velocity += Vector3.right * 3f;   // last flight's drift, kept
        Life     -= 0.4f;                 // and last flight's remaining time
        Pierce--;
    }
}
