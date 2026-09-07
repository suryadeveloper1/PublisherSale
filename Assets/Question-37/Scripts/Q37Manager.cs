using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// One Update, one loop. The whole Update Manager pattern is this small.
/// </summary>
public class Q37Manager : MonoBehaviour
{
    public readonly List<Q37Ticker> All = new List<Q37Ticker>();

    /// <summary>1 = everything every frame. 4 = a quarter of them each frame.</summary>
    public int Slice = 1;

    void Update()
    {
        float dt = Time.deltaTime;
        if (Slice <= 1)
        {
            for (int i = 0; i < All.Count; i++) All[i].DoWork(dt);
            return;
        }

        // Time slicing: each object is visited once every Slice frames.
        int start = Time.frameCount % Slice;
        float sliceDt = dt * Slice;
        for (int i = start; i < All.Count; i += Slice) All[i].DoWork(sliceDt);
    }
}
