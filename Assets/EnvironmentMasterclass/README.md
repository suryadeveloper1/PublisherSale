# Environment Masterclass

A walkable Unity scene that lays out the ten steps of building a beautiful
environment **in the order you actually do them**, and then performs those ten
steps live on a single ruin so you can watch the difference happen.

It is the companion to the handbook, *Make Your Unity Environment Beautiful*.

---

## Open it

**Tools ▸ Environment Masterclass ▸ Open Scene**

The first time this folder compiles, the scene builds itself and lands at
`Assets/EnvironmentMasterclass/Scenes/Environment Masterclass.unity`. If it is
not there, use **Tools ▸ Environment Masterclass ▸ Build Scene**.

Then press **Play**. You can also just look around in the Scene view — every
light, material and Volume override is a real object you can select and change.

> The build never touches the scene you already have open. It loads a second
> scene alongside it, fills it in, saves it and closes it again. It also never
> writes to your URP Asset, Quality settings or Project Settings — the entrance
> gate reads them and reports; it never changes them.

---

## What is in it

### The entrance — step zero

Five plates, read live from *this* project:

| Plate | Why it matters |
|---|---|
| Colour Space = Linear | Without it the light maths is wrong everywhere |
| URP Asset ▸ HDR | Without it Bloom cannot exist |
| URP Asset ▸ Depth Texture | Without it fog, depth of field and SSAO do nothing |
| Camera ▸ Post Processing | Without it your whole Volume is ignored |
| Rendering Path = Forward+ | Without it you lose lights past the eighth on an object |

Green means set, red means not, amber means it could not be read from a script.

### The gallery — ten stations

One station per step, in order, alternating down a central walkway. Each has:

- **the same ruin**, built to that step's stage — grey boxes at station 1, a
  finished, graded, fogged ruin at station 10. The geometry never changes.
- **an exhibit** isolating that step's idea: the kelvin scale, the smoothness
  ladder, colour bleed off a red wall, posts receding into fog.
- **the settings**, the actions, and the reason it happens *here* and not later.

Walk from station 1 to station 10 and the argument makes itself: nothing about
the model improved.

### The hero stage — the live demo

At the end of the hall, one large ruin and a level from 0 to 10. Press `]` and
each step is applied for real: a key light appears, ambient turns cool,
tonemapping switches on, greybox materials swap for finished ones, bounce light
arrives, then fog, then detail, then the grade. A row of ten lamps shows how far
through the pipeline you are.

This is the shot worth recording.

---

## Controls

| Key | What it does |
|---|---|
| `1`–`9`, `0` | Go to station 1–10 |
| `Tab` | Back to the entrance |
| `Enter` | Jump to the live demo |
| `Page Up` / `Page Down` | Previous / next stop |
| `[` `]` | Step the live demo down / up |
| `R` / `T` | Live demo to 0 / to 10 |
| `W A S D`, `Q` `E` | Fly (hold `Shift` to move faster) |
| Right mouse drag | Look around |
| `F` | Toggle free flight |
| `H` | Hide the overlay (for clean recording) |

The chips along the bottom of the overlay are clickable too.

---

## The ten steps

| # | Step | Chapters |
|---|---|---|
| 1 | Blockout | 4 |
| 2 | Camera | 32 |
| 3 | Sky + Sun | 6, 7, 9, 14 |
| 4 | Ambient | 9, 15 |
| 5 | Tonemapping | 3, 20, 21 |
| 6 | Materials | 17, 18 |
| 7 | Bake | 8, 10, 11 |
| 8 | Fog + Air | 16, 30 |
| 9 | Detail | 28, 31 |
| 10 | Grading | 22, 23, 24 |

Do them in this order. Backwards, and you will keep resetting everything.

---

## How it is put together

Everything is generated from code — no imported models, textures or fonts — so
the scene works in any URP project with nothing else installed.

| Script | What it is for |
|---|---|
| `EnvContent.cs` | The ten steps: actions, settings, and the reasoning. Edit here to change the words. |
| `EnvTheme.cs` | Colour, materials, kelvin-to-RGB, the primitive mesh cache |
| `EnvBuild.cs` | Primitives, lights, world-space labels, block-built numerals |
| `EnvDiorama.cs` | The ruin, built complete and then stripped back by `SetStage` |
| `EnvStationProps.cs` | The ten exhibits |
| `EnvGallery.cs` | Hall, entrance, stations, and the camera stops |
| `EnvHeroStage.cs` | The live 0–10 demo |
| `EnvLook.cs` | The Global Volume, and how the look is taken apart step by step |
| `EnvHealth.cs` | Reads the five project settings for the gate |
| `EnvRig.cs` | Camera travel and free flight (new Input System) |
| `EnvHud.cs` | The overlay, built on LabKit |
| `EnvSceneRuntime.cs` | Wakes a saved scene up: rebuilds the stop list and the overlay |
| `Editor/EnvMasterclassBuilder.cs` | Builds and saves the scene; auto-runs once |

Generated materials and the Volume Profile are written to
`Assets/EnvironmentMasterclass/Generated/`.

---

## Things worth trying on camera

- **Select the Global Volume** and turn Tonemapping from ACES to None while the
  hero ruin is at level 10. Everything bright goes flat white.
- **Set the live demo to 3, then 4.** Only the ambient changed, and the whole
  scene gained depth. That is warm key against cool fill, and nothing else.
- **Stand at station 1 and look down the hall.** Ten versions of the same ruin,
  and only the last one looks like a game.
- **Select any Station Key light** and set Shadow Type to None. Watch the ruin
  stop touching the ground.
- **Bake it.** The hall is already marked Static and the emissive strips are
  set up to contribute — Window ▸ Rendering ▸ Lighting ▸ Generate Lighting.

---

## Notes

- Built for **Unity 6 / URP 17**. Uses the new Input System.
- Roughly 2,000 objects and about 60 lights. Forward+ handles the lights; if you
  are on plain Forward you will see some drop out — that is Chapter 2's point.
- The overlay is built at run time (its rounded panels are generated textures),
  which is why the saved scene contains the world but not the HUD.
