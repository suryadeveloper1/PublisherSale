# Question 12 - Unity serialization

Open `Assets/Question-12/Question-12.unity` and press Play.

## Three sections

### 1. What gets saved
Twelve field declarations on one script, each marked + or -, next to a mock
Inspector that only lists the ones that survive. Click the second row to add or
remove `[SerializeField]` on `private int shots` and watch it appear and vanish
from the Inspector.

The two-column summary of what is saved and what is silently skipped sits
underneath.

### 2. The Dictionary
A real `Dictionary` and two real `List`s. Add entries, then press
**Reload** without saving first - the entries are gone. Do it again with
**Save (OnBeforeSerialize)** in between and they all come back.

That is exactly what happens to a plain Dictionary field, and the
`ISerializationCallbackReceiver` code that fixes it is beside it.

### 3. Your own types
Why `[System.Serializable]` decides whether your class appears at all, and the
two ways to get an interface into the Inspector.
