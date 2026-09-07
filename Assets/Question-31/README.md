# Question 31 - anchors, pivot and Canvas Scaler

Open `Assets/Question-31/Question-31.unity` and press Play.

**1. Anchors, for real** - a real screen rectangle whose shape changes between a
monitor, a phone, a tablet and an ultrawide, with real anchors on the elements
inside it. Unity's own layout does the reflowing, so the stretch bar grows, the
corner button stays put, and the two centre-anchored boxes walk off the edge.

**2. Canvas Scaler** - Unity's actual scale-factor formula, run live against real
device resolutions. Drag the match slider and read what the canvas behaves as if
it were. The panel also shows what match 0 and match 1 would each give, so the
trade-off is visible rather than folklore.

**3. Safe area, and two habits** - the SafeAreaFitter script, a live read of this
machine's own `Screen.safeArea`, and the two habits behind most of the rest.
