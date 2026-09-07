using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - a prefab inside a prefab, and who owns which change.
/// </summary>
public class Q7NestedPanel : LabPanel
{
    public override string TabName { get { return "Nested prefabs"; } }

    const float BoxW = 540f;

    int  _weaponDamage = 10;      // lives in Weapon.prefab
    bool _enemyOverride;          // lives in Enemy.prefab
    int  _enemyDamage = 40;
    bool _sceneOverride;          // lives in the scene file
    int  _sceneDamage = 75;

    Text[] _val = new Text[3];
    Text[] _tag = new Text[3];
    Image[] _box = new Image[3];
    Text _story;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Nested", "One Weapon prefab, used inside an Enemy prefab", 0, 0, W, 430);
        LabUI.CardNote(card, "the number shown is the weapon's damage");

        Box(card, 0, 28,                      LabTheme.Green,  "WEAPON.PREFAB",  "the weapon asset itself",
            "Its own asset on disk. Edit it here and every user sees it.");
        Box(card, 1, 28 + BoxW + 46f,         LabTheme.Violet, "ENEMY.PREFAB",   "contains a Weapon instance",
            "Can override the nested weapon. The override is stored in Enemy.prefab.");
        Box(card, 2, 28 + (BoxW + 46f) * 2f,  LabTheme.Amber,  "SCENE OBJECT",   "an Enemy dropped in a level",
            "Can override it again. That one is stored in the scene file.");

        Arrow(card, 28 + BoxW + 8f);
        Arrow(card, 28 + (BoxW + 46f) + BoxW + 8f);

        LabUI.Chip(card, "Edit Weapon.prefab  (damage 10 <-> 25)", 28, 350, BoxW, 44,
                   LabTheme.Green, ToggleWeapon, 15).AsAction();
        LabUI.Chip(card, "Override on Enemy.prefab  (40)", 28 + BoxW + 46f, 350, BoxW, 44,
                   LabTheme.Violet, ToggleEnemy, 15).AsAction();
        LabUI.Chip(card, "Override in the scene  (75)", 28 + (BoxW + 46f) * 2f, 350, BoxW, 44,
                   LabTheme.Amber, ToggleScene, 15).AsAction();

        BuildStory();
        Refresh();
    }

    void Box(Transform card, int i, float x, Color c, string kind, string name, string body)
    {
        _box[i] = LabUI.Round(card, "b", LabTheme.Surface2, 12).At(x, LabUI.CardTop, BoxW, 248);
        var h = _box[i].transform;

        LabUI.Label(h, "k", kind, LabTheme.Caption, c, TextAnchor.UpperLeft, FontStyle.Bold).At(20, 18, BoxW - 40, 20);
        LabUI.Label(h, "n", name, 17, LabTheme.Ink, TextAnchor.UpperLeft).At(20, 40, BoxW - 40, 24);

        LabUI.Label(h, "dl", "damage", LabTheme.Caption, LabTheme.InkDim).At(20, 82, 200, 18);
        _val[i] = LabUI.Label(h, "v", "", 44, c, TextAnchor.UpperLeft, FontStyle.Bold).At(20, 100, 260, 52);
        _tag[i] = LabUI.Label(h, "t", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperRight).At(BoxW - 240, 112, 220, 24);

        LabUI.Label(h, "b", body, LabTheme.Caption, LabTheme.InkDim).At(20, 170, BoxW - 40, 60);
    }

    void Arrow(Transform card, float x)
    {
        LabUI.Box(card, "line", LabTheme.Line).At(x, 190, 30, 2);
        LabUI.Label(card, "al", "inside", 12, LabTheme.InkDim, TextAnchor.UpperCenter).At(x - 15, 196, 60, 18);
    }

    void BuildStory()
    {
        var card = LabUI.Card(Root, "Why", "Who owns which change", 0, 454, W, 326);

        LabUI.Label(card, "body",
            "A nested prefab still belongs to itself. Open Weapon.prefab, change its damage, and every enemy in " +
            "the game that has not overridden it picks the change up straight away.\n\n" +
            "From inside Enemy.prefab you cannot edit Weapon.prefab. What you can do is <b>override</b> the weapon " +
            "on this particular enemy, and that override is written into <b>Enemy.prefab</b> - not into the weapon.\n\n" +
            "That is why Unity asks you which prefab to apply a change to. It is genuinely ambiguous: the same edit " +
            "could belong to the weapon, to the enemy, or only to this one object in this one scene.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 210);

        _story = LabUI.Label(card, "s", "", LabTheme.Small, LabTheme.InkMid).At(960, LabUI.CardTop, 804, 210);
    }

    // =========================================================================
    void ToggleWeapon() { _weaponDamage = _weaponDamage == 10 ? 25 : 10; Refresh(); }
    void ToggleEnemy()  { _enemyOverride = !_enemyOverride; Refresh(); }
    void ToggleScene()  { _sceneOverride = !_sceneOverride; Refresh(); }

    public override void OnShow()
    {
        _weaponDamage = 10;
        _enemyOverride = false;
        _sceneOverride = false;
        Refresh();
    }

    void Refresh()
    {
        int enemyEff = _enemyOverride ? _enemyDamage : _weaponDamage;
        int sceneEff = _sceneOverride ? _sceneDamage : enemyEff;

        Set(0, _weaponDamage, true,  LabTheme.Green,  "stored in the weapon asset");
        Set(1, enemyEff, _enemyOverride, LabTheme.Violet, _enemyOverride ? "override, stored in Enemy.prefab" : "live from Weapon.prefab");
        Set(2, sceneEff, _sceneOverride, LabTheme.Amber,  _sceneOverride ? "override, stored in the scene" : "live from Enemy.prefab");

        string s = "<b>If you edit Weapon.prefab right now:</b>\n\n";
        s += _enemyOverride
            ? LabTheme.Tag(LabTheme.Red) + "Enemy.prefab will not move.</color>  It has its own value.\n\n"
            : LabTheme.Tag(LabTheme.Green) + "Enemy.prefab follows.</color>\n\n";
        s += _sceneOverride
            ? LabTheme.Tag(LabTheme.Red) + "The scene object will not move either.</color>  It has its own value.\n\n"
            : LabTheme.Tag(LabTheme.Green) + "The scene object follows too.</color>\n\n";
        s += "<color=#97A6BE>Revert an override and that level starts listening again - the stored value is thrown away.</color>";
        _story.text = s;
    }

    void Set(int i, int value, bool owns, Color c, string tag)
    {
        _val[i].text = value.ToString();
        _val[i].color = owns ? c : LabTheme.InkDim;
        _tag[i].text = tag;
        _tag[i].color = owns ? c : LabTheme.InkDim;
        _box[i].color = owns ? c.A(0.13f) : LabTheme.Surface2;
    }
}
