# Question 56 - seeds and determinism

Open `Assets/Question-56/Question-56.unity` and press Play.

**1. Same seed, same level** - real `UnityEngine.Random`. Generate twice with the
same seed and the sequences match exactly. Then turn on *another system calls
Random once* and generate again: one unrelated call moved the shared generator on
by one, and every number after it shifted.

**2. One generator each** - the same test with a private `System.Random`. This
time the interference reseeds the global generator entirely, and the sequence does
not move at all.

**3. Why physics is not** - floating point, frame rate and threading, none of
which can be switched off - and the two honest ways replays and multiplayer are
actually built.
