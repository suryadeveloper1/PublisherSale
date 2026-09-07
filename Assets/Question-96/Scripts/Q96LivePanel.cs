using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Section 1 - the design, running: two containers, one event, and a return value.</summary>
public class Q96LivePanel : LabPanel
{
    public override string TabName { get { return "The design, running"; } }

    static readonly Q96ItemDefinition Potion = new Q96ItemDefinition
    {
        Id = "potion_health", Name = "Health Potion", MaxStack = 10, Tint = new Color(0.98f, 0.44f, 0.52f),
    };
    static readonly Q96ItemDefinition Sword = new Q96ItemDefinition
    {
        Id = "sword_iron", Name = "Iron Sword", MaxStack = 1, Equippable = true, Slot = "weapon",
        Tint = new Color(0.35f, 0.72f, 1f),
    };
    static readonly Q96ItemDefinition Ore = new Q96ItemDefinition
    {
        Id = "ore_copper", Name = "Copper Ore", MaxStack = 20, Tint = new Color(1f, 0.71f, 0.33f),
    };

    readonly Q96Inventory _bag = new Q96Inventory("Bag", 8);
    readonly Q96Inventory _equipped = new Q96Inventory("Equipped", 3);
    readonly List<string> _log = new List<string>();

    RectTransform _bagGrid, _equipGrid;
    Text _leftover, _used, _events, _logText, _verdict;

    protected override void Build()
    {
        _bag.OnSlotChanged += i => Log("Bag slot " + i + " changed");
        _equipped.OnSlotChanged += i => Log("Equipped slot " + i + " changed");

        BuildLive();
        BuildNotes();
        Refresh();
    }

    void Log(string s)
    {
        _log.Add(s);
        while (_log.Count > 12) _log.RemoveAt(0);
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "Two containers, one event, and an Add that returns what did not fit",
                              0, 0, W, 540);
        LabUI.CardNote(card, "a real inventory, no MonoBehaviour anywhere");

        LabUI.Chip(card, "Add 7 potions", 28, 76, 240, 46, LabTheme.Red,
                   () => Add(Potion, 7), 16).AsAction();
        LabUI.Chip(card, "Add 30 ore", 28, 132, 240, 46, LabTheme.Amber,
                   () => Add(Ore, 30), 16).AsAction();
        LabUI.Chip(card, "Add a sword", 28, 188, 240, 46, LabTheme.Blue,
                   () => Add(Sword, 1), 16).AsAction();
        LabUI.Chip(card, "Equip the first item", 28, 244, 240, 46, LabTheme.Green,
                   Equip, 16).AsAction();
        LabUI.Chip(card, "Split the first stack", 28, 300, 240, 46, LabTheme.Violet,
                   Split, 16).AsAction();
        LabUI.Chip(card, "Clear", 28, 356, 240, 46, LabTheme.InkDim,
                   () => { _bag.Clear(); _equipped.Clear(); _log.Clear(); Refresh(); }, 16).AsAction();

