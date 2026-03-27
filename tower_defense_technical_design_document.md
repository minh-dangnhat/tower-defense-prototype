# Technical Design Document – Tower Defense Prototype

## 1. Overview

This is a small tower defense prototype built in Unity.

The goal of this project is not to build a full game, but to show:
- how I structure code
- how I separate data and logic
- how I make decisions under time constraints

Time spent: ~3–4 hours

---

## 2. General Approach

I tried to keep things:
- simple to read
- easy to extend
- easy to tweak without changing code

Main idea:
- ScriptableObject = game data
- MonoBehaviour = runtime logic

I also avoided over-engineering anything that is not required for this test.

### Coding conventions

This project uses the conventions defined in:

`csharp_code_conventions.md`

That file is intended to be the default reference for all C# work in this codebase.

In practice, that means:
- using consistent C# naming
- preferring `[SerializeField] private` over public fields
- avoiding duplicated serialized data between components
- keeping gameplay logic separate from VFX and UI
- using guard clauses and small focused methods where possible

---

## 3. Gameplay Flow

Spawner → spawn enemy

Enemy:
- move along path
- if reaches base → deal damage → die
- if killed → give score

Tower loop:
- find enemies in range
- pick target(s)
- fire

Projectile:
- hit enemy
- apply damage

Everything is kept simple so it’s easy to follow.

---

## 4. Main Classes & Responsibilities

### GameStateController
- keeps track of score
- keeps track of base health
- handles game over

### EnemySpawner
- spawns enemies over time
- does not control enemy behavior

### Enemy
- moves along path
- has health
- takes damage
- sends events when:
  - it dies
  - it reaches the base

Does NOT:
- update score directly
- talk to UI

### BaseTarget
- receives damage when enemy arrives
- tells GameStateController

### TowerBase (abstract)
- handles:
  - scanning enemies in range
  - fire timing

Child classes decide how to attack.

### AoeTower
- targets 1 enemy
- shoots projectile with splash damage

### MultiTargetTower
- targets multiple enemies at the same time
- fires multiple shots

### Projectile
- moves to target
- applies damage on hit

---

## 5. Unity Object Setup

### Enemy prefab
- Enemy (logic + movement + health)
- EnemyVFXHandler (hit / death effect)

### Tower prefab
- TowerBase
- Specific tower script (AOE / Multi)

### Projectile prefab
- ProjectileBase
- Specific type (AOE / direct)

### Scene objects
- GameStateController
- EnemySpawner
- WaypointPath
- BaseTarget
- UI (simple text)

---

## 6. Data vs Logic

All game values are stored in ScriptableObjects.

### EnemyConfigSO
- health
- speed
- damage to base
- score value

### TowerConfigSO
- damage
- range
- fire rate
- splash radius
- target count

### Why this approach?

- easier to tweak values
- no need to change code to balance game
- can reuse same logic with different configs

---

## 7. Key Decisions

### Simple targeting
Towers just scan enemies in range.

Why:
- fast to implement
- easy to debug
- good enough for this scope

### Waypoint movement
Enemies follow a fixed path.

Why:
- predictable
- simple
- no need for NavMesh here

### Events instead of direct calls
Enemy sends events (death, reach base).

Why:
- less coupling
- GameState doesn’t need to know Enemy internals

### Separate VFX from logic
Visual effects are not inside Enemy logic.

Why:
- keeps code cleaner
- easier to change visuals later

---

## 8. Trade-offs

Because of limited time, I intentionally simplified some parts:

### No tower placement
Towers are already in the scene.

Reason:
- placement system takes time (UI + validation)
- not required by test

### No object pooling
Projectiles are instantiated normally.

Reason:
- small number of objects
- simpler code
- good enough for prototype

### Simple enemy scan
Each tower loops through enemies.

Reason:
- acceptable performance
- easier to read than complex systems

### Minimal UI and VFX
Only basic feedback is implemented.

Reason:
- focus on gameplay and structure

---

## 9. What I Would Improve With More Time

If I had more time, I would:

- add object pooling
- add wave system (data-driven)
- add tower placement and upgrades
- improve targeting logic
- add interfaces (IDamageable, etc.)
- write unit tests
- build simple editor tools for configs

---

## 10. Scene to Run

Assets/_Project/Scenes/Main_TowerDefense.unity

---

## 11. Controls

- Left click on enemy → deal damage

---

## 12. Known Shortcuts

- no placement system
- no pooling
- simple targeting
- basic UI
- no audio

All of these were intentional to focus on structure and clarity.

---

## 13. Time Spent

4.5 hours:
- 45 mins for document.
- 3.5 hours for code.
- 15 mins for review.
