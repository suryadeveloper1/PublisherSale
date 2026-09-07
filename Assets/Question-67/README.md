# Question 67 - render textures and camera stacking

Open `Assets/Question-67/Question-67.unity` and press Play.

**1. A minimap, actually running** - a real orthographic camera renders a real
little world into a real RenderTexture, shown on a RawImage in the panel. Change
the resolution, switch to every-third-frame, and narrow the culling mask; the
RenderTexture memory, the renders per second, the CPU milliseconds around the
`Render()` call and the renderers passing the mask are all read back off the
objects.

**2. Three jobs, one idea** - minimap, mirror and non-clipping weapon side by
side, what each is built from, and the part people miss in each. Plus the five
lines of the minimap itself, and why they go in `LateUpdate`.

**3. Is it on screen?** - a real transform orbits the real main camera while
`Camera.main.WorldToScreenPoint` is printed. Watch x and y stay plausible while
z goes negative: that is the bug behind every indicator arrow that points the
wrong way.

The CPU millisecond figure is a Stopwatch around `Camera.Render()`, so it is the
submit cost on this machine, not the GPU's.
