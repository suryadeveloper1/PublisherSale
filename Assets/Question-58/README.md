# Question 58 - editor tools and validation

Open `Assets/Question-58/Question-58.unity` and press Play.

**1. Validation, running** - a real `Q58EnemyConfig` component with `[Range]`,
`[Min]`, `[Tooltip]` and an `OnValidate`. Move the sliders and the warnings that
appear are produced by the same method its `OnValidate` calls. None of them is a
crash - they are all configurations that compile fine and produce a wrong enemy.

**2. Cheapest tool first** - the four tools in the order they are worth reaching
for, and the two things not to do inside `OnValidate`.

**3. Custom editors, gizmos** - the custom editor, why `Undo.RecordObject` and
`EditorUtility.SetDirty` are not optional, and two attributes that are forgotten
far too often.
