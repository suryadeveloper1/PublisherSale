using UnityEngine;

/// <summary>Section 2 - the four symptoms, and the one script that fixes the notch.</summary>
public class Q85FixPanel : LabPanel
{
    public override string TabName { get { return "Four symptoms, four causes"; } }

    protected override void Build()
    {
        BuildTable();
        BuildCode();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Two different problems, and they never have the same fix", 0, 0, W, 428);

        LabUI.Label(card, "h1", "SYMPTOM", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 380, 18);
        LabUI.Label(card, "h2", "CAUSE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(428, LabUI.CardTop, 480, 18);
        LabUI.Label(card, "h3", "FIX", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(928, LabUI.CardTop, W - 984, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 112, LabTheme.Blue, "Everything tiny on a tablet",
            "The Canvas Scaler is on Constant Pixel Size, so a pixel is a pixel whatever the device.",
            "Scale With Screen Size, reference 1080 x 1920, Match 0.5.");

        Row(card, 188, LabTheme.Red, "The pause button under the cutout",
            "The UI used the whole screen, but part of the screen is physically not visible.",
            "Set a RectTransform from Screen.safeArea and put all UI inside it.");

        Row(card, 264, LabTheme.Amber, "UI stuck to the edge at 21:9",
            "Wrong anchors - everything is anchored to the centre, so nothing tracks its own edge.",
            "Anchor each element to the edge it belongs to.");

        Row(card, 340, LabTheme.Violet, "Black bars beside the camera",
            "The camera's aspect ratio was assumed fixed.",
            "Keep vertical FOV fixed and let horizontal vary, or adjust FOV per aspect.");
    }

    void Row(Transform card, float y, Color c, string symptom, string cause, string fix)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 58);
        LabUI.Label(card, "s", symptom, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 380, 58);
        LabUI.Label(card, "c", cause, 16, LabTheme.Ink,    TextAnchor.UpperLeft).At(428, y, 480, 66);
        LabUI.Label(card, "f", fix, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(928, y, W - 984, 66);
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "One script, written once, for the whole game", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "[RequireComponent(typeof(RectTransform))]\n" +
            "public class SafeAreaFitter : MonoBehaviour\n" +
            "{\n" +
            "    Rect last;\n" +
            "\n" +
            "    void Update()\n" +
            "    {\n" +
            "        if (Screen.safeArea == last) return;      <color=#4ADE80>// only changes on rotation</color>\n" +
            "        last = Screen.safeArea;\n" +
            "\n" +
            "        var rt = (RectTransform)transform;\n" +
            "        Vector2 min = last.position, max = last.position + last.size;\n" +
            "        min.x /= Screen.width;  min.y /= Screen.height;\n" +
            "        max.x /= Screen.width;  max.y /= Screen.height;\n" +
            "        rt.anchorMin = min;  rt.anchorMax = max;  <color=#FFB454>// anchors, not offsets</color>\n" +
            "    }\n" +
            "}",
            15, LabTheme.InkMid).At(28, LabUI.CardTop, 980, 250);

        LabUI.Label(card, "b",
            "<b>It sets anchors rather than offsets</b>, which is why it survives rotation, any screen size, and any " +
            "canvas scale without further thought.\n\n" +
            "<b>Put one panel under the canvas with this on it, and everything else inside that panel.</b>  Written " +
            "once, and every screen in the game is correct from then on - including screens that do not exist yet.\n\n" +
            "The early return matters more than it looks: safeArea only changes when the device rotates, so this " +
            "costs a rectangle comparison per frame and nothing else.",
            LabTheme.Body, LabTheme.InkMid).At(1040, LabUI.CardTop, W - 1096, 250);
    }
}
