# Question 46 - timeScale and pause

Open `Assets/Question-46/Question-46.unity` and press Play.

**1. Two clocks, both real** - drag `Time.timeScale` and watch one marker stop
while the other carries on. The FixedUpdate counter is measured, and so is the
Update counter - which keeps climbing at timeScale 0, because Update never
stopped.

**2. What stops, what does not** - the table, and the three things a pause has to
handle itself: the menu's Animator update mode, `WaitForSecondsRealtime`, and
audio.

**3. The slow-motion trap** - `timeScale` scales the clock but not the step, so
bullet time judders. The switch applies `fixedDeltaTime = 0.02f * timeScale` to
the real Time settings and the step count goes back to 50 a second.

The scene restores `timeScale` and `fixedDeltaTime` when it is disabled.
