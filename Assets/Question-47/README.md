# Question 47 - audio setup

Open `Assets/Question-47/Question-47.unity` and press Play.

**1. Mixer, and the slider** - the three-group structure, and the conversion
nobody gets right first time. Drag the settings slider and compare the correct
`Mathf.Log10(v) * 20` against passing the value straight in - which does almost
nothing until the last few percent. Slide it to zero to meet the crash.

**2. 3D sound** - Spatial Blend at 0 is the single most common 3D audio bug. Then
the two rolloff curves compared at a distance you choose.

**3. Import settings** - the four settings and what each trades, with the memory
arithmetic on sliders. Set a three-minute clip to Decompress On Load and watch
what it costs.
