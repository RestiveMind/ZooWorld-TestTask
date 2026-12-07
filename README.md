# ZooWorld - Test Task
![Gameplay](Docs/Screenshots/gameplay.png)
WebGL build: https://ruslanaliev.cv/zooworld

**Stack:** Unity 6 (`6000.6.11f1`), VContainer (DI), R3 (reactive streams, via NuGetForUnity), uGUI.

**Running:** open the `Assets/Scenes/GameScene.unity` scene. Tests - Test Runner (EditMode).

## Architecture

The main criteria is extensibility up to 1000 species, so **an animal species is data, not code**:

- `AnimalDefinition` (ScriptableObject): Name, Animal type, Visual prefab, and Movement via `[SerializeReference]`. A new species = an asset + prefab, no code.
- **Movement - Strategy**: strategy settings are serialized in the definition. A custom drawer shows a dropdown of all strategies.
- **Food chain** - the `FoodChainResolver.Resolve(type, type)` function.
- **DI**: `GameLifetimeScope` registers services; components inject themselves via the base `InjectedBehaviour`.
- **`Core` services** not depends on Game; UI subscribes via `Observe(key)` instead of polling in Update; object pool for prefabs.

## Adding a new animal

![Gameplay](Docs/Screenshots/movement-strategy.png)

1. Prefab: `Rigidbody` + colliders + `Animal`.
2. `Create → ZooWorld → Animal Definition`: name, type, prefab, movement in the dropdown.
3. Add it to `SpawnSettings`.

## Adding a new movement

1. `[Serializable] class XxxMovement : MovementStrategyBase`; settings are `[SerializeField]` fields.
2. Implement `FixedUpdate()` (with `Body` and `CameraService`) and `Clone()` - a copy of the settings without runtime state (`MemberwiseClone` is enough for value-type fields; use a deep copy for reference-type ones).
3. No registration needed - the drawer finds the class and shows it in the inspector automatically.