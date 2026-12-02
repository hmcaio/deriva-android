# Deriva

A contemplative, audio-reactive 3D flight game. The player drifts through a surreal world while the music colors it. There is no score, no lives and no losing: the experience is the point.

## Language

### Player

**Nave**:
The ship the player flies. Portuguese for "ship".
_Avoid_: Ship, player ship, player

**Free flight**:
The Nave state where the player steers it by dragging a finger.
_Avoid_: Free mode

**Sightseeing**:
The mobile-only Nave state after the finger lifts: the Nave stops thrusting and is steered by tilting the device.
_Avoid_: Tilt mode

**Auto-pilot**:
The Nave flying itself to a destination, with no player input. Used to pull the Nave back toward the world when it leaves every Area, and to carry it into a Portal.
_Avoid_: Autopilot, auto-fly

**Tutorial circle**:
The pulsing translucent circle at the bottom right that invites the first touch. In the start scene the Nave thrusts only while it is held. It disappears the first time the player is freed.
_Avoid_: Touch tutorial, tut

### World

**Stage**:
A playable level. Deriva has one, `Scene1`, plus a start scene (`Scene0`) and a loading scene.
_Avoid_: Level (in prose; the code and scene names still say level)

**Track**:
The opening rock corridor that guides the Nave straight ahead at the start of the Stage. It is destroyed when the Nave crosses the first Activator.
_Avoid_: Tunnel, corridor

**Activator**:
An invisible trigger that makes a Stage event happen when the Nave touches it. The first one frees the player and destroys the Track. A second one destroys the Second Track.
_Avoid_: Trigger (too generic)

**Second Track**:
A later set of arches and rocks removed by the second Activator.
_Avoid_: Track 2

**Area**:
An invisible zone that defines where the playable world is. The Nave and Fractals count themselves in and out of Areas.
_Avoid_: Zone, area trigger

**Scenery**:
Static decor with no behavior: Temples, Towers, Caves, Rocks, Arcos and Doritos.
_Avoid_: Props, background

**Arco**:
An arch in the Scenery. Portuguese for "arch".

**Portal**:
The huge ring of stone that marks the exit of the Stage. Flying into its portal trigger ends the Stage.
_Avoid_: Stage end trigger, sinalizador

**Play Portal**:
The portal in the start scene that the player flies into to begin the game. It is a different thing from the Portal.
_Avoid_: Start portal

**Eletrosfera**:
A sculpture of nested rings that spin on different axes. Part of the Track when placed there, otherwise Scenery. Portuguese for "electrosphere".
_Avoid_: RingStructure (a prefab name)

**Parafuso**:
A decorative helix that spins slowly. Part of the Track. Portuguese for "screw".
_Avoid_: Screw

### Creatures and pickups

**Fractal**:
A small glowing creature that drifts through the Stage. It changes color and brightness with the music and respawns when it leaves the Areas.
_Avoid_: Particle, firefly

**Big Fractal**:
A large, static, glowing decoration in the Scenery that pulses with the music. It is a different thing from a Fractal and shows no Flock behavior.
_Avoid_: FractalBig (code name)

**Flock**:
The Fractals swarming along the Flock path toward the Portal, a few seconds into the Stage. It guides the player toward the exit.
_Avoid_: Swarm

**Flock path**:
The chain of waypoints, each leading to the next, that the Flock follows.
_Avoid_: Flock nodes, route

**Boost**:
A pickup that gives the Nave a short, strong burst of speed and a visible trail, then bursts into fragments.
_Avoid_: Speed pickup, power-up

### Sound and screens

**Sound reaction**:
Color and light changing with the music being played: Fractals and Big Fractals follow a frequency band of the track, each with its own color range.
_Avoid_: Visualizer, beat detection

**Stage music**:
The two tracks of the Stage: a "beginning" track, then a looping "middle" track. The start scene has its own menu track.

**Loading cubes**:
The loading screen: nine cubes that change color one by one as the Stage loads.
_Avoid_: Loading screen, spinner

**Screenshot menu**:
The panel pulled down by a short downward swipe from the top of the screen, with a camera button that captures the game view. It hides itself after a few seconds.
_Avoid_: SS menu

## Naming rules

- New docs and code say Stage, not level. Existing scene and constant names (`Scene1`, `LEVEL_1`) may stay until touched.
- The 2014 project names the exit trigger three ways (portal trigger, stage end trigger, sinalizador). Use Portal.
- The 2014 code says "player" for the ship. Use Nave.