        // ---- the grids ----
        LabUI.Label(card, "bk", "BAG  -  8 SLOTS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(308, 76, 400, 18);
        _bagGrid = LabUI.NewRect(card, "BG").At(308, 100, 560, 300);

        LabUI.Label(card, "ek", "EQUIPPED  -  3 FIXED SLOTS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(308, 322, 400, 18);
        _equipGrid = LabUI.NewRect(card, "EG").At(308, 346, 560, 140);

        // ---- readouts ----
        float bw = 240f;
        _leftover = Stat(card, 908 + (bw + 12f) * 0f, 76, bw, "LAST ADD RETURNED", LabTheme.Red);
        _used     = Stat(card, 908 + (bw + 12f) * 1f, 76, bw, "SLOTS USED",        LabTheme.Green);
        _events   = Stat(card, 908 + (bw + 12f) * 2f, 76, bw, "SLOT EVENTS RAISED", LabTheme.Cyan);

        LabUI.Label(card, "lk", "THE EVENT LOG  -  SLOT INDICES, NEVER THE WHOLE LIST", LabTheme.Caption,
                    LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(908, 200, 620, 18);
        _logText = LabUI.Label(card, "lg", "", 15, LabTheme.InkMid, TextAnchor.UpperLeft)
            .At(908, 224, 620, 220);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(908, 452, W - 964, 76);
    }

    Text Stat(Transform card, float x, float y, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 106);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(18, 18, w - 36, 18);
        return LabUI.Label(box.transform, "v", "-", 28, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(18, 44, w - 36, 46);
    }

    int _lastLeftover;

    void Add(Q96ItemDefinition def, int count)
    {
        _lastLeftover = _bag.Add(def, count);
        if (_lastLeftover > 0) Log("Add returned " + _lastLeftover + " - the bag is full");
        Refresh();
    }

    void Equip()
    {
        int from = _bag.FirstFilled();
        if (from < 0) { Log("Nothing in the bag to equip"); Refresh(); return; }

        for (int to = 0; to < _equipped.Slots.Length; to++)
            if (_bag.MoveTo(from, _equipped, to)) { Refresh(); return; }

        Log("No free equipment slot");
        Refresh();
    }

    void Split()
    {
        int at = _bag.FirstFilled();
        int made = at < 0 ? -1 : _bag.Split(at);
        if (made < 0) Log("Nothing to split, or nowhere to put the half");
        Refresh();
    }

    void Refresh()
    {
        _leftover.text = _lastLeftover.ToString();
        _leftover.color = _lastLeftover > 0 ? LabTheme.Red : LabTheme.Green;
        _used.text = _bag.Used + " / " + _bag.Slots.Length;
        _events.text = (_bag.ChangeEvents + _equipped.ChangeEvents).ToString();

        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < _log.Count; i++) sb.Append(_log[i]).Append('\n');
        _logText.text = sb.ToString();

        _verdict.text = _lastLeftover > 0
            ? LabTheme.Tag(LabTheme.Red) + "<b>Add returned " + _lastLeftover + ".</b></color>  It did not throw " +
              "and it did not silently drop them - the caller now decides whether to drop them on the ground or " +
              "show \"inventory full\". Writing Add as void is the most common mistake in an inventory system."
            : LabTheme.Tag(LabTheme.Green) + "<b>Everything fitted.</b></color>  Note that equipping moved the item " +
              "from one container to the other rather than setting a flag - which is why \"two swords equipped\" " +
              "cannot happen here, and why unequip and swap need no extra code.";

        Draw();
    }

    void Draw()
    {
        BeginPool();
        DrawGrid(_bagGrid, _bag, 4);
        DrawGrid(_equipGrid, _equipped, 4);
        EndPool();
    }

    void DrawGrid(RectTransform host, Q96Inventory inv, int cols)
    {
        const float cell = 128f, pad = 8f;

        for (int i = 0; i < inv.Slots.Length; i++)
        {
            float x = (i % cols) * (cell + pad);
            float y = (i / cols) * (cell + pad);
            var s = inv.Slots[i];

            var box = PoolBox(host);
            box.color = s == null ? LabTheme.Surface2 : s.Definition.Tint.A(0.22f);
            box.raycastTarget = false;
            Place(box.rectTransform, x, y, cell, cell);

            var idx = PoolText(host);
            idx.text = i.ToString();
            idx.color = LabTheme.InkDim;
            idx.fontSize = LabTheme.Caption;
            idx.fontStyle = FontStyle.Normal;
            idx.alignment = TextAnchor.UpperLeft;
            Place(idx.rectTransform, x + 8f, y + 6f, 40f, 16f);

            if (s == null) continue;

            var name = PoolText(host);
            name.text = s.Definition.Name;
            name.color = s.Definition.Tint;
            name.fontSize = LabTheme.Small;
            name.fontStyle = FontStyle.Bold;
            name.alignment = TextAnchor.UpperLeft;
            Place(name.rectTransform, x + 8f, y + 30f, cell - 16f, 44f);

            var count = PoolText(host);
            count.text = "x" + s.Count;
            count.color = LabTheme.Ink;
            count.fontSize = 22;
            count.fontStyle = FontStyle.Bold;
            count.alignment = TextAnchor.LowerRight;
            Place(count.rectTransform, x + 8f, y + cell - 42f, cell - 16f, 32f);
        }
    }

    static void Place(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.localRotation = Quaternion.identity;
    }

    void BuildNotes()
    {
        var card = LabUI.Card(Root, "N", "Three things this demonstrates that a description cannot", 0, 564, W, 216);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 3f;

        Note(card, 28, cw, LabTheme.Red, "Add returns the leftover",
             "Press \"Add 30 ore\" twice. The second one comes back with a number, and nothing was silently lost - which is what void Add would have done.");
        Note(card, 28 + cw + 12f, cw, LabTheme.Green, "Equip is a move",
             "The item leaves the bag and appears in the other container. No isEquipped flag exists, so it cannot be in two places or equipped twice.");
        Note(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Cyan, "The event carries an index",
             "Each entry in the log is one slot. The UI redraws that slot alone - not the grid, which at 200 slots would be a Canvas rebuild every pickup.");
    }

    void Note(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "N", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 118);
        LabUI.Label(box.transform, "n", name, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 14, cw - 44, 26);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 46, cw - 44, 62);
    }
}
