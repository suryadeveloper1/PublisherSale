# Question 30 - Canvas rebuild

Open `Assets/Question-30/Question-30.unity` and press Play.

**1. The unit is the canvas** - 192 elements on screen. Press the score button and
watch which squares light up: with one canvas it is all of them. Drag the canvas
count and press it again. The UI has not changed at all - only where the
boundaries are.

**2. Two rebuilds, not one** - layout against graphic, which one is expensive, and
the table of which change causes which. Includes the two Profiler names worth
recognising: `Canvas.SendWillRenderCanvases` and `Canvas.BuildBatch`.

**3. Five fixes, one trap** - split the canvas, delete layout groups, Raycast
Target off, CanvasGroup instead of SetActive, write text only on change - plus why
a health-bar canvas per enemy is fifty canvases.
