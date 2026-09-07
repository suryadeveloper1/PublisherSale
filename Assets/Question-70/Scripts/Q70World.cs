using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A real grid of objects, a real wall with a real collider, and a real camera
/// whose frustum is tested with Unity's own GeometryUtility. The classification
/// each frame is measured, not scripted.
/// </summary>
public class Q70World : MonoBehaviour
{
    public enum Vis { Outside, Occluded, Lod0, Lod1, Lod2, TooFar }

    // Triangle counts for the three levels. These are a plausible asset, not a
    // measurement - the point is the ratio, and each level is under half the last.
    public static readonly int[] LodTris = { 10000, 4000, 1500 };

    public Camera Probe;
    public bool UseOcclusion = true;
    public bool UseLod = true;

    public readonly List<Transform> Items = new List<Transform>();
    public readonly List<Vis> State = new List<Vis>();
    public Vector3 WallA, WallB;

    public int Outside, Occluded, LodCulled, Drawn;
    public long Triangles;

    const int Side = 13;
    const float Step = 5.5f;
    const int WallLayer = 4;                        // borrow a built-in layer for the wall
    static readonly Vector3 Origin = new Vector3(0f, -6000f, 0f);

    readonly List<Renderer> _rend = new List<Renderer>();
    float _angle;

    public float Extent { get { return Side * Step * 0.5f; } }
    public Vector3 ProbePos { get { return Probe.transform.position - Origin; } }
    public Quaternion ProbeRot { get { return Probe.transform.rotation; } }
    public float Fov { get { return Probe.fieldOfView; } }
    public float Far { get { return Probe.farClipPlane; } }

    public static Q70World Build()
    {
        var host = new GameObject("Q70 World");
        host.transform.position = Origin;
        var w = host.AddComponent<Q70World>();
        w.BuildGrid();
        w.BuildWall();
        w.BuildProbe();
        return w;
    }

    void BuildGrid()
    {
        for (int x = 0; x < Side; x++)
        for (int z = 0; z < Side; z++)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "Prop";
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3((x - Side * 0.5f) * Step, 1.5f, (z - Side * 0.5f) * Step);
            go.transform.localScale = new Vector3(2f, 3f, 2f);
            Destroy(go.GetComponent<Collider>());          // only the wall blocks sight

            var r = go.GetComponent<Renderer>();
            r.enabled = false;                             // bounds stay valid; nothing is drawn
            _rend.Add(r);
            Items.Add(go.transform);
            State.Add(Vis.Outside);
        }
    }

    void BuildWall()
    {
        var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = "Wall";
        wall.layer = WallLayer;
        wall.transform.SetParent(transform, false);
        wall.transform.localPosition = new Vector3(0f, 3f, 14f);
        wall.transform.localScale = new Vector3(46f, 6f, 1.5f);
        wall.GetComponent<Renderer>().enabled = false;

        WallA = new Vector3(-23f, 0f, 14f);
        WallB = new Vector3( 23f, 0f, 14f);
    }

    void BuildProbe()
    {
        var go = new GameObject("Probe Camera");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = Vector3.up * 2f;

        Probe = go.AddComponent<Camera>();
        Probe.fieldOfView = 55f;
        Probe.nearClipPlane = 0.3f;
        Probe.farClipPlane = 42f;
        Probe.enabled = false;                             // never renders; we only want its frustum
    }

    void Update()
    {
        _angle += Time.deltaTime * 22f;
        Probe.transform.localRotation = Quaternion.Euler(0f, _angle, 0f);
        Classify();
    }

    void Classify()
    {
        var planes = GeometryUtility.CalculateFrustumPlanes(Probe);
        Vector3 eye = Probe.transform.position;
        float tan = Mathf.Tan(Probe.fieldOfView * 0.5f * Mathf.Deg2Rad) * 2f;
        int wallMask = 1 << WallLayer;

        Outside = 0; Occluded = 0; LodCulled = 0; Drawn = 0; Triangles = 0;

        for (int i = 0; i < Items.Count; i++)
        {
            Bounds b = _rend[i].bounds;

            // Door one - Unity's own frustum test, the same one it runs every frame.
            if (!GeometryUtility.TestPlanesAABB(planes, b))
            {
                State[i] = Vis.Outside;
                Outside++;
                continue;
            }

            // Door two - is a wall in the way? A real linecast against a real collider.
            if (UseOcclusion && Physics.Linecast(eye, b.center, wallMask))
            {
                State[i] = Vis.Occluded;
                Occluded++;
                continue;
            }

            // Door three - how much of the screen does it fill?
            float d = Vector3.Distance(eye, b.center);
            float rel = (b.size.y / Mathf.Max(0.001f, d)) / tan;

            int level;
            if (!UseLod)          level = 0;
            else if (rel > 0.055f) level = 0;
            else if (rel > 0.028f) level = 1;
            else if (rel > 0.012f) level = 2;
            else                   level = 3;

            if (level == 3)
            {
                State[i] = Vis.TooFar;
                LodCulled++;
                continue;
            }

            State[i] = level == 0 ? Vis.Lod0 : level == 1 ? Vis.Lod1 : Vis.Lod2;
            Triangles += LodTris[level];
            Drawn++;
        }
    }
}
