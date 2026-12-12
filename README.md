# SaS1SkipIntro

Note: AI was used for writing some of the code in this mod

Skips the SKA logo, ESRB notice, save warning and title logo animation in Salt and Sanctuary, and
opens the Press Start menu directly. It can also skip the intro animation when returning to the
main menu from in-game.

This mod is part of the Salt and Sacrifice mod port for Salt and Sanctuary. It requires
[SaltedBepInEx](https://github.com/xamionex/SaltedBepInEx).

## Settings

- Skip Intro: skip the startup screens and logo animation. Default on. Takes effect on the next
  launch.
- Skip Main Menu Intro: skip the intro animation when returning to the main menu from in-game.
  Default on. Takes effect immediately.

Settings live in Mod Options under the SkipIntro tab, or in
`BepInEx/config/amione.SaS1SkipIntro.cfg`.

## Install

1. Install SaltedBepInEx and check that the game starts through `run_bepinex.sh`.
2. Copy `amione.SaS1SkipIntro.dll` into `BepInEx/plugins/SaS1SkipIntro/`.
3. Start the game.

## Build

The `lib/` folder must contain the game and BepInEx assemblies and is ignored by git.

    mkdir -p lib
    GAME="/path/to/Salt and Sanctuary"
    cp "$GAME/Salt.exe" "$GAME/FNA.dll" "$GAME/Steamworks.NET.dll" lib/
    cp "$GAME/BepInEx/core/"*.dll lib/
    cp ../SaS1ModOptions/SaS1ModOptions/plugins/amione.SaS1ModOptions.dll lib/
    dotnet build -c Release

The release is written to `SaS1SkipIntro.zip`.
