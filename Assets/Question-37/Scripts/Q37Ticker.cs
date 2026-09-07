using UnityEngine;

/// <summary>
/// One object's worth of per-frame work. In the first mode Unity calls Update on
/// each of these; in the others this component is disabled and a manager calls
/// DoWork instead. The work itself is identical either way.
/// </summary>
public class Q37Ticker : MonoBehaviour
{
    public static long Ticks;

    float _phase;

    void Update() { DoWork(Time.deltaTime); }

    /// <summary>Deliberately trivial - the point is the call, not the body.</summary>
    public void DoWork(float dt)
    {
        _phase += dt;
        if (_phase > 1000f) _phase = 0f;
        Ticks++;
    }
}
