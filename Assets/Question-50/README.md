# Question 50 - Git and Unity

Open `Assets/Question-50/Question-50.unity` and press Play.

**1. Read your own .meta** - this panel opens `Q50Lab.cs.meta` from this project,
pulls the GUID out of it, then finds that same GUID inside `Question-50.unity`
and prints the line. The whole reference system, demonstrated on the file you are
looking at. (It reads the Assets folder, so it works in the Editor and not in a
build - the panel says so.)

**2. Setup, and three mistakes** - Visible Meta Files, Force Text serialization,
the ignore list, and the three mistakes that ruin a team's day.

**3. Scene merges, and LFS** - why merging a scene is unverifiable rather than
merely hard, `UnityYAMLMerge`, and the three ways to avoid the problem instead.
