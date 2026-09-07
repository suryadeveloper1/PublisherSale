using System.Collections;
using UnityEngine;

/// <summary>
/// Hosts the coroutines the Question-6 sections run. Every demo uses a real
/// coroutine on a real MonoBehaviour, so when one dies it dies for Unity's own
/// reasons rather than because a script decided to stop drawing a bar.
/// </summary>
public class Q6Runner : MonoBehaviour
{
    // ---- progress bar demos ---------------------------------------------
    public float Progress;          // 0..1
    public bool  Running;

    // ---- chunk demo -------------------------------------------------------
    public int  ChunksDone, ChunkTotal;
    public int  LastChunkFrame = -1;
    public int  CoroutineThreadId;

    Coroutine _c;

    // A cached wait, reused forever. Creating one per loop is pure GC litter.
    readonly WaitForSeconds _tick = new WaitForSeconds(0.05f);

    public void StopIt()
    {
        if (_c != null) StopCoroutine(_c);
        _c = null;
        Running = false;
    }

    /// <summary>Fills over `seconds`, one step per frame. Ignores timeScale.</summary>
    public void BeginPerFrame(float seconds)
    {
        StopIt();
        Progress = 0f;
        Running = true;
        _c = StartCoroutine(PerFrame(seconds));
    }

    IEnumerator PerFrame(float seconds)
    {
        float t = 0f;
        while (t < seconds)
        {
            yield return null;                  // "carry on next frame from here"
            t += Time.unscaledDeltaTime;
            Progress = Mathf.Clamp01(t / seconds);
        }
        Progress = 1f;
        Running = false;
    }

    /// <summary>Fills using WaitForSeconds (game time) or WaitForSecondsRealtime (wall clock).</summary>
    public void BeginWait(float seconds, bool realtime)
    {
        StopIt();
        Progress = 0f;
        Running = true;
        _c = StartCoroutine(Waiting(seconds, realtime));
    }

    IEnumerator Waiting(float seconds, bool realtime)
    {
        float t = 0f;
        while (t < seconds)
        {
            if (realtime) yield return new WaitForSecondsRealtime(0.05f);
            else          yield return _tick;   // WaitForSeconds - game time
            t += 0.05f;
            Progress = Mathf.Clamp01(t / seconds);
        }
        Progress = 1f;
        Running = false;
    }

    /// <summary>Runs `n` pieces of work, one per frame, optionally a slow one.</summary>
    public void BeginChunks(int n, bool heavy)
    {
        StopIt();
        ChunksDone = 0;
        ChunkTotal = n;
        Running = true;
        _c = StartCoroutine(Chunks(n, heavy));
    }

    IEnumerator Chunks(int n, bool heavy)
    {
        for (int i = 0; i < n; i++)
        {
            // This is the whole trick: the work happens on the main thread, in
            // the middle of a normal frame. Only the waiting is spread out.
            CoroutineThreadId = System.Threading.Thread.CurrentThread.ManagedThreadId;
            LastChunkFrame = Time.frameCount;

            if (heavy)
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                while (sw.Elapsed.TotalMilliseconds < 110.0) { }
            }

            ChunksDone = i + 1;
            yield return null;
        }
        Running = false;
    }
}
