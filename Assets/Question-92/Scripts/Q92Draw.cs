using UnityEngine;

/// <summary>
/// A real Debug.DrawLine, drawn every frame in the Scene view - which is the
/// point of the tool: the answer arrives as a picture rather than as a number.
/// </summary>
public class Q92Draw : MonoBehaviour
{
    public Transform Eye, Target;
    public bool Blocked;

    static readonly Vector3 Origin = new Vector3(0f, -18000f, 0f);
    float _angle;

    public static Q92Draw Build()
    {
        var host = new GameObject("Q92 Draw Rig");
        host.transform.position = Origin;
        var rig = host.AddComponent<Q92Draw>();

        var eye = new GameObject("Eye");
        eye.transform.SetParent(host.transform, false);
        rig.Eye = eye.transform;

        var target = new GameObject("Target");
        target.transform.SetParent(host.transform, false);
        rig.Target = target.transform;

        // One real collider, so the raycast has something to find.
        var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = "Wall";
        wall.transform.SetParent(host.transform, false);
        wall.transform.localPosition = new Vector3(3f, 0f, 0f);
        wall.transform.localScale = new Vector3(0.6f, 3f, 6f);
        wall.GetComponent<Renderer>().enabled = false;

        return rig;
    }

    void Update()
    {
        _angle += Time.deltaTime * 0.8f;
        Target.localPosition = new Vector3(Mathf.Cos(_angle) * 7f, 0f, Mathf.Sin(_angle) * 7f);

        Vector3 to = Target.position - Eye.position;
        Blocked = Physics.Raycast(Eye.position, to.normalized, to.magnitude);

        // Visible in the Scene view while the game runs, with Gizmos turned on.
        Debug.DrawLine(Eye.position, Target.position, Blocked ? Color.red : Color.green);
        Debug.DrawRay(Target.position, Vector3.up * 1.5f, Color.cyan);
    }
}
