Required Notice: Copyright 2026 Prodiacy (https://github.com/Prodiacy)

# Easy VR Inputs
Easy VR Inputs, EVI, exists to make detecting vr inputs on quest and hopefully other headsets easier.

### Compatibility Meta/Oculus
Quest 3S = 🟢
Quest 3 = 🟢
Quest 2 = 🟡 (Not tested)
Quest Pro = 🟡 (Not tested)
Quest 1 = 🟡 (Not tested)
Oculus Rift S = 🟡 (Not tested)
Oculus Rift CV1 = 🟡 (Not tested)
Oculus Go = 🔴 (3DOF single controller)

### Valve & SteamVR
Valve Index = 🟡 (Not tested — `Left.Menu` opens SteamVR instead)
Bigscreen Beyond = 🟡 (Not tested — requires Index Controllers)
PlayStation VR2 (PC Adapter) = 🟡 (Not tested)
HTC Vive / Vive Pro = 🔴 (Missing thumbsticks & face buttons)

### Installation

Open your unity project you want to install the package to.

<table>
<tr>
<td>Click window</td>
<td><img width="213" height="63" alt="image" src="https://github.com/user-attachments/assets/863e6dcf-3f94-4d99-800d-e167bc2f7fd3" /></td>
</tr>
</table>

<table>
<tr>
<td>Click Package Manager</td>
<td><img width="370" height="150" alt="image" src="https://github.com/user-attachments/assets/f7beb6a4-8e88-4826-8f3b-6e6d7c01965d" /></td>
</tr>
</table>

<table>
<tr>
<td>In the top left corner, click the plus</td>
<td><img width="176" height="150" alt="image" src="https://github.com/user-attachments/assets/24619c2f-9b8d-4c7c-bab1-c7479fd8de6e" /></td>
</tr>
</table>

<table>
<tr>
<td>Click add from git URL</td>
<td><img width="198" height="150" alt="image" src="https://github.com/user-attachments/assets/4884152c-a0a7-4153-b71f-bd69122f1dec" /></td>
</tr>
</table>

Enter this inside the dropdown box 
```
https://github.com/Prodiacy/Easy-Vr-Inputs.git
```

Once all of those steps are completed in order open up your script or make a script that will be the one detecting inputs.

At the very top of your chosen script paste 
```
using EVI;
```

<table>
<tr>
<td></td>
<td><img width="281" height="97" alt="image" src="https://github.com/user-attachments/assets/7d3d07b2-dca1-4efc-a615-3295ed3da7dd" /></td>
</tr>
</table>

### Features

#### Button Inputs

Button inputs are split into two types: `Hold()` and `Up()`.

**Hold Inputs**

These return `true` while the button is being held.

Left Controller:
```csharp
Left.TriggerHold()
Left.GripHold()
Left.XHold()
Left.YHold()
Left.MenuHold()
Left.JoyStickHold()
```

Right Controller:
```csharp
Right.TriggerHold()
Right.GripHold()
Right.AHold()
Right.BHold()
Right.JoyStickHold()
```

**Button Release Inputs**

These return `true` for one frame when the button is released.

Left Controller:
```csharp
Left.TriggerUp()
Left.GripUp()
Left.XUp()
Left.YUp()
Left.MenuUp()
Left.JoyStickUp()
```

Right Controller:
```csharp
Right.TriggerUp()
Right.GripUp()
Right.AUp()
Right.BUp()
Right.JoyStickUp()
```

**Important:** `Hold()` and `Up()` inputs return `true` for only one frame when their respective input condition is met. Call them inside `Update()`, NOT `FixedUpdate()`. Also, call each input only once per button per frame.

#### Button Float Values

These return a float value representing how much the trigger or grip is being pressed.

Left Controller:
```csharp
Left.TriggerValue()
Left.GripValue()
```

Right Controller:
```csharp
Right.TriggerValue()
Right.GripValue()
```

#### Joystick Inputs

These return a `Vector2` representing the joystick's X and Y axis values, NOT a `bool` like the other button inputs.

Left Controller:
```csharp
Left.Stick()
```

Right Controller:
```csharp
Right.Stick()
```

#### Notes
The right controller uses `AHold()` and `BHold()` instead of `XHold()` and `YHold()`.
The right controller does not have a `Menu` button input.
`Stick()` returns a `Vector2`, while the other button inputs return `bool` values.
I literally only tested this on 2021.3.16f unity editor. Im unsure whether it'll work on other editor versions. Give it a try though
