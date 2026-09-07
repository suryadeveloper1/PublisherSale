# Question 38 - Resources, AssetBundles and Addressables

Open `Assets/Question-38/Question-38.unity` and press Play.

**1. Four ways in** - the one sentence that decides the whole question, and what
each of the four routes is actually for.

**2. Why Resources hurts** - drag the asset count, how many are really used, and
the average size, and read what ships against what is wasted. This one is a
model rather than a measurement, and the panel says so on the card.

**3. Addressables, and Release** - load, use, release, and the reference counting
underneath. The missing `Release` is the most common mistake with this system and
it never produces an error - just a game that gets heavier the longer it runs.
