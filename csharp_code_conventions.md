# C# Code Conventions

This document defines the default C# coding conventions for this Unity project.

## 1. Goals

- Prefer readability before optimization.
- Keep code consistent across scripts.
- Separate data, gameplay logic, and presentation clearly.
- Avoid hidden behavior and implicit side effects.

## 2. Naming

- Use `PascalCase` for:
  - classes
  - structs
  - enums
  - interfaces
  - properties
  - methods
  - public events
- Use `camelCase` for:
  - local variables
  - parameters
- Use `_camelCase` for private fields.
- Interfaces must use the `I` prefix.
- Names should describe intent clearly.

Example:

```csharp
public sealed class EnemySpawner : MonoBehaviour
{
    [SerializeField] private float _spawnInterval = 1.5f;

    public int CurrentWave { get; private set; }

    public void SpawnEnemy()
    {
    }
}
```

## 3. Fields and Properties

- Prefer `private` fields with `public` or `internal` read-only properties when data must be exposed.
- Use `[SerializeField] private` instead of `public` fields for Inspector configuration.
- Do not duplicate state across multiple components when one component is already the source of truth.
- Do not store fields only for visual decoration if the prefab, model, or material already defines that data.

Good example:

```csharp
[SerializeField] private EnemyConfigSO _config;

public float CurrentHealth => _currentHealth;
```

## 4. Formatting

- Use 4 spaces for indentation.
- Prefer one primary class per file.
- Keep each method focused on one clear responsibility.
- Use early returns to reduce nesting.
- Keep blocks short and avoid deeply nested conditionals.

Example:

```csharp
if (_target == null)
{
    return;
}

if (!_isReady)
{
    return;
}
```

## 5. Accessibility

- Default to the smallest access level possible.
- Use `public` only for real external API.
- Use `private` by default for fields and helper methods.
- Use `sealed` for classes unless inheritance is required.

## 6. Events

- Use events to reduce coupling between gameplay systems.
- Event names should describe something that happened.
- Subscribe in `OnEnable` and unsubscribe in `OnDisable` when lifecycle is tied to a `GameObject`.
- Avoid important side effects flowing through unclear event chains.

Example:

```csharp
public event Action<Enemy> Died;
public event Action<Enemy, int> ReachedBase;
```

## 7. Null Handling and Guard Clauses

- Validate dependencies as early as possible.
- Use guard clauses when references may be missing.
- If `FindAnyObjectByType` is used, treat it as a fallback, not as the primary architecture.

## 8. Comments

- Only comment code that is not self-explanatory.
- Comments should explain why, not restate what the code already says.
- Avoid comments for obvious operations.

Do not:

```csharp
// Set score
score = 10;
```

Do:

```csharp
// Delay destroy so the death effect is visible before cleanup.
Destroy(gameObject, deathDestroyDelay);
```

## 9. Unity-Specific Rules

- Use `ScriptableObject` for configuration data.
- Use `MonoBehaviour` for runtime behavior.
- Do not store mutable runtime gameplay state in prefabs unless that is intentional.
- Do not duplicate config across prefab, spawner, and runtime object when one location is enough.
- World-space or screen-space UI must read from an explicit source of truth.
- Avoid `Update()` when events, timers, or coroutines are sufficient.

## 10. Methods

- Method names should be clear verbs, such as `Initialize`, `ApplyDamage`, `ResolveDeath`, or `DrawEnemyHealthBars`.
- Split long methods by intent.
- If a method contains multiple distinct logic branches, extract helper methods instead of keeping everything inline.

## 11. Collections and Allocation

- Avoid unnecessary allocations in hot gameplay loops.
- Reuse lists or buffers when repeated scans are needed.
- Optimize only after the code is correct and readable.

## 12. Error-Prone Patterns to Avoid

- uncontrolled `public` fields
- duplicated serialized references across components
- unexplained magic numbers or strings
- methods that update state, spawn objects, and update UI all at once
- utility methods that do too many unrelated things

## 13. Recommended Class Shape

```csharp
public sealed class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyConfigSO _config;

    private float _currentHealth;

    public float CurrentHealth => _currentHealth;

    private void Awake()
    {
    }

    public void Initialize()
    {
    }

    public void ApplyDamage(float damage)
    {
    }

    private void ResolveDeath()
    {
    }
}
```

## 14. Pre-Merge Checklist

- Are class, method, and field names aligned with the naming rules?
- Is there any duplicated state or duplicated serialized data between components?
- Should any `public` field be changed to `[SerializeField] private`?
- Are there any magic numbers that should be named?
- Are gameplay logic and VFX or UI responsibilities clearly separated?
- Are dependencies validated early?
- Can the code be understood quickly in one pass?
