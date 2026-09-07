# Question 2 — Update, FixedUpdate and LateUpdate

Open `Assets/Question-2/Question-2.unity` and press Play.

The scene holds only a camera and one component (`Q2Lab`). Everything you see is
built from code at runtime, so there is nothing to wire up in the Inspector.

---

## Three sections

### 1. The frame loop — how many times does each one run?

Three live counters for the current frame, and the last second drawn on a real
time axis: render frames on the top row (block width = that frame's real
duration), physics ticks on the row below (always the same gap).

`Update` and `LateUpdate` never move off 1. `FixedUpdate` bounces between 0 and
several. The line at the bottom right counts it out over the last 150 frames.

### 2. Physics in FixedUpdate — why the loop matters

Two blocks, the same force, the same drag, the same code. The only difference is
which callback calls `AddForce`.

Unity does not apply a force when you call `AddForce` — it accumulates it and
applies the total at the next physics step. So calling it from `Update` applies
it as many times per step as the frame rate allows:

| Frame rate | Update calls per 50 Hz step | Result |
|---|---|---|
| 200 FPS | 4 | 4x too fast |
| 60 FPS | 1.2 | 1.2x — looks fine on your machine |
| 10 FPS | 0.2 | 5x too slow |

The green block reads the same speed at every frame rate. The red one does not.

### 3. Camera in LateUpdate — why order matters

Two viewports, one target, one white centre line. Each camera's only job is to
hold the square on that line.

The left camera follows in `Update` and reads the target before it has moved this
frame, so it is always one frame stale — and because the error changes every
frame, you see it as jitter. The right camera follows in `LateUpdate`, which Unity
guarantees runs after every `Update`, and sits at 0.0 px forever.

Drop to 10 FPS to make the left one fall apart.

---

## Control bar (always visible)

- **Frame rate** — 10 / 30 / 60 / 120 / 200 / Max (vSync is turned off so this actually takes effect)
- **Physics step** — 0.01 s · 0.02 s · 0.05 s (`Time.fixedDeltaTime`)
- **Right now** — live FPS and physics steps per second
- **Stall one frame** — blocks a single frame for 250 ms so you can watch the physics catch up

---

## Suggested recording flow (about 9 minutes)

**Section 1**

1. At 60 FPS, point at the three big numbers. `Update` and `LateUpdate` never move;
   `FixedUpdate` flickers between 0 and 1. Read the distribution line.
2. Switch to **200 FPS** — most frames now run FixedUpdate zero times.
3. Switch to **10 FPS** — each block is wide and holds about five ticks. Land the
   sentence: *frame length changes, the physics step never does.*
4. Press **Stall one frame**: one red block, then a burst of catch-up ticks.
5. Change the **physics step** to 0.01 s and watch the tick density double.

**Section 2**

6. At 60 FPS both blocks look close, which is exactly why this bug survives review.
7. Go to **200 FPS**. The red block pulls away; the readout says how many times too fast.
8. Go to **10 FPS**. Now the red block crawls. The green number never changed.
9. Point at *Update calls per physics step* — that single number explains all of it.

**Section 3**

10. At 60 FPS the left square already wobbles a little. Drop to **10 FPS** and it
    swings across the line while the right one stays pinned.
11. Compare the two peak numbers, then read the code on the right.

---

## The scripts

`Assets/Question-2/Scripts/`

| File | Role |
|---|---|
| `Q2FrameProbe.cs` | The instrument. Execution order −10000 makes its `Update` the first of the frame; `Q2FrameProbeEnd` at +10000 makes its `LateUpdate` the last. Everything between those two is one frame. |
| `Q2FrameLoopPanel.cs` | Section 1 — counters and the timeline. |
| `Q2PhysicsDemo.cs` | `Q2Thruster` — models Unity's force accumulator honestly. |
| `Q2PhysicsPanel.cs` | Section 2. |
| `Q2CameraDemo.cs` | `Q2FollowTarget`, `Q2FollowInUpdate` (order −150), `Q2FollowInLateUpdate`, `Q2FollowMeter` (order +20000). |
| `Q2CameraPanel.cs` | Section 3. |
| `Q2Lab.cs` | Builds the page, owns the tabs and the control bar. |
| `Q2Panel.cs` | Base class for a Question-2 section. |

The look and the page shell live in `Assets/LabKit/Scripts/`, shared by every
question scene: `LabTheme` (colours, type scale, generated rounded sprites),
`LabUI` (cards, labels, chips, tabs), `LabPanel` (a section) and `LabScene`
(canvas, heading, tabs, control bar).

`Q2Lab.OnDisable` restores `Time.fixedDeltaTime`, `Time.timeScale`, `targetFrameRate`
and vSync when you leave Play mode, so the rest of your project is unaffected.
