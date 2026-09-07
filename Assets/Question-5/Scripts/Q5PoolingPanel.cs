using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - the same effect, spawned two ways.
///
/// Left lane really calls Instantiate and Destroy. Right lane creates a handful
/// of objects once and flips SetActive on them forever. The counters are real.
/// </summary>
public class Q5PoolingPanel : LabPanel
{
    public override string TabName { get { return "Why pooling wins"; } }

    const float LaneW = 856f, LaneH = 200f;
    const float SpawnEvery = 0.07f;
    const float Life = 1.25f;
    const float Speed = 620f;

    class Dot
    {
        public Image Img;
        public float X, Y, T;
        public bool Alive;
    }

    RectTransform _leftLane, _rightLane;
    readonly List<Dot> _fresh = new List<Dot>();   // Instantiate / Destroy
    readonly List<Dot> _pool  = new List<Dot>();   // SetActive on / off

    int _createdFresh, _createdPooled;
    float _spawnT;
    Text _statFresh, _statPooled, _verdict;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Lanes", "The same effect, spawned two ways", 0, 0, W, 470);
        LabUI.CardNote(card, "both lanes fire at exactly the same rate");

        _leftLane  = Lane(card, LabUI.CardPad, LabTheme.Red,   "Destroy and Instantiate",
                          "new object every time, thrown away 1.25 s later", out _statFresh);
        _rightLane = Lane(card, LabUI.CardPad + LaneW + 24f, LabTheme.Green, "Pool with SetActive",
                          "a few objects, hidden and reused forever", out _statPooled);

        _verdict = LabUI.Label(card, "v", "", 17, LabTheme.InkMid).At(LabUI.CardPad, 400, W - 56, 50);

