# Night Shift Courier

**Night Shift Courier** is a 3D arcade courier prototype built in Unity 6.3 (URP) where you guide a night-shift delivery courier down a long neighborhood street to reach the Post Office. Along the route, you must dodge trash cans that slide across the road, getting faster and closer together as you approach the Post Office. A hit drains your health and pushes you back, so time your crossings while collecting energy bottles and roadside mushrooms to stay alive and complete your shift.

You can only walk on the asphalt, each hit takes `25` health, and you have **40 seconds**. The screen shows your health bar and the remaining shift time. The shift ends with **Delivered** when you reach the Post Office, **Collapsed** when your health reaches `0`, or **Time's up** when the timer runs out.

## How to Run
The models and textures are stored with [Git LFS](https://git-lfs.com/), so install it before cloning (GitHub's "Download ZIP" may not include these files):

```
git lfs install
git clone https://github.com/ram1nks/Night-Shift-Courier.git
```

Open the project in Unity 6.3, load `Assets/Scenes/SampleScene.unity` and press **Play**.
## Roles
- **main character** = `PlayerController` (`Player` — Night Courier)
- **protected value** = `Health` (guarded property clamping `currentHealth` between `0` and `MaxHealth`)
- **decreases it** = `MovingHazard`, a child of `TrapHazard` (`Hazard_01`–`20` moving trash cans via `OnTriggerEnter`)
- **increases it** = `HealthPickup` (`Pickup_01`–`09` bottles and mushrooms via `OnTriggerEnter`)
- **data class** = `CharacterStats` (plain C# class holding private `characterName`, `moveSpeed`, and `maxHealth` fields)

## Controls
- **W / S** or **Up / Down Arrows:** Move forward / backward
- **A / D** or **Left / Right Arrows:** Rotate left / right
- **R:** Restart the shift

## OOP MAP

All scripts are in `Assets/Scripts`.

| # | Checklist item | File and class | How it is used | Concept |
|---|---|---|---|---|
| 1a | All fields are private, protected or `[SerializeField] private` | All classes, e.g. `PlayerController.cs` (`PlayerController`), `Interactable.cs` (`Interactable`) | No public fields. `amount` and `destroyOnUse` are `protected` so child classes can use them. | Encapsulation |
| 1b | At least 2 properties with a guard in the setter | `PlayerController.cs` (`Health`), `CharacterStats.cs` (`MoveSpeed`), `ShiftTimer.cs` (`RemainingTime`) | `Health` is clamped between `0` and `MaxHealth` with `Mathf.Clamp`. `MoveSpeed` cannot go below `0.1` thanks to `Mathf.Max`. `RemainingTime` stays between `0` and the shift duration. | Encapsulation, properties |
| 2 | Normal C# class with a parameterized constructor | `CharacterStats.cs` (`CharacterStats`), `ShiftTimer.cs` (`ShiftTimer`) | `PlayerController.Start()` creates `new CharacterStats("Night Courier", 6f, 100f)`; `GameManager.Start()` creates `new ShiftTimer(shiftDuration)`. | Classes, objects, constructors |
| 3 | 1 base class and at least 3 child classes | Base: `Interactable.cs` (`Interactable`). Children: `HealthPickup.cs`, `TrapHazard.cs`, `DeliveryZone.cs`; `MovingHazard.cs` extends `TrapHazard` | The base class handles trigger and collision touches; each child decides what a touch does. | Inheritance |
| 4 | `virtual` / `override` method called through an array of the base type | `GameManager.cs` (`GameManager`), `Interactable.cs`, `HealthPickup.cs`, `DeliveryZone.cs`, `MovingHazard.cs` | `GameManager` loops over `Interactable[] interactables` and calls `ResetState()`. `HealthPickup`, `DeliveryZone` and `MovingHazard` override it. | Polymorphism |
| 5a | Abstract base class with an abstract method | `Interactable.cs` (`Interactable`, `Apply()`) | `Apply()` has no body in the base class, so every child must override it. | Abstraction |
| 5b | An interface used in at least 2 classes | `IResettable.cs` (`IResettable`), implemented by `PlayerController`, `Interactable` and `ShiftTimer` | Each promises a `ResetState()` method, used when the shift restarts. | Interfaces |
| 6 | At least 6 own classes, no single class that does everything | 11 classes: `ShiftTimer`, `HudView`, `PlayerController`, `CharacterStats`, `Interactable`, `HealthPickup`, `TrapHazard`, `MovingHazard`, `DeliveryZone`, `GameManager`, `CameraFollow` | Movement and health, character data, touch effects, shift rules, timing, on-screen display and the camera are kept in separate classes. | Single responsibility |
