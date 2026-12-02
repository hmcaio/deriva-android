# F004: plan

Spec: [spec.md](spec.md). Depends on F001-F003; needs F005's first build to measure on the phone.

## Tasks

1. Set `Application.targetFrameRate = 45` in one place (2014 set it in `GameMaster` and `PlayerControl`). On a 60 Hz screen Android renders this target at 60, so the 45 fps criterion needs a decision first.
2. Apply the 2014 physics settings from the spec.
3. Check what the upgrade changed: Rigidbody damping, `ConstantForce`, the Nave's physics material, collision detection mode. `Dorito` and `FractalBig` have non-convex mesh colliders on moving bodies, which Unity 6 rejects with an error.
4. Measure on the phone with the Profiler (development build) before changing anything. `Scene1` has about 810 mesh colliders, 845 renderers and 72 rigidbodies.
5. Fix what the measurement shows, cheapest first: static flags and SRP Batcher, then colliders, then lights and particles. Use the `fix-3d-physics-collisions` skill for collision faults.

## Verification

Profiler capture on `Scene1` with frame times recorded here; a full flight from start to Portal without passing through walls.
