using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - the notch, and the two habits that cause most of the rest.
/// The safe area shown is this machine's own Screen.safeArea.
/// </summary>
public class Q31SafePanel : LabPanel
{
    public override string TabName { get { return "Safe area, and two habits"; } }

    protected override void Build()
    {
        BuildSafe();
        BuildMistakes();
    }

    void BuildSafe()
    {
        var card = LabUI.Card(Root, "S", "The notch, and the script every mobile project needs", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "[RequireComponent(typeof(RectTransform))]\n" +
            "public class SafeAreaFitter : MonoBehaviour\n" +
            "{\n" +
            "    RectTransform rt;\n" +
            "    Rect last;\n" +
            "\n" +
            "    void Awake() { rt = (RectTransform)transform; Apply(); }\n" +
            "\n" +
            "    void Update()\n" +
            "    {\n" +
            "        if (Screen.safeArea != last) Apply();   <color=#97A6BE>// rotation changes it</color>\n" +
            "    }\n" +
            "\n" +
            "    void Apply()\n" +
            "    {\n" +
            "        last = Screen.safeArea;\n" +
            "        var min = last.position;\n" +
            "        var max = last.position + last.size;\n" +
            "        min.x /= Screen.width;  min.y /= Screen.height;\n" +
            "        max.x /= Screen.width;  max.y /= Screen.height;\n" +
            "        rt.anchorMin = min;\n" +
            "        rt.anchorMax = max;      <color=#4ADE80>// the whole UI moves inside, once</color>\n" +
            "    }\n" +
            "}",
            15, LabTheme.InkMid).At(28, LabUI.CardTop, 700, 340);

        // Live read of this machine
        var live = LabUI.Round(card, "L", LabTheme.Surface2, LabUI.CardRadius).At(760, LabUI.CardTop, 480, 200);
        LabUI.Box(live.transform, "acc", LabTheme.Blue).At(0, 0, 480, 3);
        LabUI.Label(live.transform, "k", "THIS MACHINE, RIGHT NOW", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, 432, 18);

        var sa = Screen.safeArea;
        bool inset = sa.x > 0.5f || sa.y > 0.5f ||
                     sa.width < Screen.width - 0.5f || sa.height < Screen.height - 0.5f;

        LabUI.Label(live.transform, "v",
            "Screen  " + Screen.width + " x " + Screen.height + "\n" +
            "safeArea  x " + sa.x.ToString("0") + "  y " + sa.y.ToString("0") +
            "  w " + sa.width.ToString("0") + "  h " + sa.height.ToString("0"),
            20, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 48, 432, 70);

        LabUI.Label(live.transform, "n",
            inset ? "There is an inset here - something is being avoided."
                  : "No inset on this display, so safeArea is the full screen. On a notched phone it will not be, " +
                    "and the script above is what keeps a pause button out from behind the camera housing.",
            LabTheme.Small, LabTheme.InkMid).At(24, 124, 432, 64);

        LabUI.Label(card, "b",
            "<b>Why it goes on one parent rather than on each element</b>\n\n" +
            "Put a single full-screen RectTransform under the canvas, attach this to it, and parent the whole UI to " +
            "it. Every anchor inside then resolves against the safe rectangle instead of the raw screen, and nothing " +
            "else has to know the notch exists.\n\n" +
            "It also has to run again after a rotation, which is why Update watches for the value changing rather " +
            "than reading it once in Awake.",
            LabTheme.Body, LabTheme.InkMid).At(1272, LabUI.CardTop, W - 1328, 300);
    }

    void BuildMistakes()
    {
        var card = LabUI.Card(Root, "M", "And the two habits behind most of the rest", 0, 452, W, 328);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 200);
        LabUI.Box(a.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "1.  Anchoring everything to the centre", 21, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(a.transform, "b",
            "Every element anchored at 0.5, 0.5 and then pushed into place with anchoredPosition.\n\n" +
            "It looks exactly right at the resolution you designed at, because that is the resolution the offsets " +
            "were measured in. On anything narrower the offsets are unchanged and the screen edge has moved, so the " +
            "furthest elements walk straight off it.\n\n" +
            "The first tab shows this happening: the red box at +400 leaves the phone entirely.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 132);

        var b = LabUI.Round(card, "B", LabTheme.Amber.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 200);
        LabUI.Box(b.transform, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "2.  Testing only on Free Aspect", 21, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(b.transform, "b",
            "The Game view defaults to whatever shape the window happens to be, which is never a device.\n\n" +
            "Add three entries to the aspect dropdown and check all three before calling any UI finished:\n\n" +
            "<b>16:9</b> - the old standard, and most tablets in landscape\n" +
            "<b>20:9</b> - a modern phone, and the one that breaks things\n" +
            "<b>4:3</b> - an iPad, which is the other extreme",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 132);

        LabUI.Label(card, "f",
            "Both of these are habits rather than knowledge gaps, which is why they survive so long: the person who " +
            "wrote the UI genuinely cannot see the problem on their own machine.",
            LabTheme.Body, LabTheme.InkMid).At(28, 278, W - 56, 44);
    }
}
