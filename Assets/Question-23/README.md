# Question 23 - vertex and fragment stages

Open `Assets/Question-23/Question-23.unity` and press Play.

**1. Two stages, two crowds** - pick a screen, drag the vertex count and how much
of the screen the object covers, and read how many times each stage runs. The
ratio is computed, not asserted. Push coverage to 100% to see why full-screen
effects are priced the way they are.

**2. What belongs where** - the two lists, and the single question that sorts any
line of shader code: would this value be wrong if it were worked out at the three
corners and blended?

**3. Three real cuts** - move work to the vertex stage, count texture samples,
avoid branches. The channel-packing arithmetic is live: drag the number of masks
and toggle packing.
