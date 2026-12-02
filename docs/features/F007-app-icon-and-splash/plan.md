# F007: plan

Spec: [spec.md](spec.md). Depends on F005 (build).

## Tasks

1. Add the sources under `Assets/Branding`. Adaptive background (432 px): the tile at 288 px in the middle, its vertical gradient continued to the edges. Adaptive foreground: transparent.
2. Player Settings: default icon (the tile), Android adaptive icon, splash image without the Unity logo.

The engine splash needs a logo entry to get screen time: a transparent one holds it for 2 seconds. Android's static image covers the load before it.

## Verification

On the phone, with a release build: the icon in the launcher, then a cold start.
