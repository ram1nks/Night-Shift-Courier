# Night Shift Courier

**Night Shift Courier** is a 3D arcade courier prototype built in Unity 6.3 (URP) where you guide a night-shift delivery courier down a neighborhood street to reach the Post Office. Along the route, you must avoid solid trash can obstacles that drain your stamina while collecting energy bottles and roadside mushrooms to stay alive and complete your shift.

## Roles
- **main character** = `PlayerController` (`Player` — Night Courier)
- **protected value** = `Health` (guarded property clamping `currentHealth` between `0` and `MaxHealth`)
- **decreases it** = `TrapHazard` (`Hazard_01`–`03` trash cans via `OnCollisionEnter`)
- **increases it** = `HealthPickup` (`Pickup_01`–`03` bottles and mushroom via `OnTriggerEnter`)
- **data class** = `CharacterStats` (plain C# class holding private `characterName`, `moveSpeed`, and `maxHealth` fields)

## Controls
- **W / S** or **Up / Down Arrows:** Move forward / backward
- **A / D** or **Left / Right Arrows:** Rotate left / right
