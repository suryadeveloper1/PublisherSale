# Question 36 - GetComponent, Find and what they cost

Open `Assets/Question-36/Question-36.unity` and press Play.

**1. Time them yourself** - six ways to reach the same component, benchmarked with
a `Stopwatch` on this machine. A cached field, `TryGetComponent`, `GetComponent`,
`GetComponentInChildren`, `GameObject.Find` and `FindAnyObjectByType`. The panel
reports the ratios and says plainly that a desktop editor flatters all of them.

**2. Scope decides the price** - what each call actually searches, and the two
versions of the same Update side by side.

**3. Three better routes** - drag it in the Inspector, cache it in Awake, or turn
the arrow around so objects register themselves. The third is written out in
full, including the OnEnable/OnDisable pair it depends on.
