# 🎮 Pixel Platformer – 2D Action Platformer

A 2D pixel-art platformer developed using **Unity and C#**. Run, jump and wall-jump through levels, stomp enemies, collect fruit, dodge traps and earn up to three stars per level. The project demonstrates custom character movement, enemy behaviours, event-driven architecture, asynchronous scene loading, object pooling and animated UI.

## 📸 Gameplay Screenshots

| Main Menu | Gameplay |
|---|---|
| ![Main Menu](Screenshots/main-menu.png) | ![Gameplay](Screenshots/gameplay.png) |

## 🎥 Gameplay Video

[Watch Gameplay Demo](YOUR_VIDEO_LINK_HERE)

## 🛠️ Technologies Used

- **Game Engine:** Unity 6000.7.0f1
- **Programming Language:** C#
- **Libraries:** DOTween, UniTask, TextMesh Pro
- **IDE:** Visual Studio Code Editor
- **Version Control:** Git & GitHub
- **Target Platform:** Windows

## 🎯 Game Features

- Responsive movement with acceleration, coyote time, jump buffering and variable jump height.
- Wall sliding, wall jumping and one-way platforms.
- Seven enemy types: Fat Bird, Ghost, Mushroom, Plant, Slime, Trunk and Turtle.
- Stomp-to-defeat combat.
- Traps and platforms: saws, spikes, trampolines, falling platforms, moving platforms and rider-activated platforms.
- Collectible fruit and breakable fruit containers.
- Start and end checkpoints.
- Score, star rating, best score and level unlocking.
- Main menu, level selection, pause, settings, tutorial videos, win and lose screens.
- Music, sound effects, camera shake and animated scene transitions.

## 🕹️ Controls

| Action | Input |
|---|---|
| Move | `A` / `D` or `←` / `→` |
| Jump | `Space` (hold longer to jump higher) |
| Wall Slide | Hold toward a wall while falling |
| Wall Jump | Press jump while wall sliding |

*Keys assume Unity's default Input Manager bindings.*

## 🧩 Technical Implementation

### 1. Player Controller
- Built custom movement on `Rigidbody2D`, with gravity and jump velocity calculated from jump height and time to apex.
- Used `Physics2D.BoxCast` for ground, ceiling and wall detection.
- Separated input, movement, rendering and coordination into `PlayerInput`, `PlayerMovement`, `PlayerRenderer` and `PlayerController`.
- Stored movement tuning values in a `ScriptableObject`.

### 2. Combat System
- Used an `IHittable` interface for damage between the player, enemies and hazards.
- Detected stomps from the direction of contact, then bounced the player.
- Turtles can only be stomped while their spikes are retracted.

### 3. Enemy Behaviour
- Created patrolling, idling and turning behaviour.
- Used `BoxCast` and `OverlapBox` to detect the player for Plant, Trunk and Fat Bird attacks.
- Added timed disappearing (Ghost), a harmful slime trail (Slime) and projectiles that break into pieces (Plant and Trunk).

### 4. Object Pooling
- Used Unity's `ObjectPool<T>` for bullets and slime trail particles.
- Reduced repeated `Instantiate()` and `Destroy()` calls during gameplay.

### 5. Game Architecture
- Implemented a type-safe publish/subscribe event system (`GameEvents`).
- Used a `Bootstrapper` to create persistent managers at startup.
- Loaded scenes additively with UniTask, with a loading bar and transition effects.

### 6. Scoring and Save System
- Calculated score from fruit collected, enemies defeated and completion time.
- Awarded one to three stars based on the share of the level's reference score.
- Saved progress (as JSON) and audio volumes using `PlayerPrefs`.

### 7. UI System
- Developed a HUD showing fruit collected, enemies defeated and a timer.
- Added DOTween animations for panels, buttons and notifications.
- Included volume sliders and an option to erase saved progress.

## 📂 Project Structure

```text
Assets/_Platformer/_Scripts/
├── Audio/
├── Camera/
├── Characters/
│   ├── Enemies/
│   └── Player/
├── Core/
│   ├── Bootstrap/
│   ├── Events/
│   ├── GameManager/
│   ├── Progress/
│   └── Scenes/
├── Items/
├── Level/
├── Traps/
│   └── Platforms/
└── UI/
    ├── LevelSelectionScreen/
    ├── SettingsMenu/
    ├── TabSystem/
    └── Tutorial/
```

## ⚙️ Installation & Setup

1. Clone this repository:

   ```bash
   git clone YOUR_REPOSITORY_URL
   ```

2. Open Unity Hub.
3. Select **Add Project from Disk**.
4. Select the cloned project folder.
5. Open the project using Unity 6 or later.
6. Make sure DOTween, UniTask and the `GP.Utils.Gizmo` utility are present.
7. Open the bootstrap scene (the one containing `Bootstrapper`).
8. Press Play to run the game.

## 💻 Requirements

- Unity 6 or later
- Windows 10/11 or compatible OS
- Minimum [X GB] RAM
- Visual Studio or JetBrains Rider (recommended)

## 🧠 Challenges & Learning

During development, I worked on:

- Tuning platformer movement to feel responsive.
- Managing communication between systems with events and interfaces.
- Coordinating additive scene loading and game states.
- Debugging physics, collision and one-way platform behaviour.
- Improving performance using object pooling.
