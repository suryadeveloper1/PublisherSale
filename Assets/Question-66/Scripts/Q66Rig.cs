using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A grid of real renderers, inside the camera's view so they genuinely render,
/// and behind the lab's opaque background so they are not in the way.
/// </summary>
public class Q66Rig : MonoBehaviour
{
    public readonly List<Renderer> Renderers = new List<Renderer>();
    public Material Shared;

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly int ColorId     = Shader.PropertyToID("_Color");
    static MaterialPropertyBlock _mpb;

    public static Q66Rig Build(string name, int count)
    {
        var host = new GameObject(name);
        var rig = host.AddComponent<Q66Rig>();

        rig.Shared = new Material(PickShader());
        rig.Shared.name = "Crate";
        rig.Shared.enableInstancing = true;          // condition one of three

        int cols = Mathf.CeilToInt(Mathf.Sqrt(count * 1.8f));
        for (int i = 0; i < count; i++)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "Crate " + i;
            go.transform.SetParent(host.transform, false);
            Object.Destroy(go.GetComponent<Collider>());

            int cx = i % cols, cy = i / cols;
            go.transform.localPosition = new Vector3(-8f + cx * 0.42f, 4.2f - cy * 0.42f, 6f);
            go.transform.localScale = Vector3.one * 0.3f;

            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = rig.Shared;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            rig.Renderers.Add(r);
        }
        return rig;
    }

    static Shader PickShader()
    {
        var s = Shader.Find("Universal Render Pipeline/Lit");
        if (s == null) s = Shader.Find("Standard");
        if (s == null) s = Shader.Find("Sprites/Default");
        return s;
    }

    /// <summary>The wrong way: touching .material clones it, per renderer.</summary>
    public void ColourByMaterial()
    {
        for (int i = 0; i < Renderers.Count; i++)
        {
            var c = Color.HSVToRGB(i / (float)Renderers.Count, 0.6f, 0.9f);
            Renderers[i].material.color = c;
        }
    }

    /// <summary>The right way: a per-renderer override, and no material is created.</summary>
    public void ColourByBlock()
    {
        if (_mpb == null) _mpb = new MaterialPropertyBlock();
        for (int i = 0; i < Renderers.Count; i++)
        {
            var c = Color.HSVToRGB(i / (float)Renderers.Count, 0.6f, 0.9f);
            Renderers[i].GetPropertyBlock(_mpb);
            _mpb.SetColor(BaseColorId, c);
            _mpb.SetColor(ColorId, c);
            Renderers[i].SetPropertyBlock(_mpb);
        }
    }

    /// <summary>Back to one material, one colour, no overrides.</summary>
    public void Plain()
    {
        for (int i = 0; i < Renderers.Count; i++)
        {
            Renderers[i].SetPropertyBlock(null);
            Renderers[i].sharedMaterial = Shared;
        }
    }

    /// <summary>How many distinct materials the renderers are actually pointing at.</summary>
    public int DistinctMaterials()
    {
        var seen = new List<Material>();
        for (int i = 0; i < Renderers.Count; i++)
        {
            var m = Renderers[i].sharedMaterial;
            if (m != null && !seen.Contains(m)) seen.Add(m);
        }
        return seen.Count;
    }
}
