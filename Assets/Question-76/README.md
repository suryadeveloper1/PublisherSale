# Question 76 - interpolation and lag compensation

Open `Assets/Question-76/Question-76.unity` and press Play.

**1. Aiming at the past** - a target moves, the server sends snapshots at 20 Hz,
and the client renders it from a real interpolation buffer a fixed delay behind.
The shooter aims perfectly at what they can see, twice a second. The server then
resolves each shot twice: once against where the target is now, and once after
rewinding its position history by half a round trip plus the interpolation delay.
Both hit counts are shown, so raising the latency separates them in front of you.

The wire is simulated - snapshots wait in a queue - but the interpolation buffer,
the position history and the rewind are real code.

**2. The rewind, and its price** - what the server actually does when a shot
arrives, why the rewind is clamped at 250 ms, the two rules for interpolation,
and why tick rate is a bill rather than a quality setting.

**3. Jitter, and the answer** - why other players stutter without interpolation,
why extrapolation is a patch rather than a strategy, and what the interviewer is
actually listening for.
