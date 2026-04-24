# AirSim Integration Status

This project now includes the official Unity-side AirSim assets and demo scenes:

- `Assets/AirSimAssets`
- `Assets/Scenes/SimModeSelector.unity`
- `Assets/Scenes/DroneDemo.unity`
- `Assets/Plugins/AirsimWrapper.dll`

Project-side integration files added for this project:

- `Assets/Scripts/AirSim/AirSimIntegrationConfig.cs`
- `Assets/Scripts/AirSim/AirSimBootstrapGuard.cs`
- `settings.json`

## Current status

The native AirSim Unity wrapper has been built and copied into the project:

- `Assets/Plugins/AirsimWrapper.dll`

Build prerequisites were installed on this machine during integration:

- Visual Studio 2022 Build Tools
- MSBuild
- CMake

The official AirSim repository used for the build is located here:

- `E:\biyesheji\Project\_external\AirSimRepo3`

## What is already done

- Official AirSim Unity assets imported from the Microsoft AirSim repository.
- `settings.json` added at project root with `SimMode = Multirotor`.
- Guard object added to `SimModeSelector` and `DroneDemo` so play mode stops early with a clear error if the native wrapper is missing.
- `AirsimWrapper.dll` built from the official Unity AirLib wrapper solution and copied into `Assets/Plugins/`.
- `InitializeAirSim.cs` updated to load the imported `DroneDemo` scene by project scene name.

## What may still need follow-up

1. Re-run a final in-editor Play test for `SimModeSelector` and `DroneDemo`.
2. If you want these scenes available in a standalone build, add them to Build Settings.

## Official references

- AirSim Unity setup: https://microsoft.github.io/AirSim/Unity/
- Custom Unity environment: https://microsoft.github.io/AirSim/custom_unity_environments/
- AirSim repository: https://github.com/microsoft/AirSim
