# Question 82 - time slicing and AI budgets

Open `Assets/Question-82/Question-82.unity` and press Play.

**1. Nine milliseconds, or one** - the same AI work, spread four ways: every
enemy every frame, frame buckets, a budget cursor, and level of detail by
distance. The thinking is real work and the milliseconds are a Stopwatch around
it. Move the enemy count and switch between the four.

**2. The director, and the trap** - the manager in fifteen lines, what may be
sliced and what may never be, and the delta-time mistake that turns every
cooldown into a bug.

**3. The question behind it** - why the answer starts by reframing rather than
optimising, and how this composes with the vision-check ordering, the throttled
SetDestination and the update manager from the earlier questions.

The AI itself is a stand-in - a small target scan - but the cost of running it
two hundred times, and the saving from not doing so, are measured.
