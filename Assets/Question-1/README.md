# Question 1 - Awake, OnEnable and Start

Open `Assets/Question-1/Question-1.unity` and press Play.

**1. The four phases** - press *Load the three objects* and read the table. Three
real GameObjects are activated together and every callback stamps its own
sequence number, so the order shown is the one Unity actually used: three
Awakes, then three OnEnables, then three Starts.

**2. Mine, and theirs** - the same singleton is asked for twice, once from Awake
and once from Start. The reader object is created before the manager, so Awake
usually comes back `null` while Start always finds it. Press it a few times: the
Awake answer is allowed to change, and that is the whole argument.

**3. Pairs, and Instantiate** - three subscribe/unsubscribe pairings on one real
event. Cycle the objects off and on, fire the event, and read how many times each
one was called: the matched pair says 1, `OnEnable + OnDestroy` climbs, and
`Awake + OnDisable` goes silent.
