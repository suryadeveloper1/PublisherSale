# Question 3 - Composition, not inheritance

Open `Assets/Question-3/Question-3.unity` and press Play.

The scene holds only a camera and one component (`Q3Lab`). The whole interface is
built from code at runtime.

---

## Three sections

### 1. Build an enemy

The centre column is a palette of components. Click them on and off and the
GameObject on the left rebuilds itself, while the arena on the right shows what
it can actually do.

- **Health** drains, and the enemy dies at zero
- **Walk** moves it left and right, **Fly** bobs it up and down
- **Shooter** fires every 0.65 s
- **Shield** halves the damage Health takes
- **Loot** drops a coin - but only when it dies, so only if Health is attached

That last point is the one worth pausing on: Shield and Loot do nothing on their
own. Small components cooperate through the object they share, without knowing
about each other and without a common base class.

The counter at the bottom right never moves off **0 new classes written**.

### 2. A tree, or a box

The inheritance tree next to the composition box, plus the table underneath
showing the same four enemies built both ways.

The tree dead-ends at `FlyingShootingEnemy` because C# gives a class exactly one
parent. The box just takes another piece.

### 3. Transform

The purple parent square moves and rotates. Nothing ever touches the two
children - they follow because they are children of its Transform.

Press **Detach child B** and it stops following instantly. The readout shows
child A's `localPosition` (never changes) next to its world position (changes
every frame).

---

## Recording notes

Start on section 1 with only Health + Walk attached. Add Fly. Add Shooter. Add
Loot and wait for the enemy to die so the coin drops. Then remove Health and
point out that Loot and Shield went quiet.

Move to section 2 and ask the viewer where a flying, shooting enemy goes in the
tree. Let the silence do the work.

Finish on section 3 with Detach.

## The scripts

| File | Role |
|---|---|
| `Q3Lab.cs` | Lists the three sections. Everything else comes from `LabScene`. |
| `Q3BuilderPanel.cs` | The component palette and the live preview. |
| `Q3TreeVsBoxPanel.cs` | The two diagrams and the comparison table. |
| `Q3TransformPanel.cs` | Parent-child demo and the three definitions. |
