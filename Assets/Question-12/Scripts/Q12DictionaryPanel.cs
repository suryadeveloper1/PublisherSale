using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - why a Dictionary never appears, and the standard way round it.
///
/// The dictionary here is a real Dictionary and the two lists are real Lists.
/// The buttons run the same two callbacks Unity would run for you.
/// </summary>
public class Q12DictionaryPanel : LabPanel
{
    public override string TabName { get { return "The Dictionary"; } }

    readonly Dictionary<string, int> _dict = new Dictionary<string, int>();
    readonly List<string> _keys = new List<string>();
    readonly List<int>    _values = new List<int>();

    static readonly string[] Loot = { "gold", "potion", "dagger", "rope", "gem" };
    int _next;

    Text _dictText, _listText, _story;
    Image _dictBox, _listBox;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Dict", "A Dictionary, and the two Lists that stand in for it", 0, 0, W, 430);
        LabUI.CardNote(card, "these are a real Dictionary and two real Lists");

        float cw = (W - 56f - 120f) / 2f;

        _dictBox = LabUI.Round(card, "d", LabTheme.Surface2, 12).At(28, LabUI.CardTop, cw, 200);
        LabUI.Label(_dictBox.transform, "k", "AT RUNTIME  -  never serialized", LabTheme.Caption, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 18, cw - 48, 20);
        LabUI.Label(_dictBox.transform, "t", "Dictionary<string, int> loot", 17, LabTheme.Ink,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 42, cw - 48, 24);
        _dictText = LabUI.Label(_dictBox.transform, "v", "", LabTheme.Small, LabTheme.InkMid)
            .At(24, 74, cw - 48, 116);

        LabUI.Label(card, "a1", "OnBeforeSerialize", LabTheme.Caption, LabTheme.Green,
                    TextAnchor.UpperCenter, FontStyle.Bold).At(28 + cw, 122, 120, 20);
        LabUI.Box(card, "ar", LabTheme.Line).At(28 + cw + 14, 146, 92, 2);
        LabUI.Label(card, "a2", "OnAfterDeserialize", LabTheme.Caption, LabTheme.Blue,
                    TextAnchor.UpperCenter, FontStyle.Bold).At(28 + cw, 158, 120, 20);

        _listBox = LabUI.Round(card, "l", LabTheme.Surface2, 12).At(28 + cw + 120, LabUI.CardTop, cw, 200);
        LabUI.Label(_listBox.transform, "k", "IN THE ASSET FILE  -  this part survives", LabTheme.Caption, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 18, cw - 48, 20);
        LabUI.Label(_listBox.transform, "t", "[SerializeField] List<string> keys,  List<int> values", 17, LabTheme.Ink,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 42, cw - 48, 24);
        _listText = LabUI.Label(_listBox.transform, "v", "", LabTheme.Small, LabTheme.InkMid)
            .At(24, 74, cw - 48, 116);

        LabUI.Chip(card, "Add an entry at runtime", 28,  296, 300, 46, LabTheme.Amber, AddEntry, 16).AsAction();
        LabUI.Chip(card, "Save  (OnBeforeSerialize)", 344, 296, 300, 46, LabTheme.Green, Save, 16).AsAction();
        LabUI.Chip(card, "Reload  (OnAfterDeserialize)", 660, 296, 320, 46, LabTheme.Blue, Reload, 16).AsAction();
        LabUI.Chip(card, "Start over", 996, 296, 180, 46, LabTheme.Ink, Clear, 16).AsAction();

        _story = LabUI.Label(card, "s", "", LabTheme.Body, LabTheme.InkMid).At(28, 356, W - 56, 60);

