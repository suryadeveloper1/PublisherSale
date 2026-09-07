# Question 16 - Raycast, SphereCast, OverlapSphere, RaycastAll

Open `Assets/Question-16/Question-16.unity` and press Play.

**1. Four questions** - pick a function and the arena draws the shape it actually
tests and highlights what it would return. SphereCast catching what the thin ray
slid past is the one worth pausing on.

**2. LayerMask bits** - tick layers and watch the integer and the binary. With a
single layer selected it spells out exactly what passing the raw layer number
would have selected instead.

**3. Traps and NonAlloc** - hitting your own collider, RaycastAll not being
sorted, trigger interaction, and when NonAlloc is worth it.
