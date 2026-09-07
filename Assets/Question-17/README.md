# Question 17 - Four ways to move a Rigidbody

Open `Assets/Question-17/Question-17.unity` and press Play.

**1. Four movers** - the same wall, four ways of arriving at it. Only
`transform.position` goes through, because it is the only one that never tells
physics anything.

**2. The velocity trap** - two players walking left and right. The one that
writes `new Vector3(x, 0, z)` every frame cannot fall, and nothing in the
Inspector looks wrong.

**3. Interpolate** - the same movement drawn two ways, plus the case for a
CharacterController instead.
