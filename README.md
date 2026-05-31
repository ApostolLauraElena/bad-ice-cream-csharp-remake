# Bad Ice Cream Remake — 2D Arcade Game & Custom C# Engine

A complete 2D grid-based arcade remake of the classic Flash game *Bad Ice-Cream*, built from scratch in **C#**. Rather than using a commercial game engine, this project utilizes a custom-built object-oriented rendering and logic engine featuring a hierarchical scene tree, automated rendering pipelines, and advanced pathfinding algorithms.

The project supports both single-player and 2-player local co-op modes across 5 uniquely designed levels.

---

## 🛠️ Key Technical Features

* **Custom Game Engine Infrastructure:** Built on a custom hierarchical node structure (`SceneTree`) with a double-buffered execution loop, localized event handling (Observer Pattern), and dynamic visual layer sorting (Z-Index & Y-Sort).
* **Advanced AI Navigation (BFS):** Enemy entities use a localized **Breadth-First Search (BFS) pathfinding algorithm** to compute real-time vectors and chase players dynamically across complex grid layouts.
* **Data-Driven Level Management:** Levels, asset paths, enemy positions, and progressive fruit wave spawns (batches) are loaded dynamically from structured **JSON** blueprints.
* **Robust Architectural Patterns:** Extensively implements the **Factory Method Pattern** (`MapObjectFactory`) for dynamic object instantiation, Polymorphism for entity behavior encapsulation, and an explicit layered architecture (Floor, Obstacles, Fruits).

---

## 🧠 My Core Contributions (Apostol Laura Elena)

As a primary core developer on this project, I architected and implemented the entire behavioral system, custom navigation mechanics, and underlying data-handling layers:

### 👾 1. Polymorphic Enemy Framework & Specialized AI (11 Behaviors)
Designed the abstract `Enemy` base class governing layout synchronization, grid transitions, animations, and lethal player collisions. I programmed **11 distinct enemy AI archetypes**, including:
* **Path Trackers & Direct Chasers:** Fixed patrol routines (Log Man), direct pursuit behaviors (Alligator), and persistent tracking loops (Mosquito).
* **Projectiles & Ranged Casters:** Ranged ice-casting entities throwing snowball/ice projectiles (Bucket, Ice Eater).
* **Grid Modifiers & Breakers:** Destruction mechanics allowing enemies to systematically target, smash, or clear entire lines of ice blocks upon contact or through specialized "dashing" triggers (Warthog, Narwhal, Cow, Blue Cow).

### 🗺️ 2. Core Grid Logic & Navigation Systems (Co-authored)
* **`Grid.cs` Matrix:** Co-engineered the multi-layered grid handling architecture ($32 \times 32$ pixel layout cells) optimizing collision queries and cross-layer state sanitation.
* **BFS Pathfinding & Debug Overlay:** Co-implemented the pathfinder module used for dynamic tracking alongside an absolute arrow-vector visualization layout for isolated logic debugging.
* **MapObjectFactory:** Developed the central translation factory mapping raw JSON string primitives into concrete instantiated C# classes.

### ⚠️ 3. Framework Exception Handling & Data Parsing
* Engineered the standalone centralized structural error-handling hierarchy (`BadIceCreamException`, `GamePlayExceptions`, `GameSetupExceptions`) securing file parsing and enforcing safe coordinate validation boundaries.
* Co-developed the active `LevelManager` blueprint loop controlling timed level tracking, game-state resets, and multi-tiered fruits spawning workflows.

---

## 🎮 Gameplay & Controls

The core objective is to safely navigate the grid, utilizing your custom ice redirection abilities to construct defensive barriers or clear paths, and collecting all active fruit batches before the 3-minute stage countdown expires.

* **Player 1:** `W`, `A`, `S`, `D` to move; `Tab` for Ice Modification Ability.
* **Player 2:** `Arrow Keys` to move; `Spacebar` for Ice Modification Ability.

---

## 📂 Architecture Diagrams

The project was structured under strict structural requirements using detailed execution and routing plans:

### Architecture Flow (Activity & Sequence Engine Pipelines)
| Component Lifecycle Pipeline | Input & Rendering Sequence |
|---|---|
| ![Activity Diagram](https://raw.githubusercontent.com/ApostolLauraElena/Nume-Repository-Nou/main/path-to-image/activity.png) | ![Sequence Diagram](https://raw.githubusercontent.com/ApostolLauraElena/Nume-Repository-Nou/main/path-to-image/sequence.png) |

*(Note: Use Case and Full Class diagrams are fully documented inside our designated Software Requirements Specification).*
