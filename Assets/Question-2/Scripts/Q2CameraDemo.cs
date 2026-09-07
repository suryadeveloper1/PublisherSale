using UnityEngine;

/// <summary>
/// The thing both cameras are chasing. It moves in Update, and its speed keeps
/// changing, which is what turns a one-frame lag into visible jitter rather
/// than a constant offset you would never notice.
/// Execution order: default (0).
/// </summary>
public class Q2FollowTarget : MonoBehaviour
{
    public float X;
    public RectTransform[] Bodies;
    public float WorldMid = 1400f;
    public float BodyY = 76f;
    public float BodySize = 44f;

    float _t;

    void Update()
    {
        _t += Time.deltaTime;
        X = Mathf.Sin(_t * 1.15f) * 320f + Mathf.Sin(_t * 4.9f) * 90f;

        if (Bodies == null) return;
        for (int i = 0; i < Bodies.Length; i++)
        {
            if (Bodies[i] == null) continue;
            Bodies[i].anchoredPosition = new Vector2(WorldMid + X - BodySize * 0.5f, -BodyY);
        }
    }
}

/// <summary>
/// The broken camera: it follows in Update.
///
/// Execution order -150 puts it ahead of the target, so it always reads LAST
/// frame's position. In a real project you would not write that attribute - you
/// simply have no guarantee which Update runs first, so the camera lands ahead
/// of the player on some frames and behind it on others. That is the jitter.
/// </summary>
[DefaultExecutionOrder(-150)]
public class Q2FollowInUpdate : MonoBehaviour
{
    public Q2FollowTarget Target;
    public RectTransform World;
    public float ViewW;
    public float WorldMid = 1400f;

    void Update()
    {
        if (Target == null || World == null) return;
        World.anchoredPosition = new Vector2(ViewW * 0.5f - (WorldMid + Target.X), 0f);
    }
}

/// <summary>
/// The correct camera: it follows in LateUpdate, which Unity guarantees runs
/// after every Update in the frame. The position it reads is always current.
/// </summary>
public class Q2FollowInLateUpdate : MonoBehaviour
{
    public Q2FollowTarget Target;
    public RectTransform World;
    public float ViewW;
    public float WorldMid = 1400f;

    void LateUpdate()
    {
        if (Target == null || World == null) return;
        World.anchoredPosition = new Vector2(ViewW * 0.5f - (WorldMid + Target.X), 0f);
    }
}

/// <summary>
/// Measures how far each square ended up from the centre line.
/// Execution order +20000 makes this the last LateUpdate of the frame, so both
/// cameras have already finished their work by the time it looks.
/// </summary>
[DefaultExecutionOrder(20000)]
public class Q2FollowMeter : MonoBehaviour
{
    public RectTransform BadWorld, BadBody, GoodWorld, GoodBody;
    public float ViewW, BodySize;

    public float BadOffset, GoodOffset;

    void LateUpdate()
    {
        BadOffset  = Offset(BadWorld,  BadBody);
        GoodOffset = Offset(GoodWorld, GoodBody);
    }

    float Offset(RectTransform world, RectTransform body)
    {
        if (world == null || body == null) return 0f;
        float screenX = world.anchoredPosition.x + body.anchoredPosition.x + BodySize * 0.5f;
        return screenX - ViewW * 0.5f;
    }
}
