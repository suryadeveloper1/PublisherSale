using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - an object is whatever you attach to it.
///
/// Click components on and off and watch the same GameObject become a walker,
/// a flyer, a turret or a boss. Nothing is subclassed. Nothing is recompiled.
/// </summary>
public class Q3BuilderPanel : LabPanel
{
    public override string TabName { get { return "Build an enemy"; } }

    // ---- The parts you can attach ------------------------------------------
    const int Count = 6;
    static readonly string[] Names = { "Health", "Walk", "Fly", "Shooter", "Shield", "Loot" };
    static readonly string[] Desc =
    {
        "has hit points, and can die",
        "moves left and right",
        "bobs up and down",
        "fires a bullet every 0.65 s",
        "halves the damage Health takes",
        "drops a coin when it dies",
    };
    static readonly Color[] Tint = new Color[Count];

    readonly bool[] _on = new bool[Count];

    // ---- Card A: the object ---------------------------------------------------
    Image[] _rowBg = new Image[Count + 1];
    Text[]  _rowName = new Text[Count + 1];
    Text[]  _rowTag = new Text[Count + 1];
    Text    _countNote;

    // ---- Card B: the palette --------------------------------------------------
    readonly Image[] _optBg = new Image[Count];
    readonly Text[]  _optName = new Text[Count];
    readonly Text[]  _optDesc = new Text[Count];

    // ---- Card C: the preview ---------------------------------------------------
    const float ArenaW = 608f, ArenaH = 300f;
    RectTransform _enemy;
    Image _enemyImg, _shield, _hpBg, _hpFill, _coin;
    Text  _summary;

    const int MaxBullets = 10;
    readonly Image[] _bullet = new Image[MaxBullets];
    readonly float[] _bx = new float[MaxBullets];
    readonly float[] _by = new float[MaxBullets];
    readonly bool[]  _bAlive = new bool[MaxBullets];

    float _t, _hp = 1f, _shootT, _deadT;
    bool  _dead;
    float _coinX, _coinY, _coinVy, _coinLife;

    protected override void Build()
    {
        Tint[0] = LabTheme.Red;
        Tint[1] = LabTheme.Blue;
        Tint[2] = LabTheme.Cyan;
        Tint[3] = LabTheme.Amber;
        Tint[4] = LabTheme.Violet;
        Tint[5] = LabTheme.Green;

        BuildObjectCard();
        BuildPaletteCard();
        BuildPreviewCard();
        BuildWhyCard();

        // Start with something on screen so the idea lands immediately.
        _on[0] = true;
        _on[1] = true;
        Refresh();
    }

