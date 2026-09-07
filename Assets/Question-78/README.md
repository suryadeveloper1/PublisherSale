# Question 78 - cheating and validation

Open `Assets/Question-78/Question-78.unity` and press Play.

**1. Stop the teleport** - the movement check, running. A client moves itself at
whatever multiple of the allowed speed the slider says, and the server accepts a
claim only if the distance was possible in one tick, with fifteen per cent of
slack. Push the multiplier past that and every move is refused and corrected; the
Teleport button is refused the same way by the same check.

**2. Read it as a lie** - the one rule, the three questions at the top of every
ServerRpc, and the pickup method where the only thing the client is allowed to
send is an id.

**3. What is not security** - obfuscation and encrypted local saves, why reject
beats kick, and the answer that sorts the four cheats into completely, largely
and not at all.

The check is real code and the counters are real; the client and server here are
two objects in one process rather than two machines.
