using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - a ScriptableObject can hold behaviour, not only numbers.
///
/// Swap which asset is in the slot and the enemy attacks completely differently.
/// No script is edited, nothing recompiles.
/// </summary>
public class Q9BehaviourPanel : LabPanel
{
    public override string TabName { get { return "Data, and behaviour"; } }

    static readonly string[] Assets = { "MeleeSwing.asset", "FireBall.asset", "Charge.asset" };
    static readonly string[] Notes  = { "steps in, swings, steps back",
                                        "stands still, throws a projectile",
                                        "dashes the whole way across" };

    int _pick;
    readonly LabChip[] _chips = new LabChip[3];

    RectTransform _enemy, _ball;
    Image _enemyImg, _ballImg, _dummy;
    Text _slot, _swaps;
    float _t;
    int _swapCount;

    protected override void Build()
    {
        BuildDemo();
        BuildTable();
        Pick(0);
    }

    void BuildDemo()
    {
        var card = LabUI.Card(Root, "Demo", "Swap the asset, change the behaviour", 0, 0, W, 430);
        LabUI.CardNote(card, "the Enemy script never changes");

        LabUI.Label(card, "sl", "Enemy.prefab   ->   Attack Behaviour slot", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 380, 20);

        for (int i = 0; i < 3; i++)
        {
            int idx = i;
            var chip = LabUI.Chip(card, "", 28, 100 + i * 70, 380, 58, LabTheme.Violet, () => Pick(idx));
            chip.Label.gameObject.SetActive(false);
            LabUI.Label(chip.Root, "n", Assets[i], 17, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
                .At(16, 8, 348, 22);
            LabUI.Label(chip.Root, "d", Notes[i], LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft)
                .At(16, 30, 348, 20);
            _chips[i] = chip;
        }

        _slot  = LabUI.Label(card, "s", "", LabTheme.Small, LabTheme.InkMid).At(28, 318, 380, 50);
        _swaps = LabUI.Label(card, "sw", "", LabTheme.Small, LabTheme.Green).At(28, 372, 380, 40);

        var arena = LabUI.Box(card, "Arena", LabTheme.Bg).At(440, LabUI.CardTop, W - 468, 300);
        arena.gameObject.AddComponent<RectMask2D>();
        var at = arena.transform;

        LabUI.Box(at, "ground", LabTheme.Line).At(0, 240, W - 468, 2);

        _dummy = LabUI.Centered(at, "Dummy", LabTheme.InkDim, 10, 380, -30, 70, 110);
        LabUI.Label(_dummy.transform, "dl", "target", 13, LabTheme.Bg, TextAnchor.MiddleCenter, FontStyle.Bold).Fill();

        _ballImg = LabUI.Centered(at, "Ball", LabTheme.Amber, 10, 0, 0, 26, 26);
        _ball = (RectTransform)_ballImg.transform;
        _ballImg.gameObject.SetActive(false);

        _enemyImg = LabUI.Centered(at, "Enemy", LabTheme.Violet, 10, -380, -30, 80, 110);
        _enemy = (RectTransform)_enemyImg.transform;
        LabUI.Label(_enemy, "el", "enemy", 13, LabTheme.Bg, TextAnchor.MiddleCenter, FontStyle.Bold).Fill();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "Table", "MonoBehaviour or ScriptableObject", 0, 454, W, 326);

        LabUI.Label(card, "h1", "",                 LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 420, 20);
        LabUI.Label(card, "h2", "MONOBEHAVIOUR",    LabTheme.Caption, LabTheme.Blue,   TextAnchor.UpperLeft, FontStyle.Bold).At(480, LabUI.CardTop, 620, 20);
        LabUI.Label(card, "h3", "SCRIPTABLEOBJECT", LabTheme.Caption, LabTheme.Green,  TextAnchor.UpperLeft, FontStyle.Bold).At(1140, LabUI.CardTop, 624, 20);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 104, "Lives where",           "on a GameObject, in a scene",  "in the project, as an asset");
        Row(card, 148, "Update and Transform",  "both",                        "neither");
        Row(card, 192, "When the scene changes","destroyed with it",           "still there");
        Row(card, 236, "Memory",                "one copy per instance",       "one copy, shared by everybody");

