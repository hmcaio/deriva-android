# F004: plan

Spec: [spec.md](spec.md). Depends on F001-F003; needs F005's first build to measure on the phone.

## Tasks

1. Check what else runs per frame and therefore changed with the move to 60 fps. The Nave's turns are scaled; the Fractal flocking force moved to the physics step.
2. Apply the 2014 physics settings from the spec.
3. Check what the upgrade changed: Rigidbody damping, `ConstantForce`, the Nave's physics material, collision detection mode. `Dorito` and `FractalBig` have non-convex mesh colliders on moving bodies, which Unity 6 rejects with an error.
4. Measure on the phone with the Profiler (development build) before changing anything. `Scene1` has about 810 mesh colliders, 845 renderers and 72 rigidbodies.
5. Fix what the measurement shows, cheapest first: static flags and SRP Batcher, then colliders, then lights and particles. Use the `fix-3d-physics-collisions` skill for collision faults.

## Verification

Profiler capture on `Scene1` with frame times recorded here; a full flight from start to Portal without passing through walls.

## Results

Development build on Android 11, 2026-12-02, 15 minutes on `Scene1`, from `ProfilerRecorder` and `FrameTimingManager` in 2 s windows:

| Measure | Median | 95th percentile | Highest |
|---|---|---|---|
| CPU main thread, ms | 9.3 | 9.9 | 10.3 |
| GPU, ms | 6.3 | 8.8 | 12.3 |
| Physics, ms | 2.2 | 2.8 | 3.1 |
| Draw calls | 65 | 120 | 188 |
| Memory, MB | 184 | 184 | 184 |

59.8 fps median; 13 of 54,477 frames took over 20 ms, none over 34 ms. Nothing to optimize, so task 5 changes nothing.
