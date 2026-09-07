# Question 89 - the Unity Test Framework

Open `Assets/Question-89/Question-89.unity` and press Play.

**1. Run them, here** - twelve real assertions against real plain-C# logic:
damage with armour, health clamping, inventory stacking and refusal, and seeded
generation determinism. They are executed by the panel and timed with a
Stopwatch, and they finish in microseconds because not one GameObject is created.

Press `Break the damage formula` - it removes the floor that keeps damage at one
- and the suite goes red immediately. That is the whole argument for writing
them.

**2. Worth it, and not** - what is worth testing, what is a waste of an
afternoon, and the difference between Edit Mode and Play Mode tests.

**3. Setup, and the answer** - the two shapes of test written out, the two
minutes of setup, and the step everybody forgets.

The break switch is reset when the scene stops.
