using UnityEngine;

/// <summary>
/// A faithful model of what a Rigidbody does with AddForce(ForceMode.Force).
///
/// Unity does not apply a force the moment you call AddForce. It ADDS it to an
/// accumulator, and the accumulated total is applied once, at the next physics
/// step. So if you call AddForce from Update, the number of times it lands in a
/// single step is decided by the player's frame rate:
///
///     200 FPS with a 50 Hz physics step  ->  4 calls per step   ->  4x the force
///      10 FPS with a 50 Hz physics step  ->  1 call per 5 steps ->  1/5 the force
///
/// Calling it from FixedUpdate always means exactly one call per step, on every
/// machine. That is the whole reason physics belongs in FixedUpdate.
///
/// (Mass is 1 here, and a little drag is added so the block settles at a speed
/// you can actually read off the screen.)
/// </summary>
public class Q2Thruster : MonoBehaviour
{
    public const float Force = 280f;
    public const float Drag  = 1.2f;

    public bool AddForceInUpdate;      // true = the bug

    public RectTransform Body;
    public float TrackX;
    public float TrackLength = 1040f;
    public float LaneY;

    public float Speed { get { return _v; } }
    public int   CallsPerStep { get; private set; }

    float _pending, _v, _x;
    int   _calls;

    void Update()
    {
        // THE BUG: one AddForce per rendered frame, whatever that rate happens to be.
        if (AddForceInUpdate)
        {
            _pending += Force;
            _calls++;
        }

        if (Body != null)
            Body.anchoredPosition = new Vector2(TrackX + _x, -LaneY);
    }

    void FixedUpdate()
    {
        // THE FIX: one AddForce per physics step, identical on every machine.
        if (!AddForceInUpdate)
        {
            _pending += Force;
            _calls++;
        }

        float dt = Time.deltaTime;      // inside FixedUpdate this is fixedDeltaTime

        _v += _pending * dt;            // everything accumulated since the last step
        _v -= _v * Drag * dt;
        _x += _v * dt;

        if (_x > TrackLength) _x -= TrackLength;   // the lane loops

        CallsPerStep = _calls;
        _calls = 0;
        _pending = 0f;
    }

    public void ResetRun()
    {
        _pending = 0f;
        _v = 0f;
        _x = 0f;
    }
}
