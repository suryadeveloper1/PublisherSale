# Question 21 - material vs sharedMaterial

Open `Assets/Question-21/Question-21.unity` and press Play.

**1. The copy you never asked for** - three real cubes on one real material asset.
Tint them through `sharedMaterial` and the instance ids stay identical. Tint them
through `.material` and all three change, gain `(Instance)` in the name, and stop
pointing at the asset.

**2. Two costs at once** - a live experiment. Forty renderers, `.material`
touched on each, then the objects destroyed and unused assets unloaded. The four
material counts are read off this machine, not asserted. Tick *Destroy(mat) as we
go* and run it again.

**3. What to use instead** - `MaterialPropertyBlock` on the same three renderers,
so you can check afterwards that all three are still on the asset.
