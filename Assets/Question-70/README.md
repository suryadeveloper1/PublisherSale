# Question 70 - culling and LOD

Open `Assets/Question-70/Question-70.unity` and press Play.

**1. Three doors, running** - 169 real objects and a real wall with a real
collider, with a real camera turning on the spot above them. Every frame each
object is classified: outside the frustum (`GeometryUtility.TestPlanesAABB`
against the real camera planes, the same test Unity runs), hidden behind the wall
(a real `Physics.Linecast`), dropped by LOD, or drawn. The top-down map is that
classification, live. Toggle occlusion and LOD off and watch the last two numbers
climb.

**2. What each one removes** - the three mechanisms side by side with what each
removes and what each costs, plus the three things to check before changing
anything: Stats, the Frame Debugger, and shadow distance.

**3. Where it stops paying** - occlusion culling trades CPU for GPU and is a poor
deal in open country; LOD does nothing unless each level roughly halves; and the
fourth mechanism nobody mentions, `camera.layerCullDistances`.

The wall test demonstrates the idea of occlusion culling with a real physics
query, not Unity's baked visibility data. The per-level triangle counts
(10k / 4k / 1.5k) are a plausible asset, not a measurement - everything else on
that panel is.