        BuildCode();
        Clear();
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "Code", "Why not, and what to do instead", 0, 454, W, 326);

        LabUI.Label(card, "b",
            "Unity's serializer writes things it can lay out flat in a file. A Dictionary is a hash table - buckets, " +
            "hash codes, an order that depends on how it was built. None of that survives being written to text and " +
            "read back, so Unity does not try.\n\n" +
            "The standard answer is to keep two parallel Lists, which serialize perfectly well, and rebuild the " +
            "Dictionary at load time. <b>ISerializationCallbackReceiver</b> gives you the two moments you need: " +
            "just before Unity saves, and just after it loads.\n\n" +
            "Note the direction of each one. Dictionary to Lists on the way out, Lists to Dictionary on the way in.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 200);

        LabUI.Label(card, "c",
            "public class LootTable : MonoBehaviour, ISerializationCallbackReceiver\n" +
            "{\n" +
            "    public Dictionary<string, int> loot = new Dictionary<string, int>();\n" +
            "\n" +
            "    [SerializeField] private List<string> keys   = new List<string>();\n" +
            "    [SerializeField] private List<int>    values = new List<int>();\n" +
            "\n" +
            "    public void OnBeforeSerialize()\n" +
            "    {\n" +
            "        keys.Clear(); values.Clear();\n" +
            "        foreach (var kv in loot) { keys.Add(kv.Key); values.Add(kv.Value); }\n" +
            "    }\n" +
            "\n" +
            "    public void OnAfterDeserialize()\n" +
            "    {\n" +
            "        loot.Clear();\n" +
            "        for (int i = 0; i < keys.Count; i++) loot[keys[i]] = values[i];\n" +
            "    }\n" +
            "}",
            LabTheme.Small, LabTheme.Ink).At(960, LabUI.CardTop, 804, 220);
    }

    // =========================================================================
    void AddEntry()
    {
        string k = Loot[_next % Loot.Length] + (_next >= Loot.Length ? "_" + (_next / Loot.Length + 1) : "");
        _dict[k] = 10 + _next * 5;
        _next++;
        Refresh("Added to the Dictionary. Nothing has been written to the asset yet.");
    }

    void Save()
    {
        // exactly what OnBeforeSerialize would do
        _keys.Clear();
        _values.Clear();
        foreach (var kv in _dict) { _keys.Add(kv.Key); _values.Add(kv.Value); }
        Refresh(LabTheme.Tag(LabTheme.Green) + "Copied into the two Lists.</color>  Those are what actually get written to the file.");
    }

    void Reload()
    {
        // what happens on load: the Dictionary starts empty and is rebuilt from
        // whatever the Lists contain - which is only what was there at save time
        int had = _dict.Count;
        _dict.Clear();
        for (int i = 0; i < _keys.Count; i++) _dict[_keys[i]] = _values[i];

        string msg = _dict.Count == had && had > 0
            ? LabTheme.Tag(LabTheme.Green) + "All " + had + " entries came back.</color>  The Lists had them, so the Dictionary could be rebuilt."
            : had == 0
                ? "<color=#97A6BE>Nothing to lose yet. Add a few entries first.</color>"
                : LabTheme.Tag(LabTheme.Red) + "Had " + had + ", got " + _dict.Count + " back.</color>  " +
                  "Whatever was not copied into the Lists before saving is simply gone. This is what happens to a " +
                  "plain Dictionary field, every single time.";
        Refresh(msg);
    }

    void Clear()
    {
        _dict.Clear();
        _keys.Clear();
        _values.Clear();
        _next = 0;
        Refresh("<color=#97A6BE>Add a few entries, then reload WITHOUT saving. Then try it again with a save in between.</color>");
    }

    public override void OnShow() { Clear(); }

    void Refresh(string story)
    {
        if (_dict.Count == 0)
        {
            _dictText.text = "<color=#97A6BE>(empty)</color>";
        }
        else
        {
            string s = "";
            foreach (var kv in _dict) s += kv.Key + "   ->   " + kv.Value + "\n";
            _dictText.text = s;
        }

        if (_keys.Count == 0)
        {
            _listText.text = "<color=#97A6BE>(both lists empty)</color>";
        }
        else
        {
            string s = "";
            for (int i = 0; i < _keys.Count; i++) s += _keys[i] + "   ->   " + _values[i] + "\n";
            _listText.text = s;
        }

        _dictBox.color = _dict.Count > 0 ? LabTheme.Red.A(0.10f)   : LabTheme.Surface2;
        _listBox.color = _keys.Count > 0 ? LabTheme.Green.A(0.10f) : LabTheme.Surface2;
        _story.text = story;
    }
}
