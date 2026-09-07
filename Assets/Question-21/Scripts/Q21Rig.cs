using UnityEngine;

/// <summary>
/// Three real renderers sharing one real material asset, parked off camera.
/// Everything the panel reports is read back off these objects.
/// </summary>
public class Q21Rig : MonoBehaviour
{
    public const int Count = 3;

    public Renderer[] Renderers = new Renderer[Count];
    public Material   Shared;

    /// <summary>Materials this rig has orphaned by touching .material.</summary>
    public int Orphaned;

    public static Q21Rig Build(string name)
    {
        var host = new GameObject(name);
        host.transform.position = new Vector3(0f, 0f, 400f);   // out of the camera's way
        var rig = host.AddComponent<Q21Rig>();

        rig.Shared = new Material(PickShader());
        rig.Shared.name = "Enemy_Red";
        rig.Shared.color = new Color(0.98f, 0.44f, 0.52f);

        for (int i = 0; i < Count; i++)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "Enemy " + (i + 1);
            go.transform.SetParent(host.transform, false);
            go.transform.localPosition = new Vector3(i * 2f, 0f, 0f);
            Object.Destroy(go.GetComponent<Collider>());       // nothing here needs physics
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = rig.Shared;
            rig.Renderers[i] = r;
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

    /// <summary>Writes straight to the asset every renderer points at. No copies.</summary>
    public void TintShared(Color c)
    {
        for (int i = 0; i < Count; i++)
            Renderers[i].sharedMaterial.color = c;
    }

    /// <summary>Touching .material is what makes the copy - the assignment is incidental.</summary>
    public void TintInstanced(Color c)
    {
        for (int i = 0; i < Count; i++)
        {
            bool wasShared = Renderers[i].sharedMaterial == Shared;
            Renderers[i].material.color = c;
            if (wasShared) Orphaned++;
        }
    }

    /// <summary>How many of the three still point at the one asset.</summary>
    public int SharingAsset()
    {
        int n = 0;
        for (int i = 0; i < Count; i++)
            if (Renderers[i].sharedMaterial == Shared) n++;
        return n;
    }

    /// <summary>A per-renderer override that costs no material at all.</summary>
    public void TintBlock(Color c)
    {
        var mpb = new MaterialPropertyBlock();
        for (int i = 0; i < Count; i++)
        {
            Renderers[i].GetPropertyBlock(mpb);
            mpb.SetColor("_BaseColor", c);
            mpb.SetColor("_Color", c);
            Renderers[i].SetPropertyBlock(mpb);
        }
    }

    /// <summary>Hands every renderer back to the one asset.</summary>
    public void BackToAsset()
    {
        for (int i = 0; i < Count; i++)
        {
            Renderers[i].SetPropertyBlock(null);
            Renderers[i].sharedMaterial = Shared;
        }
        Orphaned = 0;
    }

    public string MaterialName(int i)
    {
        return Renderers[i].sharedMaterial != null ? Renderers[i].sharedMaterial.name : "(none)";
    }

    /// <summary>The engine-side identity of the material this renderer draws with.</summary>
    public string MaterialId(int i)
    {
        var m = Renderers[i].sharedMaterial;
        return m != null ? m.GetEntityId().ToString() : "-";
    }
}
