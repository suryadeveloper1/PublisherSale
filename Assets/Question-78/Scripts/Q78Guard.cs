using UnityEngine;

/// <summary>
/// The movement check, implemented. The server keeps its own position and will
/// only accept a claim that could have been reached in the time available.
/// </summary>
public class Q78Guard
{
    public const float TickSeconds = 0.02f;
    public const float MaxSpeed = 6f;
    public const float Tolerance = 1.15f;          // a little slack, for honest players on a bad line
    public const float Limit = 6f;

    public float CheatMultiplier = 1f;             // 1 is an honest client
    public bool SnapBack = true;                   // reject and correct, rather than accept

    public int Tick;
    public float ClientPos;                        // what the client claims it is at
    public float ServerPos;                        // what the server is prepared to believe
    public int Accepted, Rejected;
    public float LastClaimed, LastAllowed;
    public bool LastWasRejected;

    public void Reset()
    {
        Tick = 0;
        ClientPos = ServerPos = 0f;
        Accepted = Rejected = 0;
        LastWasRejected = false;
    }

    public void Teleport()
    {
        ClientPos = Mathf.Clamp(ClientPos + 4.5f, -Limit, Limit);
    }

    public void Advance()
    {
        // ---- the client moves itself, honestly or otherwise ----
        float move = Mathf.Sin(Tick * 0.03f);
        ClientPos = Mathf.Clamp(ClientPos + move * MaxSpeed * CheatMultiplier * TickSeconds, -Limit, Limit);

        // ---- and the server decides whether that was possible ----
        LastAllowed = MaxSpeed * TickSeconds * Tolerance;
        LastClaimed = Mathf.Abs(ClientPos - ServerPos);

        if (LastClaimed <= LastAllowed)
        {
            ServerPos = ClientPos;
            Accepted++;
            LastWasRejected = false;
        }
        else
        {
            Rejected++;
            LastWasRejected = true;
            // The server does not kick. It simply refuses the claim and sends
            // back the position it is willing to stand behind.
            if (SnapBack) ClientPos = ServerPos;
        }

        Tick++;
    }

    public float RejectPercent
    {
        get
        {
            int total = Accepted + Rejected;
            return total == 0 ? 0f : 100f * Rejected / total;
        }
    }
}
