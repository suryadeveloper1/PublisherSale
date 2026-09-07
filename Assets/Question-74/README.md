# Question 74 - client, server and authority

Open `Assets/Question-74/Question-74.unity` and press Play.

**1. Who has the truth** - dedicated server, host and peer-to-peer side by side
with what each buys and what each costs, then which model suits which kind of
game.

**2. The words, and the code** - NetworkObject, IsOwner, IsServer, ServerRpc,
ClientRpc, NetworkVariable and Spawn, then the fifteen lines that contain the
whole idea.

**3. The server decides** - switch the three conditions (ammunition, range,
whether an enemy was actually there) and watch the same client claim be accepted
or rejected. The claim never changes, which is the point: a client has no way to
assert a result.

This scene models the validation rather than running a network - there is no
transport here, only the decision that a server would make.
