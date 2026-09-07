using UnityEngine;

/// <summary>
/// One real ParticleSystem, in front of the camera, whose size and count the
/// panel drives. Everything the panel prints about it is read back off it.
/// </summary>
public class Q69Rig : MonoBehaviour
{
    public ParticleSystem PS;

    public static Q69Rig Build()
    {
        var host = new GameObject("Q69 Particles");
        host.transform.position = new Vector3(0f, 0f, 14f);
        var rig = host.AddComponent<Q69Rig>();

        rig.PS = host.AddComponent<ParticleSystem>();

        var main = rig.PS.main;
        main.loop = true;
        main.startLifetime = 2.2f;
        main.startSpeed = 1.4f;
        main.startColor = new Color(1f, 0.7f, 0.35f, 0.35f);
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = 500;

        var shape = rig.PS.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 2f;

        var emission = rig.PS.emission;
        emission.enabled = true;

        var r = rig.PS.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = new Material(PickShader()) { name = "Q69 Particle" };
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;

        rig.Apply(500, 0.5f);
        return rig;
    }

    static Shader PickShader()
    {
        var s = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (s == null) s = Shader.Find("Particles/Standard Unlit");
        if (s == null) s = Shader.Find("Sprites/Default");
        return s;
    }

    /// <summary>Push a count and a size onto the real system.</summary>
    public void Apply(int count, float size)
    {
        var main = PS.main;
        main.maxParticles = count;
        main.startSize = new ParticleSystem.MinMaxCurve(size);

        var emission = PS.emission;
        emission.rateOverTime = new ParticleSystem.MinMaxCurve(count / Mathf.Max(0.1f, main.startLifetime.constant));
    }

    public int LiveParticles()
    {
        return PS == null ? 0 : PS.particleCount;
    }

    /// <summary>
    /// Total quad area these particles cover, in square metres. Arithmetic on the
    /// system's own settings - a particle is a square of side startSize.
    /// </summary>
    public float QuadArea()
    {
        if (PS == null) return 0f;
        float s = PS.main.startSize.constant;
        return PS.particleCount * s * s;
    }
}
