# Question 69 - particles, and what makes them expensive

Open `Assets/Question-69/Question-69.unity` and press Play.

**1. Count is the small reason** - a real ParticleSystem is created in the scene
and driven by the sliders. The live particle count is read off the system; the
total quad area is that count times the square of the particle size, which is the
number that actually decides the cost. Press `50 big particles` and then
`500 small particles` and compare.

**2. Shuriken or VFX Graph** - where each one runs, how many particles it holds,
how easily gameplay can talk to it, and where it runs at all. Then the two
mistakes that hide well: Play On Awake left on, and a separate material per
effect.

**3. Say it, then show it** - the sentence that changes the room, where each
symptom shows up in the Profiler, and why transparent geometry is the worst case
for a tile-based mobile GPU.

The frame millisecond figure on the first tab is measured, but a desktop GPU will
shrug at all of it - on a phone the same change is the frame rate.
