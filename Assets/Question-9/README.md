# Question 9 - ScriptableObject

Open `Assets/Question-9/Question-9.unity` and press Play.

## Three sections

### 1. One copy, or thirty
Left: three Goblin prefabs, each holding its own damage number. Each one needs
its own button press, and the counter reminds you there are 27 more you have not
touched. Right: the same three reading one `GoblinStats.asset` - one press and
every enemy in the project is updated.

The "files you had to open" counter is the whole argument.

### 2. Data, and behaviour
A ScriptableObject can hold more than numbers. Three attack assets sit in the
Enemy's Attack Behaviour slot; click a different one and the enemy attacks
completely differently - melee lunge, fireball, or a charge across the arena.
Lines of code changed: 0.

The MonoBehaviour vs ScriptableObject table is underneath.

### 3. Uses and the trap
The three places it genuinely earns its keep, then the trap: flip between
**In the Editor** and **In a build**, change the value at runtime, and relaunch.
In the editor it sticks (Unity wrote it into the asset). In a build it is gone,
because assets are read-only there. Config, never save data.
