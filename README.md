Documentation for EVI.
(This package only works with meta quest headsets. Tested on a quest 3s, havent tested on a quest3, quest 2, or more.)
(Unity version (NOT OPTIONAL) 2021.3.16f)

To use the package, go into your unity project, window > package manager > add from git url > git@github.com:Prodiacy/Easy-Vr-Inputs.git

At the top of your script put "using EVI;"

Button Holding Inputs:

Left.TriggerHold()
Left.GripHold()
Left.XHold()
Left.YHold()
Left.MenuHold()
Left.JoyStickHold()
(Same for Right Controller, but X and Y are AHold() and BHold(), and there is no Menu button)

Button Pressing Inputs:
Left.TriggerPress()
Left.GripPress()
Left.XPress()
Left.YPress()
Left.MenuPress()
Left.JoyStickPress()
(Same for Right Controller, but X and Y are APress() and BPress(), and there is no Menu button)

Button Release Inputs:
Left.TriggerUp()
Left.GripUp()
Left.XUp()
Left.YUp()
Left.MenuUp()
Left.JoyStickUp()
(Same for Right Controller, but X and Y are AUp() and BUp(), and there is no Menu button)

Button Float Values:
Left.TriggerValue()
Left.GripValue()
(Same for the Right COntroller)

Joystick Inputs:
Left.Stick() (this returns a vector2, NOT a bool like the rest.)
(Same for Right Controller)

Press and Up only return true for one frame, so call them in Update() (not FixedUpdate()), and only once per button per frame.

Current version 0.1.3