        LabUI.Label(card, "code",
            "[CreateAssetMenu(menuName = \"Game/Enemy Stats\")]\n" +
            "public class EnemyStats : ScriptableObject { public int maxHealth = 100; }\n\n" +
            "public class Enemy : MonoBehaviour {\n" +
            "    [SerializeField] private EnemyStats stats;   <color=#97A6BE>// drag the asset in</color>\n" +
            "    void Awake() => health = stats.maxHealth;\n}",
            LabTheme.Small, LabTheme.Ink).At(28, 190, 420, 120);
    }

    void Row(Transform card, float y, string label, string mono, string so)
    {
        LabUI.Label(card, "l", label, 17, LabTheme.Ink,    TextAnchor.UpperLeft, FontStyle.Bold).At(28,   y, 430, 26);
        LabUI.Label(card, "a", mono,  16, LabTheme.InkMid, TextAnchor.UpperLeft).At(480,  y, 640, 26);
        LabUI.Label(card, "b", so,    16, LabTheme.InkMid, TextAnchor.UpperLeft).At(1140, y, 624, 26);
    }

    // =========================================================================
    void Pick(int i)
    {
        if (_pick != i) _swapCount++;
        _pick = i;
        _t = 0f;
        for (int k = 0; k < 3; k++) _chips[k].SetSelected(k == i);

        _slot.text = "Attack Behaviour  =  " + LabTheme.Tag(LabTheme.Violet) + "<b>" + Assets[i] + "</b></color>";
        _swaps.text = _swapCount == 0
            ? "<color=#97A6BE>Try the other two.</color>"
            : "Behaviours swapped: <b>" + _swapCount + "</b>          Lines of code changed: <b>0</b>";
    }

    public override void OnShow() { _t = 0f; _swapCount = 0; Pick(0); }

    public override void Tick()
    {
        _t += Time.deltaTime;
        float loop = 1.8f;
        float p = Mathf.Repeat(_t, loop) / loop;

        float home = -380f, target = 300f;
        _ballImg.gameObject.SetActive(false);
        _enemy.sizeDelta = new Vector2(80f, 110f);

        switch (_pick)
        {
            case 0:  // melee - step in, swing, step back
            {
                float k = p < 0.5f ? Mathf.SmoothStep(0f, 1f, p / 0.5f)
                                   : Mathf.SmoothStep(1f, 0f, (p - 0.5f) / 0.5f);
                _enemy.anchoredPosition = new Vector2(Mathf.Lerp(home, target - 100f, k), -30f);
                break;
            }
            case 1:  // fireball - stay put, throw
            {
                _enemy.anchoredPosition = new Vector2(home, -30f);
                if (p > 0.15f)
                {
                    _ballImg.gameObject.SetActive(true);
                    float k = Mathf.Clamp01((p - 0.15f) / 0.7f);
                    _ball.anchoredPosition = new Vector2(Mathf.Lerp(home + 60f, target, k),
                                                         -30f + Mathf.Sin(k * Mathf.PI) * 60f);
                }
                break;
            }
            default: // charge - dash all the way and back, bigger
            {
                float k = p < 0.35f ? Mathf.SmoothStep(0f, 1f, p / 0.35f)
                        : p < 0.55f ? 1f
                                    : Mathf.SmoothStep(1f, 0f, (p - 0.55f) / 0.45f);
                _enemy.anchoredPosition = new Vector2(Mathf.Lerp(home, target - 90f, k), -30f);
                _enemy.sizeDelta = new Vector2(80f + 26f * k, 110f - 14f * k);
                break;
            }
        }

        _dummy.color = Hit(p) ? LabTheme.Red : LabTheme.InkDim;
    }

    bool Hit(float p)
    {
        switch (_pick)
        {
            case 0:  return p > 0.44f && p < 0.58f;
            case 1:  return p > 0.80f && p < 0.92f;
            default: return p > 0.33f && p < 0.56f;
        }
    }
}
