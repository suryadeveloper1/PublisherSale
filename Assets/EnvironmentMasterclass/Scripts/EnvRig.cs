using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Moves the camera. Two ways: glide to a numbered stop, or fly it yourself.
///
/// Guided travel is what you want while recording - it lands on a composed shot
/// every time, at eye height, off to one side, which is exactly what Chapter 32
/// asks for. Free flight is for when you want to look at something closely.
/// </summary>
public class EnvRig : MonoBehaviour
{
    public List<EnvStop> Stops;
    public EnvHeroStage Hero;
    public EnvHud Hud;

    public float FlySpeed = 12f;
    public float FastMultiplier = 3.2f;
    public float LookSensitivity = 0.14f;
    public float TravelTime = 1.35f;

    public int Index { get; private set; }
    public bool FreeFly { get; private set; }

    Camera _cam;
    float _yaw, _pitch;

    // guided travel
    bool _travelling;
    float _t;
    Vector3 _fromPos, _toPos;
    Quaternion _fromRot, _toRot;

    void Awake()
    {
        _cam = GetComponent<Camera>();
        if (_cam == null) _cam = GetComponentInChildren<Camera>();
        var e = transform.eulerAngles;
        _yaw = e.y;
        _pitch = e.x;
    }

    // ---- guided travel ------------------------------------------------------
    public void GoTo(int index, bool instant = false)
    {
        if (Stops == null || Stops.Count == 0) return;
        Index = Mathf.Clamp(index, 0, Stops.Count - 1);

        var stop = Stops[Index];
        _fromPos = transform.position;
        _fromRot = transform.rotation;
        _toPos = stop.CamPos;
        _toRot = Quaternion.LookRotation((stop.LookAt - stop.CamPos).normalized, Vector3.up);

        if (instant)
        {
            transform.SetPositionAndRotation(_toPos, _toRot);
            SyncAngles();
            _travelling = false;
        }
        else
        {
            _travelling = true;
            _t = 0f;
            FreeFly = false;
        }

        if (Hud != null) Hud.ShowStop(Stops[Index]);
    }

    public void Next() { GoTo(Index + 1); }
    public void Previous() { GoTo(Index - 1); }

    void SyncAngles()
    {
        var e = transform.eulerAngles;
        _yaw = e.y;
        _pitch = e.x > 180f ? e.x - 360f : e.x;
    }

    // ==========================================================================
    void Update()
    {
        if (_travelling) Travel();
        ReadInput();
    }

    void Travel()
    {
        _t += Time.unscaledDeltaTime / Mathf.Max(0.05f, TravelTime);
        float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(_t));
        transform.position = Vector3.Lerp(_fromPos, _toPos, k);
        transform.rotation = Quaternion.Slerp(_fromRot, _toRot, k);

        if (_t >= 1f)
        {
            _travelling = false;
            SyncAngles();
        }
    }

    void ReadInput()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        var mouse = Mouse.current;
        if (kb == null) return;

        // ---- stops ---------------------------------------------------------
        if (kb.leftBracketKey.wasPressedThisFrame && Hero != null) Hero.Step(-1);
        if (kb.rightBracketKey.wasPressedThisFrame && Hero != null) Hero.Step(1);
        if (kb.rKey.wasPressedThisFrame && Hero != null) Hero.SetLevel(0);
        if (kb.tKey.wasPressedThisFrame && Hero != null) Hero.SetLevel(10);

        if (kb.pageDownKey.wasPressedThisFrame) Next();
        if (kb.pageUpKey.wasPressedThisFrame) Previous();
        if (kb.tabKey.wasPressedThisFrame) GoTo(0);
        if (kb.enterKey.wasPressedThisFrame && Stops != null) GoTo(Stops.Count - 1);

        // 1-9 are stations 1-9, 0 is station 10
        var digits = new[]
        {
            kb.digit1Key, kb.digit2Key, kb.digit3Key, kb.digit4Key, kb.digit5Key,
            kb.digit6Key, kb.digit7Key, kb.digit8Key, kb.digit9Key,
        };
        for (int i = 0; i < digits.Length; i++)
            if (digits[i].wasPressedThisFrame) GoTo(i + 1);
        if (kb.digit0Key.wasPressedThisFrame) GoTo(10);

        // ---- modes ----------------------------------------------------------
        if (kb.fKey.wasPressedThisFrame) FreeFly = !FreeFly;
        if (kb.hKey.wasPressedThisFrame && Hud != null) Hud.ToggleVisible();

        // ---- free flight ------------------------------------------------------
        // Any movement key takes over from a guided move, so you are never
        // trapped watching an animation you no longer want.
        Vector3 move = Vector3.zero;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) move += Vector3.forward;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) move += Vector3.back;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) move += Vector3.left;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) move += Vector3.right;
        if (kb.eKey.isPressed) move += Vector3.up;
        if (kb.qKey.isPressed) move += Vector3.down;

        bool looking = mouse != null && mouse.rightButton.isPressed;

        if (move.sqrMagnitude > 0.0001f || looking)
        {
            _travelling = false;
            FreeFly = true;
        }

        if (looking)
        {
            Vector2 d = mouse.delta.ReadValue();
            _yaw += d.x * LookSensitivity;
            _pitch = Mathf.Clamp(_pitch - d.y * LookSensitivity, -85f, 85f);
            transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }

        if (move.sqrMagnitude > 0.0001f)
        {
            float speed = FlySpeed * (kb.leftShiftKey.isPressed ? FastMultiplier : 1f);
            transform.position += transform.TransformDirection(move.normalized) * speed * Time.unscaledDeltaTime;
        }
#endif
    }
}
