# Question 10 - Scene loading

Open `Assets/Question-10/Question-10.unity` and press Play.

## Three sections

### 1. Single or Additive
A model of the scene stack, plus a real counter running on the Bootstrap
manager. Load additively and the counter keeps going. Load Single and it stops
dead - because the object running it was destroyed along with everything else.

That is the exact moment people reach for DontDestroyOnLoad, and the exact moment
a Bootstrap scene would have made it unnecessary.

### 2. The loading bar
Two bars fed by the same operation. The red one is bound straight to
`op.progress` and parks at 90% forever. The green one divides by 0.9 and smooths
with MoveTowards, so it fills honestly and finishes.

The raw readout under them shows `op.progress`, `allowSceneActivation` and
`isDone` changing live. The operation is a stand-in, but it stops at 0.9 exactly
like the real one.

### 3. Additive rules
What changes once more than one scene is loaded - unloading, which scene new
objects land in, lighting, finding objects - plus why "async" does not mean a
background thread, and why memory does not drop when you expect it to.
