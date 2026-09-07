using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - six objects, and what changing their materials does to the counters.
/// The draw call and SetPass numbers follow the same rules Unity does.
/// </summary>
public class Q20BatchPanel : LabPanel
{
    public override string TabName { get { return "Draw and SetPass"; } }

    const int N = 6;
    static readonly Color[] Palette =
    {
        LabTheme.Blue, LabTheme.Amber, LabTheme.Green, LabTheme.Violet, LabTheme.Red, LabTheme.Cyan
    };

    // which material each object uses. 0 means "the shared one".
    readonly int[] _mat = new int[N];
    readonly Image[] _obj = new Image[N];
    readonly Text[] _objLabel = new Text[N];

    Text _setPass, _drawCalls, _story;
    Image _spBox, _dcBox;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "B", "Six objects. Click one to give it its own material.", 0, 0, W, 470);
        LabUI.CardNote(card, "the counters follow the same rule Unity does");

        for (int i = 0; i < N; i++)
        {
            int idx = i;
            float x = 28 + (i % 3) * 300;
            float y = LabUI.CardTop + (i / 3) * 170;

            var chip = LabUI.Chip(card, "", x, y, 280, 150, LabTheme.Blue, () => Toggle(idx));
            chip.Label.gameObject.SetActive(false);
            _obj[i] = chip.Bg;
            _objLabel[i] = LabUI.Label(chip.Root, "l", "", 15, LabTheme.Ink,
                                       TextAnchor.LowerCenter, FontStyle.Bold).At(10, 100, 260, 40);
        }

        _spBox = LabUI.Round(card, "sp", LabTheme.Surface2, 12).At(960, LabUI.CardTop, 400, 150);
        LabUI.Label(_spBox.transform, "k", "SETPASS CALLS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, 350, 20);
        _setPass = LabUI.Label(_spBox.transform, "v", "", 56, LabTheme.Ink,
                               TextAnchor.UpperLeft, FontStyle.Bold).At(24, 44, 350, 64);
        LabUI.Label(_spBox.transform, "s", "the expensive one - the GPU changes state",
                    LabTheme.Caption, LabTheme.InkDim).At(24, 112, 350, 20);

        _dcBox = LabUI.Round(card, "dc", LabTheme.Surface2, 12).At(1384, LabUI.CardTop, 380, 150);
        LabUI.Label(_dcBox.transform, "k", "DRAW CALLS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, 330, 20);
        _drawCalls = LabUI.Label(_dcBox.transform, "v", "", 56, LabTheme.Ink,
                                 TextAnchor.UpperLeft, FontStyle.Bold).At(24, 44, 330, 64);
        LabUI.Label(_dcBox.transform, "s", "\"draw this mesh, here\"",
                    LabTheme.Caption, LabTheme.InkDim).At(24, 112, 330, 20);

        _story = LabUI.Label(card, "st", "", LabTheme.Body, LabTheme.InkMid).At(960, 244, 804, 130);

        LabUI.Chip(card, "All on one material", 960, 388, 380, 46, LabTheme.Green, AllShared, 16).AsAction();
        LabUI.Chip(card, "Give each its own", 1360, 388, 380, 46, LabTheme.Red, AllUnique, 16).AsAction();

        BuildExplain();
        AllShared();
    }

    void BuildExplain()
    {
        var card = LabUI.Card(Root, "E", "What each number actually is", 0, 494, W, 286);

        LabUI.Label(card, "b",
            "A <b>draw call</b> is the CPU saying one sentence to the GPU: draw this mesh, with this material, " +
            "here. One or two of those is nothing. A thousand of them and the CPU is the bottleneck.\n\n" +
            "But the more expensive part is the <b>SetPass call</b> - telling the GPU to change material. That is a " +
            "state change, and the GPU has to stop, load new shader parameters and textures, and start again.\n\n" +
            "So the entire game of batching comes down to one instruction: <b>keep the material the same.</b> " +
            "Every technique on the next tab is a different way of arranging that.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 200);

        LabUI.Label(card, "a",
            "<b>The shopping analogy</b>\n\n" +
            "Six items from six different counters means queueing six times and being served six times. Six items " +
            "from one counter is one queue.\n\n" +
            "The number of items has not changed at all. What costs the time is <b>changing counter</b> - and that " +
            "is a SetPass call.",
            LabTheme.Small, LabTheme.InkMid).At(960, LabUI.CardTop, 804, 200);
    }

    // =========================================================================
    void Toggle(int i) { _mat[i] = _mat[i] == 0 ? i + 1 : 0; Refresh(); }
    void AllShared()   { for (int i = 0; i < N; i++) _mat[i] = 0;     Refresh(); }
    void AllUnique()   { for (int i = 0; i < N; i++) _mat[i] = i + 1; Refresh(); }

    public override void OnShow() { AllShared(); }

    void Refresh()
    {
        // count how many distinct materials are in play
        bool sharedUsed = false;
        int unique = 0;
        for (int i = 0; i < N; i++)
        {
            if (_mat[i] == 0) sharedUsed = true;
            else unique++;

            Color c = _mat[i] == 0 ? LabTheme.Blue : Palette[i];
            _obj[i].color = c.A(0.22f);
            _objLabel[i].text = _mat[i] == 0
                ? LabTheme.Tag(LabTheme.Green) + "Shared.mat</color>"
                : LabTheme.Tag(Palette[i]) + "Copy_" + (i + 1) + ".mat</color>";
        }

        int materials = unique + (sharedUsed ? 1 : 0);
        int setPass = materials;
        // objects sharing a material batch into one draw call
        int draws = unique + (sharedUsed ? 1 : 0);

        _setPass.text = setPass.ToString();
        _drawCalls.text = draws.ToString();

        Color tone = setPass <= 2 ? LabTheme.Green : setPass <= 4 ? LabTheme.Amber : LabTheme.Red;
        _setPass.color = tone;
        _drawCalls.color = tone;
        _spBox.color = tone.A(0.12f);
        _dcBox.color = tone.A(0.12f);

        _story.text = setPass == 1
            ? LabTheme.Tag(LabTheme.Green) + "One material, one state change, one draw.</color>  Six objects on " +
              "screen and the GPU never had to stop. This is what a texture atlas buys you."
            : setPass >= N
                ? LabTheme.Tag(LabTheme.Red) + "Six materials, six state changes.</color>  Exactly the same six " +
                  "objects, exactly the same pixels, and the CPU is now doing six times the talking."
                : "Now at " + setPass + " materials. Every object you hand its own material to adds a state change " +
                  "the GPU has to stop for - even if the only difference is the colour.";
    }
}
