# Question 13 - Static, kinematic and dynamic

Open `Assets/Question-13/Question-13.unity` and press Play.

**1. Three setups** - the same ball dropped on three boxes. Only the dynamic one
falls or gets pushed. The static and kinematic ones look identical here, which is
the point: they differ everywhere else.

**2. The static tree** - toggle the moving platform between "Collider only" and
"Kinematic Rigidbody" and watch the rebuild counter. Fifty a second, or zero.
Same movement on screen.

**3. MovePosition** - the pale blocks are what physics believes, step by step.
`transform.position` leaves gaps nobody checks; `MovePosition` sweeps the band
between them.