        BuildWhy();
    }

    RectTransform Lane(Transform card, float x, Color c, string title, string sub, out Text stat)
    {
        LabUI.Label(card, "t", title, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(x, LabUI.CardTop, LaneW, 26);
        LabUI.Label(card, "s", sub, LabTheme.Caption, LabTheme.InkDim).At(x, LabUI.CardTop + 26, LaneW, 20);

        var lane = LabUI.Box(card, "lane", LabTheme.Bg).At(x, 122, LaneW, LaneH);
        lane.gameObject.AddComponent<RectMask2D>();

        stat = LabUI.Label(card, "st", "", 17, LabTheme.Ink, TextAnchor.UpperLeft).At(x, 336, LaneW, 56);
        return (RectTransform)lane.transform;
    }

    void BuildWhy()
    {
        var card = LabUI.Card(Root, "Why", "Why this matters more than it looks", 0, 494, W, 286);

        LabUI.Label(card, "body",
            "Destroy plus Instantiate allocates memory every single time and hands the garbage collector more work. " +
            "Do it for bullets, hit numbers or footstep effects and you get a slow, regular hitch that is very hard " +
            "to trace back to its cause.\n\n" +
            "<b>SetActive flips one flag.</b> No allocation, no collection, no hitch. That is the whole reason " +
            "pooling exists - and why SetActive(false) is a different tool from Destroy rather than a weaker one.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 190);

        LabUI.Label(card, "iv",
            "\"<b>enabled</b> switches off one component. <b>SetActive</b> switches off the whole GameObject and its " +
            "children, and fires OnDisable. <b>Destroy</b> removes the object, but at the end of the frame, so its " +
            "Update can run one more time that frame - I keep an isDead flag for that. <b>DestroyImmediate</b> I only " +
            "use in editor tooling, because it can delete assets off disk. And anything that spawns repeatedly at " +
            "runtime I pool with SetActive instead of destroying, because Destroy and Instantiate build up GC pressure.\"",
            LabTheme.Small, LabTheme.InkMid).At(960, LabUI.CardTop, 804, 190);
    }

    // =========================================================================
    public override void OnShow()
    {
        for (int i = 0; i < _fresh.Count; i++)
            if (_fresh[i].Img != null) Object.Destroy(_fresh[i].Img.gameObject);
        _fresh.Clear();

        for (int i = 0; i < _pool.Count; i++)
        {
            _pool[i].Alive = false;
            if (_pool[i].Img != null) _pool[i].Img.gameObject.SetActive(false);
        }

        _createdFresh = 0;
        _createdPooled = _pool.Count;
        _spawnT = 0f;
    }

    public override void Tick()
    {
        float dt = Time.deltaTime;

        _spawnT -= dt;
        if (_spawnT <= 0f)
        {
            _spawnT = SpawnEvery;
            SpawnFresh();
            SpawnPooled();
        }

        StepFresh(dt);
        StepPooled(dt);

        _statFresh.text = string.Format(
            "GameObjects allocated so far\n{0}<b>{1}</b></color>          alive right now: {2}",
            LabTheme.Tag(LabTheme.Red), _createdFresh, _fresh.Count);

        int aliveP = 0;
        for (int i = 0; i < _pool.Count; i++) if (_pool[i].Alive) aliveP++;
        _statPooled.text = string.Format(
            "GameObjects allocated so far\n{0}<b>{1}</b></color>          alive right now: {2}",
            LabTheme.Tag(LabTheme.Green), _createdPooled, aliveP);

        _verdict.text = _createdFresh < 30
            ? "<color=#97A6BE>Watch the two numbers for a few seconds.</color>"
            : string.Format("The left lane has allocated and thrown away {0}<b>{1}</b></color> GameObjects. " +
                            "The right lane settled at {2}<b>{3}</b></color> and has not allocated since. " +
                            "Same effect on screen.",
                            LabTheme.Tag(LabTheme.Red), _createdFresh,
                            LabTheme.Tag(LabTheme.Green), _createdPooled);
    }

    // ---- the wasteful lane ---------------------------------------------------
    void SpawnFresh()
    {
        var d = new Dot { Y = Random.Range(-70f, 70f), X = -LaneW * 0.5f + 20f, T = 0f, Alive = true };
        d.Img = LabUI.Centered(_leftLane, "Shot", LabTheme.Red, 0, d.X, d.Y, 16, 6);
        _fresh.Add(d);
        _createdFresh++;               // a brand new GameObject, every single time
    }

    void StepFresh(float dt)
    {
        for (int i = _fresh.Count - 1; i >= 0; i--)
        {
            var d = _fresh[i];
            d.T += dt;
            d.X += Speed * dt;
            if (d.T >= Life)
            {
                Object.Destroy(d.Img.gameObject);   // and straight into the garbage
                _fresh.RemoveAt(i);
                continue;
            }
            ((RectTransform)d.Img.transform).anchoredPosition = new Vector2(d.X, d.Y);
        }
    }

    // ---- the pooled lane ------------------------------------------------------
    void SpawnPooled()
    {
        Dot d = null;
        for (int i = 0; i < _pool.Count; i++)
            if (!_pool[i].Alive) { d = _pool[i]; break; }

        if (d == null)
        {
            d = new Dot();
            d.Img = LabUI.Centered(_rightLane, "Shot", LabTheme.Green, 0, 0, 0, 16, 6);
            _pool.Add(d);
            _createdPooled++;          // only ever happens while the pool is filling up
        }

        d.Alive = true;
        d.T = 0f;
        d.X = -LaneW * 0.5f + 20f;
        d.Y = Random.Range(-70f, 70f);
        d.Img.gameObject.SetActive(true);   // one flag, no allocation
    }

    void StepPooled(float dt)
    {
        for (int i = 0; i < _pool.Count; i++)
        {
            var d = _pool[i];
            if (!d.Alive) continue;
            d.T += dt;
            d.X += Speed * dt;
            if (d.T >= Life)
            {
                d.Alive = false;
                d.Img.gameObject.SetActive(false);
                continue;
            }
            ((RectTransform)d.Img.transform).anchoredPosition = new Vector2(d.X, d.Y);
        }
    }
}
