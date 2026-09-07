# Question 33 - CPU bound or GPU bound

Open `Assets/Question-33/Question-33.unity` and press Play.

**1. Whoever is slower wins** - drag the two ms sliders and watch the shorter one
spend the difference waiting. Take the shorter side down to 2 ms and the frame
time does not move at all; that is the whole argument.

Underneath, this scene's own frame time, measured. The load slider runs a real
arithmetic loop in Update, so the number climbs for real while the picture stays
identical - which is what CPU bound looks like from the inside.

**2. The 30-second test** - halve the resolution and measure again. What each
outcome means and what to look at next, plus the Profiler rows that say the same
thing.

**3. How to measure** - the five steps, why the Editor's numbers are not the
game's, and `ProfilerMarker` for naming your own blocks.