    // =========================================================================
    void BuildObjectCard()
    {
        var card = LabUI.Card(Root, "Object", "The GameObject", 0, 0, 520, 470);
        _countNote = LabUI.CardNote(card, "");

        var box = LabUI.Round(card, "Box", LabTheme.Surface2, 12).At(28, LabUI.CardTop, 464, 372);

        LabUI.Label(box.transform, "N", "Enemy_04", 22, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(20, 14, 424, 28);
        LabUI.Label(box.transform, "C", "an empty box until you attach something", 12, LabTheme.InkDim)
            .At(20, 46, 424, 20);
        LabUI.Hairline(box.transform, 20, 74, 424);

        // Row 0 is Transform and can never be switched off.
        for (int i = 0; i <= Count; i++)
        {
            float y = 88 + i * 40;
            _rowBg[i]   = LabUI.Round(box.transform, "Row", LabTheme.Surface, 8).At(20, y, 424, 34);
            _rowName[i] = LabUI.Label(_rowBg[i].transform, "n", "", 16, LabTheme.Ink,
                                      TextAnchor.MiddleLeft, FontStyle.Bold).At(14, 0, 260, 34);
            _rowTag[i]  = LabUI.Label(_rowBg[i].transform, "t", "", 12, LabTheme.InkDim,
                                      TextAnchor.MiddleRight).At(150, 0, 260, 34);
        }
    }

    void BuildPaletteCard()
    {
        var card = LabUI.Card(Root, "Palette", "Components you can attach", 544, 0, 560, 470);
        LabUI.CardNote(card, "click to attach or remove");

        for (int i = 0; i < Count; i++)
        {
            int idx = i;
            float y = LabUI.CardTop + i * 62;

            var chip = LabUI.Chip(card, "", 28, y, 504, 54, Tint[i], () => Toggle(idx));
            chip.Label.gameObject.SetActive(false);   // we draw our own two-line content
            _optBg[i] = chip.Bg;

            _optName[i] = LabUI.Label(chip.Root, "n", Names[i], 17, LabTheme.Ink,
                                      TextAnchor.UpperLeft, FontStyle.Bold).At(16, 8, 400, 22);
            _optDesc[i] = LabUI.Label(chip.Root, "d", Desc[i], 13, LabTheme.InkDim,
                                      TextAnchor.UpperLeft).At(16, 30, 460, 20);
        }
    }

    void BuildPreviewCard()
    {
        var card = LabUI.Card(Root, "Preview", "What it can do now", 1128, 0, 664, 470);
        LabUI.CardNote(card, "live");

        var arena = LabUI.Box(card, "Arena", LabTheme.Bg).At(28, LabUI.CardTop, ArenaW, ArenaH);
        arena.gameObject.AddComponent<RectMask2D>();
        LabUI.Box(arena.transform, "Ground", LabTheme.Line).At(0, ArenaH - 32f, ArenaW, 2);

        // bullets first so they draw behind the enemy
        for (int i = 0; i < MaxBullets; i++)
        {
            _bullet[i] = LabUI.Centered(arena.transform, "Bullet", LabTheme.Amber, 0, 0, 0, 14, 8);
            _bullet[i].gameObject.SetActive(false);
        }

        _coin = LabUI.Centered(arena.transform, "Coin", LabTheme.Green, 6, 0, 0, 20, 20);
        _coin.gameObject.SetActive(false);

        _enemyImg = LabUI.Centered(arena.transform, "Enemy", LabTheme.Ink, 10, 0, 0, 54, 54);
        _enemy = (RectTransform)_enemyImg.transform;

        _shield = LabUI.Centered(_enemy, "Shield", LabTheme.Violet.A(0.28f), 14, 0, 0, 88, 88);
        _shield.transform.SetAsFirstSibling();

        _hpBg   = LabUI.Centered(_enemy, "HpBg", LabTheme.Surface2, 0, 0, 42, 68, 8);
        _hpFill = LabUI.Centered(_hpBg.transform, "HpFill", LabTheme.Red, 0, 0, 0, 68, 8);
        var hf = (RectTransform)_hpFill.transform;
        hf.anchorMin = new Vector2(0f, 0.5f);
        hf.anchorMax = new Vector2(0f, 0.5f);
        hf.pivot     = new Vector2(0f, 0.5f);
        hf.anchoredPosition = Vector2.zero;

        _summary = LabUI.Label(card, "Sum", "", 16, LabTheme.InkMid).At(28, 382, ArenaW, 70);
    }

    void BuildWhyCard()
    {
        var card = LabUI.Card(Root, "Why", "Why this beats one class per enemy", 0, 494, W, 286);

        LabUI.Label(card, "Body",
            "A GameObject on its own does nothing at all. Its entire identity is the list of components " +
            "sitting on it, which is why the box on the left changes behaviour without a single new class.\n\n" +
            "Notice that <b>Shield</b> and <b>Loot</b> only do anything once <b>Health</b> is attached. Small " +
            "components cooperate through the object they share - they do not need to know about each other, " +
            "and they do not need a common base class.\n\n" +
            "With inheritance you would need a class per combination, and C# only gives you one parent.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 190);

        float x = 960;
        LabUI.Label(card, "h", "FOUR ENEMIES, THE SAME FIVE PIECES", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(x, LabUI.CardTop, 804, 20);
        LabUI.Hairline(card, x, LabUI.CardTop + 26, 804);

        Combo(card, x, 104, "Grunt",  "Health + Walk");
        Combo(card, x, 146, "Flyer",  "Health + Fly");
        Combo(card, x, 188, "Turret", "Health + Shooter");
        Combo(card, x, 230, "Boss",   "Health + Fly + Shooter + Shield + Loot");
    }

    void Combo(Transform card, float x, float y, string name, string parts)
    {
        LabUI.Label(card, "n", name, 17, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(x, y, 160, 24);
        LabUI.Label(card, "p", parts, 17, LabTheme.Green, TextAnchor.UpperLeft).At(x + 150, y, 654, 24);
    }

    // =========================================================================
    void Toggle(int i)
    {
        _on[i] = !_on[i];
        Refresh();
    }

    /// <summary>Redraw the two lists after the attached set changes.</summary>
    void Refresh()
    {
        for (int i = 0; i < Count; i++)
        {
            _optBg[i].color   = _on[i] ? Tint[i].A(0.18f) : LabTheme.Surface2;
            _optName[i].color = _on[i] ? Tint[i] : LabTheme.Ink;
            _optDesc[i].color = LabTheme.InkDim;
        }

        // Transform is always the first row and can never be removed.
        _rowBg[0].color   = LabTheme.Violet.A(0.16f);
        _rowName[0].text  = "Transform";
        _rowName[0].color = LabTheme.Violet;
        _rowTag[0].text   = "always there";

        int row = 1;
        for (int i = 0; i < Count; i++)
        {
            if (!_on[i]) continue;
            _rowBg[row].gameObject.SetActive(true);
            _rowBg[row].color   = Tint[i].A(0.14f);
            _rowName[row].text  = Names[i];
            _rowName[row].color = Tint[i];
            _rowTag[row].text   = "component";
            row++;
        }
        for (int i = row; i <= Count; i++) _rowBg[i].gameObject.SetActive(false);

        int n = row - 1;
        _countNote.text = n == 0 ? "Transform only" : n + (n == 1 ? " component" : " components");

        string list = LabTheme.Tag(LabTheme.Violet) + "Transform</color>";
        for (int i = 0; i < Count; i++)
            if (_on[i]) list += "  +  " + LabTheme.Tag(Tint[i]) + Names[i] + "</color>";

        _summary.text = "<b>Enemy_04</b>  =  " + list +
                        "\n\n" + n + " components attached.  <b>0</b> new classes written.";

        _shield.gameObject.SetActive(_on[4]);
        _hpBg.gameObject.SetActive(_on[0]);
        if (!_on[0]) { _hp = 1f; _dead = false; }
    }

    public override void OnShow()
    {
        _t = 0f; _hp = 1f; _dead = false; _deadT = 0f; _coinLife = 0f;
        for (int i = 0; i < MaxBullets; i++) { _bAlive[i] = false; _bullet[i].gameObject.SetActive(false); }
        _coin.gameObject.SetActive(false);
    }

    // =========================================================================
    public override void Tick()
    {
        float dt = Time.deltaTime;
        _t += dt;

        // ---- Health, and dying ------------------------------------------------
        if (_on[0])
        {
            if (_dead)
            {
                _deadT -= dt;
                if (_deadT <= 0f) { _dead = false; _hp = 1f; }
            }
            else
            {
                _hp -= (_on[4] ? 0.11f : 0.22f) * dt;   // Shield halves the damage
                if (_hp <= 0f) Die();
            }
        }

        _enemyImg.gameObject.SetActive(!_dead);
        if (_on[0])
        {
            var hf = (RectTransform)_hpFill.transform;
            hf.sizeDelta = new Vector2(68f * Mathf.Clamp01(_hp), 8f);
            _hpFill.color = _hp > 0.5f ? LabTheme.Green : _hp > 0.25f ? LabTheme.Amber : LabTheme.Red;
        }

        // ---- Where the body is -------------------------------------------------
        float ex = _on[1] ? Mathf.Sin(_t * 1.15f) * 190f : 0f;
        float ey = _on[2] ? Mathf.Sin(_t * 2.30f) * 62f  : 0f;
        _enemy.anchoredPosition = new Vector2(ex, ey);

        // ---- Shooting -----------------------------------------------------------
        if (_on[3] && !_dead)
        {
            _shootT -= dt;
            if (_shootT <= 0f)
            {
                _shootT = 0.65f;
                Fire(ex, ey);
            }
        }
        for (int i = 0; i < MaxBullets; i++)
        {
            if (!_bAlive[i]) continue;
            _bx[i] += 320f * dt;
            if (_bx[i] > ArenaW * 0.5f + 20f)
            {
                _bAlive[i] = false;
                _bullet[i].gameObject.SetActive(false);
                continue;
            }
            ((RectTransform)_bullet[i].transform).anchoredPosition = new Vector2(_bx[i], _by[i]);
        }

        // ---- The coin --------------------------------------------------------------
        if (_coinLife > 0f)
        {
            _coinLife -= dt;
            _coinVy -= 620f * dt;
            _coinY += _coinVy * dt;
            float floor = -ArenaH * 0.5f + 42f;
            if (_coinY < floor) { _coinY = floor; _coinVy = 0f; }
            ((RectTransform)_coin.transform).anchoredPosition = new Vector2(_coinX, _coinY);
            _coin.color = LabTheme.Green.A(Mathf.Clamp01(_coinLife));
            if (_coinLife <= 0f) _coin.gameObject.SetActive(false);
        }
    }

    void Die()
    {
        _dead = true;
        _deadT = 1.1f;
        _hp = 0f;

        if (!_on[5]) return;   // no Loot component, no coin

        _coinX = _enemy.anchoredPosition.x;
        _coinY = _enemy.anchoredPosition.y;
        _coinVy = 180f;
        _coinLife = 1.6f;
        _coin.gameObject.SetActive(true);
    }

    void Fire(float ex, float ey)
    {
        for (int i = 0; i < MaxBullets; i++)
        {
            if (_bAlive[i]) continue;
            _bAlive[i] = true;
            _bx[i] = ex + 34f;
            _by[i] = ey;
            _bullet[i].gameObject.SetActive(true);
            ((RectTransform)_bullet[i].transform).anchoredPosition = new Vector2(_bx[i], _by[i]);
            return;
        }
    }
}
