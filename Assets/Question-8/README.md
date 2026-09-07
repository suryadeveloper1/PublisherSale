# Question 8 - [SerializeField] private versus public

Open `Assets/Question-8/Question-8.unity` and press Play.

## Three sections

### 1. Who can change it
Two identical-looking Inspector rows. Under the public one, three other scripts
each have a button that writes to the field - and they all work, with a log of who
did it. Under the private one the same buttons produce a compile error instead.
That error is the feature.

### 2. Inspector attributes
A working mock Inspector: a real draggable `[Range]` slider, a `[Tooltip]` you can
hover, `[Header]` groups and a `[TextArea]`. The code that produced it sits beside
it, and none of it needs a public field.

### 3. The default trap
`private float speed = 5f` in the code, `speed: 12` in the prefab file. The big
number shows what actually runs. Change the code default - nothing moves. Revert
the prefab field and suddenly the code default applies again.

This is the answer to "I changed it in the script and it still uses the old value".
