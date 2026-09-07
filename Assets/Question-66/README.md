# Question 66 - instancing and property blocks

Open `Assets/Question-66/Question-66.unity` and press Play.

**1. Colour a thousand crates** - 200 real cubes are created in the scene and
coloured three ways: one shared material, `renderer.material`, and a
`MaterialPropertyBlock`. The draw-call, SetPass and instanced-draw counts come
from the editor's own statistics, the distinct-material count is read off the renderers,
and the live material count and heap are read from Unity and the runtime. Press
`renderer.material` twice and watch the leaked materials add up.

**2. Four ways, one decision** - SRP Batcher, GPU Instancing,
MaterialPropertyBlock and static batching, side by side, with the line that
costs you the batch next to the line that keeps it.

**3. When 100,000 is the number** - past the point where a GameObject per thing
is affordable: `DrawMeshInstanced`, `RenderMeshIndirect`, the four-line decision,
and the answer in the order that makes it land.

The draw-call, SetPass and instanced-draw figures are editor statistics, so they
read `editor` in a player build. Everything else on that panel is measured at runtime.
