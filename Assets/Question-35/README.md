# Question 35 - object pooling

Open `Assets/Question-35/Question-35.unity` and press Play.

**1. Two hundred bullets** - fired both ways, with real GameObjects and the
managed heap read before and after each run. The object counts and the byte
figures are measurements from this machine, and the panel says so, including that
a desktop editor flatters the naive version.

**2. When it is worth it** - what to pool and what not to, what it costs you, and
why a pool that starts empty gives you the exact hitch you built it to avoid.

**3. Four mistakes** - the state-reset one runs on a real object: turn the reset
off, press Take a few times, and watch the velocity lean, the lifetime shrink and
the pierce count go negative. Then double release, the subscription leak, and
what happens when the pool runs dry.
