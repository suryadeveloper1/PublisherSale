using UnityEngine;

/// <summary>Section 3 - the three traps, and allocation.</summary>
public class Q16TrapsPanel : LabPanel
{
    public override string TabName { get { return "Traps and NonAlloc"; } }

    protected override void Build()
    {
        BuildTraps();
        BuildAlloc();
        BuildInterview();
    }

    void BuildTraps()
    {
        var card = LabUI.Card(Root, "Traps", "Three things that will bite you", 0, 0, W, 300);

        float cw = (W - 56f - 48f) / 3f;
        Trap(card, 28,                   cw, LabTheme.Red,    "1.  It hits itself",
             "The ray starts at the object's own centre, which is inside its own collider. Either start it slightly " +
             "outside, or take your own layer out of the mask. Half of all broken ground checks are this.");
        Trap(card, 28 + cw + 24f,        cw, LabTheme.Amber,  "2.  RaycastAll is not sorted",
             "The results come back in whatever order the engine found them. If you want the closest one, sort by " +
             "hit.distance yourself. Index 0 is not a promise.");
        Trap(card, 28 + (cw + 24f) * 2f, cw, LabTheme.Violet, "3.  Triggers, maybe",
             "Whether a query hits triggers depends on a project-wide setting called Queries Hit Triggers. Do not " +
             "rely on it - pass QueryTriggerInteraction explicitly in the call.");
    }

    void Trap(Transform card, float x, float cw, Color c, string title, string body)
    {
        LabUI.Box(card, "bar", c).At(x, LabUI.CardTop, 46, 4);
        LabUI.Label(card, "t", title, LabTheme.H1, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(x, LabUI.CardTop + 18, cw, 30);
        LabUI.Label(card, "b", body, 17, LabTheme.InkMid).At(x, LabUI.CardTop + 56, cw, 130);
    }

    void BuildAlloc()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Alloc", "Alloc and NonAlloc", 0, 324, cw, 456);

        LabUI.Label(card, "b",
            "RaycastAll and OverlapSphere build a brand new array on every call. Called once when a grenade goes " +
            "off, that is completely fine. Called every frame from Update, it is a steady drip of garbage.\n\n" +
            "The NonAlloc versions take an array you already own and fill it in, and return how many they wrote. " +
            "Zero allocation.\n\n" +
            "The part people get wrong: <b>loop to the returned count, not to array.Length.</b> The rest of the " +
            "array is whatever was in it last time.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 190);

        LabUI.Label(card, "c",
            "<color=#97A6BE>// allocated once, reused forever</color>\n" +
            "private readonly Collider[] hits = new Collider[16];\n\n" +
            "void Explode()\n" +
            "{\n" +
            "    int n = Physics.OverlapSphereNonAlloc(\n" +
            "                transform.position, 5f, hits, enemyMask);\n" +
            "\n" +
            "    for (int i = 0; i < n; i++)          <color=#4ADE80>// n, not hits.Length</color>\n" +
            "        if (hits[i].TryGetComponent(out Enemy e))\n" +
            "            e.Damage(50);\n" +
            "}",
            LabTheme.Small, LabTheme.Ink).At(28, 276, cw - 56, 170);
    }

    void BuildInterview()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Iv", "Say this in an interview", cw + 24f, 324, cw, 456);

        LabUI.Label(card, "t",
            "\"Raycast gives me the first hit along a thin line. SphereCast is the same line with a radius, so it " +
            "catches things a thin ray slides past - that is what I use for camera collision. OverlapSphere is not " +
            "a line at all, it just returns everything inside a radius, so blast damage. RaycastAll gives every hit " +
            "along the line, but it is not sorted, so I sort by distance myself.\n\n" +
            "For the mask I always use a LayerMask field in the Inspector, or 1 shifted left by the layer number - " +
            "passing the layer number straight in builds the wrong mask and the query silently returns nothing.\n\n" +
            "And if the query runs every frame I use the NonAlloc version so there is no per-frame garbage.\"",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 260);

        LabUI.Hairline(card, 28, 350, cw - 56);
        LabUI.Label(card, "try",
            "<b>The debugging habit worth having</b>\n\n" +
            "Put Debug.DrawRay(origin, direction * distance, Color.red, 1f) on the line right next to every " +
            "raycast, turn Gizmos on, and press Play.\n\n" +
            "Half of all raycast bugs answer themselves the moment you can see the ray - it is starting in the " +
            "wrong place, or pointing in the wrong direction.",
            LabTheme.Small, LabTheme.InkMid).At(28, 366, cw - 56, 90);
    }
}
