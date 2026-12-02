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
- The 2014 splash file is used untouched. Its logo sits high (109 px above, 293 below), so a sprite rect shows only the top 896 of 1080 rows.
- No Android static splash image: it ignores the sprite rect, so it showed the logo off center. The splash background color shows instead.
