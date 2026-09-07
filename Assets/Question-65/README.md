# Question 65 - opaque, cutout and blend

Open `Assets/Question-65/Question-65.unity` and press Play.

**1. What the GPU may skip** - four layers over one pixel, and which of them run a
fragment shader in each mode. Then the arithmetic: layers, coverage, and pixels
shaded at 1080p.

**2. Why mobile is different** - tile-based GPUs and hidden surface removal, and
why `clip()` switches that optimisation off. This is the part that surprises
people: cutout is cheaper than blending and considerably dearer than opaque.

**3. Which one, for what** - the three modes as a table, how to see it on your own
scene in five minutes, and the answer in one sentence that never says
"transparency is slow".
