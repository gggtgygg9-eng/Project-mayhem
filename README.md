# PROJECT MAYHEM

A Gorilla Tag-inspired VR fan-game prototype for Meta Quest 3S, built with Unity.

> **Status:** Starter repository / prototype foundation. This is not a finished game or APK yet.

## Planned features

- VR hand-based locomotion
- Grip-to-pick-up interaction for mining tools
- Ore deposits and a grinder
- Scraps currency (new players start with 100)
- Cosmetic shop and saved purchases
- Monster encounters
- Staff-only testing room

## Recommended setup

- Unity 2022.3 LTS or a compatible newer Unity LTS version
- Android Build Support (SDK, NDK, and OpenJDK modules)
- XR Plug-in Management
- OpenXR
- XR Interaction Toolkit
- Input System
- Meta Quest Developer Hub for installing/testing builds

Exact package versions should be selected to match the Unity editor version you install.

## Getting started

1. Install Unity Hub and a Unity LTS editor with Android Build Support.
2. Create a new **3D (URP)** Unity project.
3. Add the packages listed above using Window → Package Manager.
4. Copy the `Assets/` folder from this repository into your Unity project.
5. In Project Settings, enable OpenXR for Android and configure Quest controller interaction profiles.
6. Add the scripts to scene objects and assign the serialized references in the Inspector.
7. Set the Android build target and test on your Quest 3S.

## Included scripts

| Script | Purpose |
|---|---|
| `GripPickup.cs` | Grab and release a pickaxe using a grip input action |
| `OreDeposit.cs` | Simple ore deposit that can be mined by hitting it |
| `MiningTool.cs` | Connects tool impacts to ore deposits |
| `OreGrinder.cs` | Converts deposited ore into Scraps |
| `ScrapsWallet.cs` | Tracks and saves the player's Scraps |
| `README.md` | Setup and project overview |

## Input setup

Create an Input Action named `Grip` with a Button binding for the controller grip on each hand. Assign the relevant action reference to `GripPickup`.

For a Quest controller using OpenXR, use the grip button binding exposed by the XR controller layout. Input bindings can differ depending on the action map and package version.

## Important notes

- The scripts are a starting point and need to be wired into a Unity scene.
- Add colliders and Rigidbody components to physical objects.
- Configure layers and collision settings for mining interactions.
- The included save system uses Unity PlayerPrefs for a simple prototype. A production multiplayer game needs server-authoritative currency and inventory.
- Multiplayer, anti-cheat, polished monster behavior, cosmetics UI, staff permissions, and a complete APK build are not included yet.

## Build target

The initial target is **Meta Quest 3S (Android / OpenXR)**. Test frequently on the actual headset. Do not assume a desktop Play Mode test proves the Android VR build works.

## License

Choose a license before publishing publicly. Only add assets, sounds, models, and code that you own or are allowed to redistribute.
