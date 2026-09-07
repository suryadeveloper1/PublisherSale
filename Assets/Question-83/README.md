# Question 83 - stats, modifiers and stat drift

Open `Assets/Question-83/Question-83.unity` and press Play.

**1. Watch it drift** - two real implementations, side by side, receiving the
same events. The left one keeps a modifier list and rebuilds the value from the
base; the right one adds and subtracts on a single number. Equip the sword, drink
the potion (it really expires after ten seconds), apply the curse.

Then press `Lose the next removal` and take something off. The right-hand number
is wrong from that moment on, and stays wrong. The left one cannot be, because
nothing in it subtracts.

The modifier list also shows how many times the value was read against how many
times it was actually recalculated - which is what the dirty flag is worth.

**2. The list, and the order** - the implementation, and the two decisions
inside it: fixing the order, and keeping the source on every entry.

**3. Cache it, and where data lives** - the dirty flag, ScriptableObject item
data, and why storing only an id in the save file matters after launch.
