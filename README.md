<div align="center">

# Tower of Hanoi — TowerHN

**A 3D implementation of the classic Tower of Hanoi puzzle built with Unity and C#.**

[![Unity](https://img.shields.io/badge/Unity-2022.3.62f1-black?logo=unity)](https://unity.com/)
[![Language](https://img.shields.io/badge/Language-C%23-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![Platform](https://img.shields.io/badge/Platform-PC%20%2F%20Unity%20Editor-blue)](https://unity.com/)

</div>

---

## About the Project

TowerHN is a 3D puzzle game based on the classic **Tower of Hanoi** problem. The player moves disks between three poles and must transfer the complete stack to the target pole while following the puzzle's movement rules.

The project also includes an instruction mode that demonstrates the recursive solution, helping players understand how the problem can be solved step by step.

## Screenshots

### Gameplay

![TowerHN Gameplay](Screenshots/gameplay.jpg)

### Pause Menu

![TowerHN Pause Menu](Screenshots/pause-menu.jpg)

### Level Selection

![TowerHN Level Selection](Screenshots/level-selection.jpg)

### Game Mode Selection

![TowerHN Game Mode Selection](Screenshots/game-mode-selection.jpg)

## Key Features

- **3D Tower of Hanoi puzzle:** Play with three poles and disks of different sizes.
- **Interactive disk movement:** Select a source pole and a destination pole to move the top disk.
- **Move validation:** A disk can only be placed on an empty pole or on top of a larger disk.
- **Animated movement:** Disk movement is presented in staged motion using Unity coroutines.
- **Level progression:** The level-selection flow supports eight levels with increasing disk counts.
- **Progress persistence:** Unlocked-level progress is stored using `PlayerPrefs`.
- **Instruction mode:** Watch the recursive Tower of Hanoi solution play automatically.
- **Playback speed options:** The instruction flow supports x1, x2, and x4 speed settings.
- **Game UI flow:** Includes main menu, level selection, gameplay, pause, replay, and win flow.
- **Audio feedback:** Audio cues are used for gameplay interactions and completion.

## How to Play

1. Start the game and choose a level.
2. Select the pole containing the disk you want to move.
3. Select the destination pole.
4. Move all disks to the target pole.
5. Never place a larger disk on top of a smaller disk.

## Technical Highlights

### Stack Data Structure

Each pole is represented by a `Stack<Transform>`. The top disk is accessed with `Peek()`, removed with `Pop()`, and added to another pole with `Push()`.

This follows the **Last In, First Out (LIFO)** principle and maps naturally to the rule that only the top disk of a pole can be moved.

### Recursive Algorithm

The instruction mode uses the classic recursive strategy:

1. Move the top `n - 1` disks from the source pole to the auxiliary pole.
2. Move the largest disk from the source pole to the destination pole.
3. Move the `n - 1` disks from the auxiliary pole to the destination pole.

The minimum number of moves required for `n` disks is:

\[
T(n) = 2^n - 1
\]

### Coroutine-Based Animation

Unity coroutines coordinate the stages of disk movement over time. This allows the game to animate the disk's lift, horizontal movement, and descent without blocking the main game loop.

### Game State and Progress

Manager classes coordinate gameplay state, level flow, and UI. `PlayerPrefs` is used to retain unlocked-level progress between sessions.

### Singleton Pattern

A generic `Singleton<T>` utility provides shared access to selected manager components.

## Project Structure

Main gameplay scripts are organized under `Assets/_Scripts/`:

```text
Assets/
└── _Scripts/
    ├── Audio/
    │   └── AudioManager.cs
    ├── Disk/
    │   └── LevelLocker.cs
    ├── GameController/
    │   └── GameController.cs
    ├── Instruction/
    │   ├── ChooseDiskInstruction.cs
    │   └── InstructionAutoPlay.cs
    ├── Managers/
    │   ├── DiskManager.cs
    │   ├── GameManager.cs
    │   ├── GamePlayManager.cs
    │   ├── InstructionManager.cs
    │   └── LevelManager.cs
    ├── Ui/
    │   ├── GameplayUI.cs
    │   ├── InstructionUI.cs
    │   ├── LevelSelectionUI.cs
    │   └── MainMenuUI.cs
    └── Utility/
        └── Singleton.cs
```

## Tech Stack

| Technology | Purpose |
|---|---|
| Unity 2022.3.62f1 | 3D game engine |
| C# | Gameplay and application logic |
| `Stack<T>` | Managing disks on each pole |
| Recursion | Generating the automatic puzzle solution |
| Unity Coroutines | Sequencing disk animations |
| Unity Physics / Raycasting | Detecting pole selection |
| `PlayerPrefs` | Saving unlocked-level progress |
| TextMesh Pro | UI text rendering |

## Run the Project

1. Install Unity Hub and **Unity Editor 2022.3.62f1**.
2. Clone this repository.
3. In Unity Hub, choose **Add project from disk** and select the cloned folder.
4. Open the project with the matching Unity Editor version.
5. Open the main menu scene and press **Play**.

If Unity reports missing references after import, allow the import process to finish and inspect the Console for setup errors.

## Skills Demonstrated

- C# programming and Unity game development
- Object-oriented programming and manager-based organization
- Stack data structure and LIFO operations
- Recursive algorithm implementation
- Coroutine-based animation sequencing
- 3D interaction and raycasting
- UI flow and scene management
- Persistent progression with `PlayerPrefs`

## Future Improvements

- Add a move counter and compare the player's result with the optimal solution.
- Add automated tests for move validation and solution generation.
- Improve touch input and mobile interaction.
- Expand level design and gameplay feedback.

## Author

**Nguyễn Hoàng Phúc**  
Computer Science Student | Aspiring Unity Developer

- GitHub: [HoangPhuc-Portal](https://github.com/HoangPhuc-Portal)
- Project Repository: [TowerHN](https://github.com/HoangPhuc-Portal/TowerHN)

---

> **Asset note:** The screenshots supplied for this README contain visible Freepik watermarks. Before using this repository as a public CV portfolio, replace them with clean screenshots captured from your own running game or assets that you have permission to publish.
