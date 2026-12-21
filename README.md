# VRThrillerGame

A short single-player VR thriller. Explore a dark cave, fight skeletons with a sword, heal with potions, and open passages using buttons and a pressure plate to reach the exit.

## Running the project

1. In Unity Hub, add the folder containing `Assets`, `Packages`, and `ProjectSettings`. Open it with Unity **2023.2.20f1**.
2. Connect a VR headset, open [MainMenu.unity](Assets/Common/Scenes/MainMenu.unity), and enter Play Mode.

The project uses C#, the Built-in Render Pipeline, XR Interaction Toolkit 2.5.4, and TextMesh Pro.

## Architecture

- The [scene flow](Assets/Common/Scenes) starts in `MainMenu`. `Load` opens `Level` asynchronously. Reaching the exit or dying returns the player to the menu.
- The [XR rig](Assets/Common/Prefabs/XR%20Rig.prefab) provides headset tracking, locomotion, and hand interactions for grabbing objects.
- The [gameplay scripts](Assets/Common/Scripts) handle player health and the HUD, sword hits, enemy updates, and puzzles that open passages.
- [Prefabs](Assets/Common/Prefabs) define reusable enemies, potions, and level elements. Scenes and prefabs wire together gameplay components.
