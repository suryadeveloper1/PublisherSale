# Question 91 - CI and automated builds

Open `Assets/Question-91/Question-91.unity` and press Play.

**1. Build as code** - the panel reads the inputs a build script would use out of
this project: the actual scene list in build order, the product, company, version
and Unity version, and the size of the Library folder on disk - which is what a
fresh CI machine has to rebuild, and what caching it is worth.

Then the build script itself, and the line that matters most: exiting with code 1
so a failure is visible to whatever is running it.

**2. Five steps, and past them** - each step and what it buys on its own, then
the three things good CI does beyond making a build: delivering it, stamping it,
and archiving the symbols.

**3. The risk, and the answer** - why this question measures seniority, the two
things that catch every team the first time (the licence and the keystore), and
where to start if there is no infrastructure at all.

The Library scan is capped at 30,000 files.
