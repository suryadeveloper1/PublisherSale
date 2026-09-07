# Question 57 - works in the Editor, breaks in the build

Open `Assets/Question-57/Question-57.unity` and press Play.

**1. The checklist** - Development Build first, then seven causes in the order
they are worth checking. Where the log lives on each platform.

**2. Check this project** - two of the seven, answered here. It reads Build
Settings at runtime and lists what is actually in it, including whether this
scene is - and it really tries to write a file to `dataPath` and to
`persistentDataPath`, and reports which one worked.

**3. Stripping, and a habit** - the class that vanishes because it is only ever
created by name, the two ways to keep it, and the two habits that prevent most of
this: build weekly, and keep `#if UNITY_EDITOR` out of gameplay code.
