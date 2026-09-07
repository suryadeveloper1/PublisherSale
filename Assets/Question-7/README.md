# Question 7 - Prefab overrides, nested prefabs and variants

Open `Assets/Question-7/Question-7.unity` and press Play.

## Three sections

### 1. Overrides
Three live columns: base prefab, variant, scene instance. Click any cell in the
middle or right column to override it or hand it back to its parent.

Then press **Change base speed**. Speed moves in all three columns; health does
not, because health is an override and stopped listening a long time ago. The
panel on the right lists which fields still follow the base and which are frozen.

### 2. Nested prefabs
A Weapon prefab used inside an Enemy prefab, used in a scene. Edit the weapon
asset and watch it flow through - unless somebody overrode it on the way. This is
why Unity asks which prefab to apply a change to.

### 3. Variant or not
One question decides it: should the new thing keep receiving future changes to the
base? Yes means variant. No means a separate prefab.
