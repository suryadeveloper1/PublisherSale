using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Runs the same two-second wait three ways, so the panel can destroy the object
/// halfway through and show what each one does about it.
/// </summary>
public class Q53Runner : MonoBehaviour
{
    public static readonly List<string> Log = new List<string>();

    public static void Say(string kind, string message)
    {
        Log.Add(kind + "|" + message);
        while (Log.Count > 12) Log.RemoveAt(0);
    }

    public static void Clear() { Log.Clear(); }

    // ---- 1. A coroutine -----------------------------------------------------
    public IEnumerator RunCoroutine()
    {
        Say("co", "started");
        yield return new WaitForSeconds(2f);
        // If the object was destroyed, this line is never reached at all.
        Say("co", "finished, and touched " + gameObject.name);
    }

    // ---- 2. Plain async, with nothing stopping it ---------------------------
    public async void RunAsyncUnguarded()
    {
        Say("as", "started");
        await Task.Delay(2000);

        // The continuation runs whether this object still exists or not.
        if (this == null)
        {
            Say("as", "RESUMED after the object was destroyed");
            Say("as", "touching anything on it now would throw");
            return;
        }
        Say("as", "finished, and touched " + gameObject.name);
    }

    // ---- 3. Async, told to stop --------------------------------------------
    public async void RunAsyncGuarded()
    {
        Say("gu", "started, with destroyCancellationToken");
        try
        {
            await Task.Delay(2000, destroyCancellationToken);
            Say("gu", "finished, and touched " + gameObject.name);
        }
        catch (OperationCanceledException)
        {
            // This is the normal, expected path when the object goes away.
            Say("gu", "cancelled cleanly - the object was destroyed");
        }
    }
}
