# Echo Fist
A mixed-reality fantasy RPG where physical gestures unleash enchanted items, goblins guard loot, and bosses learn your fighting style. A PICO Space Program project.

## Development

Open `EchoFist/` as the Unity project. On Windows, double-click `Open-EchoFist.cmd` to start directly in Android mode. Sign in to Unity Hub and activate a license before the first launch.

- Unity 6000.3.31f1 with Android Build Support, OpenJDK 17, Android SDK 36 and NDK r27c
- PICO OpenXR template with URP, Input System and XR Hands
- Android ARM64, application ID `com.farukicen.echofist`

The first import needs Git and internet access for Unity Package Manager. Open `Assets/Scenes/SampleScene.unity` for the template scene. Save local APKs in `Builds/`.

## Runic Gauntlet prototype

Add `GauntletInput` to a scene object, choose a controller and connect its On Cast event to a spell effect. The component measures controller reach relative to the headset. A 16 cm advance within 250 ms triggers one event. Retract at least 10 cm before the next cast. The cooldown is 600 ms. These initial thresholds need testing on hardware.

Run `pwsh -File Tests/Gauntlet.ps1` to check motion detection and cooldown behavior without a headset.
