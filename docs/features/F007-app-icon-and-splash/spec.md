# F007: app icon and splash screen

## What and why

The 2014 phone build had its own icon and splash screen. They live in the Windows Phone export (`Visual Studio/Projeto TCC/Deriva/` in the 2014 repo), not in the Unity project, so the import missed them and the port shows Unity's.

## In scope

- Launcher icon from `Assets/Tiles/tileMedium.png`.
- Splash screen from `ExtendedSplashScreenImage.jpg`.

## Out of scope

- The progress bar the 2014 splash drew while loading.
- New or redrawn artwork.

## Acceptance criteria

- The launcher shows the 2014 mark whole inside its icon shape.
- Starting the app shows the Deriva splash, then the game, with no Unity logo.

## Decisions

- The 336 px tile is enough: an adaptive icon shows it at 288 px, so nothing is enlarged.
- The splash artwork sits 92 px lower than in the 2014 file, which leaves it high: phones wider than 16:9 crop top and bottom, and the mark nearly touched the top edge. The strip uncovered at the top is mirrored background.
