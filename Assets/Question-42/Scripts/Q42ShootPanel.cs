using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - one bullet, four completely unrelated things, and a real
/// TryGetComponent on each. The bullet never learns what it hit.
/// </summary>
public class Q42ShootPanel : LabPanel
{
    public override string TabName { get { return "One bullet, four targets"; } }

    GameObject _host;
    readonly GameObject[] _targets = new GameObject[4];
    readonly Text[] _label = new Text[4];
    readonly Text[] _state = new Text[4];
    readonly Image[] _card = new Image[4];

    int _damage = 25;
    Text _damageLabel, _verdict;

    protected override void Build()
    {
        BuildTargets();
        BuildCode();
    }

    void BuildTargets()
    {
        var card = LabUI.Card(Root, "T", "Four objects with nothing in common, hit by the same line of code", 0, 0, W, 452);

        _damageLabel = LabUI.Label(card, "dk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 460, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, 460, 22, 1f, 60f, _damage, LabTheme.Amber,
                     v => { _damage = Mathf.RoundToInt(v); Refresh(); });

        LabUI.Chip(card, "Shoot all four", 520, LabUI.CardTop + 6f, 220, 46, LabTheme.Red, ShootAll).AsAction();
        LabUI.Chip(card, "Reset",          756, LabUI.CardTop + 6f, 140, 46, LabTheme.InkDim, ResetAll).AsAction();

        Color[] cols = { LabTheme.Red, LabTheme.Amber, LabTheme.Cyan, LabTheme.InkDim };
        float cw = (W - 56f - 36f) / 4f;
        for (int i = 0; i < 4; i++)
        {
            var box = LabUI.Round(card, "T" + i, LabTheme.Surface2, LabUI.CardRadius)
                .At(28 + i * (cw + 12f), LabUI.CardTop + 76f, cw, 260);
            _card[i] = box;
            LabUI.Box(box.transform, "acc", cols[i]).At(0, 0, cw, 3);
            _label[i] = LabUI.Label(box.transform, "n", "-", 21, cols[i],
                                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 30);
            _state[i] = LabUI.Label(box.transform, "s", "", LabTheme.Body, LabTheme.InkMid).At(24, 62, cw - 48, 180);
        }

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(28, 384, W - 56, 56);
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "And the line that does it", 0, 476, W, 304);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "public interface IDamageable { void TakeDamage(int amount); }\n" +
            "\n" +
            "<color=#4ADE80>// the bullet does not need to know what it hit</color>\n" +
            "if (hit.collider.TryGetComponent(out IDamageable target))\n" +
            "    target.TakeDamage(damage);",
            18, LabTheme.InkMid).At(28, LabUI.CardTop, 820, 130);

        LabUI.Label(card, "b",
            "An enemy, a barrel and a window have nothing in common. They are not the same kind of thing, they share " +
            "no code, and no sensible base class could hold all three - a window is not a subtype of anything a " +
            "barrel is.\n\n" +
            "But all three <b>can be damaged</b>, and that is what an interface is for. The bullet asks a question " +
            "about capability rather than about identity, and every one of them can answer it in its own way.\n\n" +
            "The rock cannot, and TryGetComponent simply returns false - which is the correct behaviour, not a " +
            "special case to write.",
            LabTheme.Body, LabTheme.InkMid).At(900, LabUI.CardTop, W - 956, 200);
    }

    public override void OnShow()
    {
        if (_host != null) { Refresh(); return; }

        _host = new GameObject("Q42 Targets");
        _host.transform.position = new Vector3(0f, 0f, 400f);

        _targets[0] = Make<Q42Enemy>("Enemy");
        _targets[1] = Make<Q42Barrel>("Barrel");
        _targets[2] = Make<Q42Glass>("Window");
        _targets[3] = Make<Q42Rock>("Rock");

        Refresh();
    }

    GameObject Make<T>(string name) where T : Component
    {
        var go = new GameObject(name);
        go.transform.SetParent(_host.transform, false);
        go.AddComponent<T>();
        return go;
    }

    void ShootAll()
    {
        for (int i = 0; i < _targets.Length; i++)
        {
            if (_targets[i] == null) continue;
            // The real thing: ask whether it can be damaged, and do not care what it is.
            IQ42Damageable d;
            if (_targets[i].TryGetComponent(out d)) d.TakeDamage(_damage);
        }
        Refresh();
    }

    void ResetAll()
    {
        for (int i = 0; i < _targets.Length; i++)
        {
            if (_targets[i] == null) continue;
            IQ42Damageable d;
            if (_targets[i].TryGetComponent(out d)) d.ResetIt();
        }
        Refresh();
    }

    void Refresh()
    {
        if (_host == null || _label[0] == null) return;
        _damageLabel.text = "BULLET DAMAGE   " + _damage;

        int reached = 0;
        for (int i = 0; i < 4; i++)
        {
            IQ42Damageable d;
            bool can = _targets[i] != null && _targets[i].TryGetComponent(out d);
            d = null;
            if (can) _targets[i].TryGetComponent(out d);

            if (d != null)
            {
                reached++;
                _label[i].text = d.Label;
                _state[i].text =
                    "implements IDamageable\n\n" +
                    "health   " + d.Health + "\n\n" +
                    "last hit\n" + d.LastReaction;
                _state[i].color = LabTheme.InkMid;
            }
            else
            {
                _label[i].text = _targets[i] != null ? _targets[i].name : "-";
                _state[i].text = "does not implement it\n\nTryGetComponent returns false, so the bullet does nothing " +
                                 "and no special case had to be written for it.";
                _state[i].color = LabTheme.InkDim;
            }
        }

        _verdict.text =
            "One line reached <b>" + reached + " of 4</b> - and it did not ask a single question about what any of " +
            "them was. The enemy flinched, the barrel dented then exploded, the window shattered regardless of the " +
            "number, and the rock was silently not a target. Every one of those reactions lives inside the object " +
            "that owns it.";
    }
}
