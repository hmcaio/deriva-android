# F004: physics and performance

## What and why

The game moves as in 2014 and holds its frame rate on the author's phone.

## In scope

- Physics feel of the Nave, Fractals, Boosts and Track.
- Frame rate and memory on the phone.

## Out of scope

- Retuning gameplay. New optimizations the measurements do not call for.

## Acceptance criteria

- Locked at 60 fps. 2014 locked to 45 and applied some forces and turns per frame, so those keep their 45 fps strength.
- Holds it on `Scene1` through a 5 minute session.
- 2014 physics settings: fixed timestep 0.02, maximum timestep 0.333, gravity -9.81, 6 solver iterations, maximum angular speed 7 (Unity 6 defaults to 50).
- No physics warnings in the log, such as non-convex mesh colliders on moving bodies. G8 is accepted.

## Decisions

- `Dorito` and `FractalBig` are kinematic and spun by `ObstacleSpin`: they need their exact concave shape, and a convex hull would close the hole. Their spin rates are derived from the 2014 torque, damping and mesh inertia; there is no 2014 recording to compare (G4).
