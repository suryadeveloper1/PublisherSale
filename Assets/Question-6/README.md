# Question 6 - Coroutines

Open `Assets/Question-6/Question-6.unity` and press Play.

## Three sections

### 1. Not a thread
The strip shows the real length of the last 70 frames; frames where the coroutine
did a step are amber. Run the light version - the steps spread across frames and
nothing changes. Run the heavy version and those exact frames get tall.

Both thread ids on screen are read live, from Update and from inside the
coroutine. They are the same number. That is the whole answer to "is it a thread".

### 2. Three silent deaths
Three live progress bars, each a real coroutine on its own GameObject.

1. **SetActive(false)** - the bar stops. Re-enable the object and it stays stopped.
2. **Destroy** - the coroutine goes with the object.
3. **timeScale = 0** - WaitForSeconds counts game time, so it stalls. Not dead,
   stuck: put timeScale back and it carries on.

The manager pattern that avoids all three is underneath.

### 3. yield reference
The yield forms worth knowing, plus a live race between `WaitForSeconds` and
`WaitForSecondsRealtime`. Press pause and one freezes while the other keeps going.
