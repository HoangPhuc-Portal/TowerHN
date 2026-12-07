# Tower of Hanoi — TowerHN

A 3D implementation of the classic **Tower of Hanoi** puzzle, built with **Unity and C#**. The project focuses on interactive disk movement, rule validation, recursive puzzle solving, and level progression.

> **Developer:** Nguyễn Hoàng Phúc  
> **Repository:** [HoangPhuc-Portal/TowerHN](https://github.com/HoangPhuc-Portal/TowerHN)  
> **Engine:** Unity 2022.3.62f1

## Overview

TowerHN recreates the classic puzzle using three poles and a set of disks of different sizes. The player moves disks between poles to transfer the complete stack from the starting pole to the destination pole while following the rules of the puzzle.

The project includes a playable level mode and an instruction mode that demonstrates the recursive solution step by step.

## Features

- **Interactive 3D puzzle:** Select a pole to pick up its top disk, then select another pole to move it.
- **Move-rule validation:** A disk can only be placed on an empty pole or on top of a larger disk. Invalid moves return the disk to its previous position.
- **Animated disk movement:** Disk movement is sequenced into vertical lift, horizontal travel, and descent using Unity coroutines.
- **Eight progression levels:** The level-selection system supports 8 levels with increasing disk counts.
- **Progress persistence:** Unlocked levels are stored with Unity `PlayerPrefs`, so progression is retained between sessions.
- **Recursive instruction mode:** Choose a disk count from 1 to 8 and watch the Tower of Hanoi solution play automatically.
- **Adjustable demonstration speed:** The instruction mode supports playback speed multipliers of x1, x2, and x4.
- **Game flow and UI:** Main menu, level selection, gameplay pause/resume, replay, return to menu, and win panel.
- **Audio feedback:** Sound effects are triggered for disk movement, collisions, and winning.

## Gameplay

1. Choose **Start** from the main menu.
2. Select an unlocked level.
3. Click the pole containing the disk you want to move.
4. Click the destination pole.
5. Transfer all disks to the destination pole while never placing a larger disk on a smaller one.

The instruction mode lets you enter a disk count and watch the recursive solution automatically.

## Core Technical Implementation

### 1. Stack-based pole representation

Each pole is represented by a `Stack<Transform>`. The top disk is accessed with `Peek()` and removed with `Pop()`. After a valid move, the disk is added to the destination stack with `Push()`.

This data structure naturally models the rule that only the top disk of a pole can be moved.

### 2. Move validation

Before a disk is placed, the game checks the destination pole:

- An empty pole accepts the disk.
- A non-empty pole accepts the disk only when its top disk is larger.
- An invalid move restores the selected disk to its original pole.

### 3. Recursive Tower of Hanoi algorithm

The instruction mode solves the puzzle using the classic recursive strategy:

1. Move the top `n - 1` disks from the source pole to the auxiliary pole.
2. Move the largest remaining disk to the destination pole.
3. Move the `n - 1` disks from the auxiliary pole to the destination pole.

The recursive routine is implemented with `IEnumerator` coroutines so each move can be animated and observed in sequence.

For `n` disks, the optimal solution requires:

\[
T(n) = 2^n - 1
\]

moves.

### 4. Coroutine-based animation

Coroutines coordinate disk movement over multiple frames. `Vector3.MoveTowards` is used to move disks toward target positions, while `WaitForSeconds` sequences the horizontal and vertical stages of a move.

### 5. Level progression and persistence

`GameManager` maintains the current level, play mode, and unlocked-level state. `PlayerPrefs` stores level unlock data between sessions.

### 6. Singleton-based managers

The project uses a generic `Singleton<T>` base class for shared manager access. Examples include `GameManager` and `GameController`.

## Project Structure

The main gameplay scripts are organized under `Assets/_Scripts/`:

```text
Assets/
└── _Scripts/
    ├── Audio/
    │   └── AudioManager.cs
    ├── Disk/
    │   ├── DiskAudio.cs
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

| Technology | Usage |
|---|---|
| Unity 2022.3.62f1 | 3D game engine |
| C# | Gameplay logic and application flow |
| Unity Coroutines | Sequencing disk movement and the automatic solution |
| Unity Physics & Raycasting | Detecting pole selection |
| Stack (.NET) | Tracking disks on the three poles |
| PlayerPrefs | Saving unlocked-level progress |
| TextMesh Pro | Text and UI labels |

## How to Run

1. Install **Unity Hub** and Unity Editor **2022.3.62f1**.
2. Clone or download this repository.
3. In Unity Hub, select **Add project from disk** and choose the cloned project folder.
4. Open the project with the matching Unity Editor version.
5. Open the project's scenes and make sure the following scenes are included in **File → Build Settings**:
   - `MainMenu`
   - `LevelSelection`
   - `GamePlay`
   - `InstructionScene`
6. Open the `MainMenu` scene and press **Play**.

> If a scene or asset reference is missing after opening the project, allow Unity to finish importing assets and check the Console for setup errors.

## Skills Demonstrated

- C# programming with Unity
- Stack data structure and LIFO operations
- Recursive algorithm design
- Coroutine-based asynchronous sequencing
- 3D object movement and interaction
- Raycasting and input handling
- Game-state and scene management
- Persistent player progression with `PlayerPrefs`
- Organizing gameplay, manager, UI, and utility scripts

## Future Improvements

- Add a move counter and compare the player's result with the optimal solution.
- Add save data validation and a more scalable progression system.
- Improve input handling for touch-screen devices.
- Add automated tests for move validation and recursive solution generation.
- Refine UI feedback and accessibility.

## Author

**Nguyễn Hoàng Phúc**  
Computer Science Student | Unity Developer

- GitHub: [HoangPhuc-Portal](https://github.com/HoangPhuc-Portal)
- Project: [TowerHN](https://github.com/HoangPhuc-Portal/TowerHN)

---

*This README describes the implementation currently represented by the repository. Future-improvement items are proposals, not claims about existing features.*
