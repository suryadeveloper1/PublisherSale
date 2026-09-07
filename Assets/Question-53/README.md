# Question 53 - coroutine, async/await and Awaitable

Open `Assets/Question-53/Question-53.unity` and press Play.

**1. Destroy it halfway** - the same two-second wait, started three ways on one
real object. Press *Start all three*, then destroy the object before the two
seconds are up. The coroutine simply stops. The plain async method resumes anyway,
on an object that no longer exists. The one holding `destroyCancellationToken`
cancels cleanly.

**2. Which one, when** - six differences, and the choice framed as what the work
belongs to.

**3. The hidden allocation** - `new WaitForSeconds` inside a loop, measured
against one instance reused, plus three small habits: `yield return null` is free,
do not start a coroutine by name, and keep the handle if you want to stop it.
