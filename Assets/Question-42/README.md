# Question 42 - interface or abstract class

Open `Assets/Question-42/Question-42.unity` and press Play.

**1. One bullet, four targets** - an enemy, an explosive barrel, a window and a
rock, all real objects. Press Shoot and one line - a real
`TryGetComponent<IDamageable>` - reaches three of them and correctly ignores the
fourth. Each reacts in its own way, and the bullet never learns what it hit.

**2. Is-a, or can-do** - the relationship question rather than the syntax one,
and why a real project usually ends up with both: an abstract `Enemy` that
implements `IDamageable`.

**3. The Unity catch** - Unity cannot serialize an interface field, and the three
ways round it. This is the detail that separates having used interfaces from
having read about them.
