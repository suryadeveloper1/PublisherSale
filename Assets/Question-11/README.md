# Question 11 - DontDestroyOnLoad

Open `Assets/Question-11/Question-11.unity` and press Play.

## Three sections

### 1. The duplicate
Pick **No guard**, then press "Load the next scene" a few times. The instance
count climbs: 1, 2, 3. The Awake guard is real code - switch it on, start over,
and the number never leaves 1 no matter how many times you press.

The `return` inside the guard is called out, because leaving it off is the
version most people write.

### 2. Two more bugs
**The broken reference** runs for real: the manager grabs the player, the scene
changes, the manager uses it - and the `MissingReferenceException` on screen is
the one Unity actually threw. The fix is to turn the arrow round.

**The whole family** shows what happens when you call it on a child: Unity moves
the topmost parent, so your entire Canvas comes along for the ride.

### 3. The better road
The Bootstrap scene, and why it makes the duplicate bug impossible rather than
merely fixed.
