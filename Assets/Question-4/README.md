# Question 4 - `new`, Destroy, and the fake null

Open `Assets/Question-4/Question-4.unity` and press Play.

The scene holds only a camera and one component (`Q4Lab`).

---

## Three sections

### 1. Two halves

Every MonoBehaviour is really two objects: a C# object the garbage collector
owns, and a native C++ object that `Destroy` owns, joined by a pointer.

The four buttons do the real thing:

| Button | What happens |
|---|---|
| `new Enemy()` | Only the left box lights up. Unity logs an error in the Console - show it. |
| `AddComponent<Enemy>()` | Both boxes light up and the wire joins them. An "Enemy" object appears in the Hierarchy. |
| `Destroy(enemy)` | The right box dies and the wire snaps. The left box is untouched. |
| `Reset` | Back to nothing. |

### 2. Fake null

This section runs against a real Unity object and prints Unity's own answers -
nothing in the table is hard-coded.

Create the object: all four checks agree it is alive. That agreement is exactly
why this bug survives testing.

Destroy it, and they stop agreeing:

| Check | Result | |
|---|---|---|
| `enemy == null` | **True** | the only one that asked Unity |
| `enemy is null` | False | pure C#, skips the overload |
| `ReferenceEquals(enemy, null)` | False | same trap |
| `enemy?.name` | **MissingReferenceException** | skips the overload, then touches the dead half |

The exception is caught and displayed, so the scene keeps running.

### 3. The rules

Which null checks can be trusted, what to write instead of `new`, and the
interview answer.

---

## Recording notes

Section 1, press `new Enemy()` first and open the Console. Unity's own error
message is the best possible opening line.

Section 2, create the object and read all four rows out loud while they agree.
Then press Destroy and read them again. That contrast is the whole video.

## The scripts

| File | Role |
|---|---|
| `Q4Lab.cs` | Lists the three sections. |
| `Q4HalvesPanel.cs` | The diagram and the four buttons. |
| `Q4FakeNullPanel.cs` | The live checks, including the one that throws. |
| `Q4RulesPanel.cs` | Operator table, alternatives to `new`, interview answer. |
| `Q4Probe.cs` | An empty MonoBehaviour, used as the object under test. |
