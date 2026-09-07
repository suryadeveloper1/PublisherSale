# Question 32 - how a UI click reaches a button

Open `Assets/Question-32/Question-32.unity` and press Play.

**1. The five links** - a real button with a counter, and four real ways to break
it: an invisible Image on top, a parent CanvasGroup with `blocksRaycasts` off,
`interactable` off, and `raycastTarget` off. Three of the four leave the button
looking completely normal.

**2. The checklist, in order** - seven checks ranked by how often each one turns
out to be the answer, with why each sits where it does.

**3. What is under the pointer** - the same raycast the EventSystem runs,
executed live against this scene. Move the mouse around and watch the list of
what the raycaster found, topmost first. The panel also explains how to do this
with no script at all, from the EventSystem's own Inspector.
