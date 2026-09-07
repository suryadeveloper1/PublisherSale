# Question 26 - Z-fighting and the camera planes

Open `Assets/Question-26/Question-26.unity` and press Play.

**1. Where the precision goes** - drag the near and far planes and read the
smallest gap the depth buffer can still resolve at 10, 50, 100 or 500 metres.
The two moves are computed side by side: raising near to 0.3 against halving the
far plane. The reversed-Z caveat is stated on the panel rather than hidden.

**2. Fixing the flicker** - what Z-fighting actually is, how to recognise it in
one look, and the four fixes ranked by what each is worth.

**3. Three more camera settings** - culling mask, projection and occlusion
culling, plus a live read of this scene's own camera and its far/near ratio.
