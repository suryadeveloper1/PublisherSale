# Question 5 - Destroy, DestroyImmediate, SetActive and enabled

Open `Assets/Question-5/Question-5.unity` and press Play.

## Three sections

### 1. Four switches
A real GameObject with a real child and a real script. Each button applies one of
the four switches and the panel on the right reports what is still true - does it
exist, is it active, is the script enabled, is Update still running, is the child
still visible - plus a live lifecycle log of every OnEnable / OnDisable / OnDestroy.

### 2. Destroy runs late
Press **Run it**. The scene creates an object, asks `enemy == null`, calls
`Destroy`, and asks again on the same line. The answer is still **False**. Next
frame it is **True**, and the panel counts how many extra times the object's
Update ran after you killed it. That gap is where "the enemy I destroyed shot me"
comes from, and the `isDead` fix is next to it.

### 3. Why pooling wins
Two lanes firing at the same rate. The left one really calls Instantiate and
Destroy; the right one creates a handful of objects and flips SetActive forever.
Watch the two allocation counters diverge - one climbs without limit, the other
stops at about twenty. Same effect on screen.
