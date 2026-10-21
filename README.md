Documentation for EVI.
(This package only works with meta quest headsets. Tested on a quest 3s, havent tested on a quest3, quest 2, or more.)
(Unity version (NOT OPTIONAL) 2021.3.16f)

To use the package, go into your unity project, window > package manager > add from git url > git@github.com:Prodiacy/Easy-Vr-Inputs.git

At the top of your script put "using EVI;"

Button Holding Inputs:

Left.TriggerHold()
Left.GripHold()
Left.XButtonHold()
Left.YButtonHold()
Left.MenuButtonHold()
Left.JoyStickHold()
(Same for Right Controller just remove hold at the end)

Button Pressing Inputs:
Left.TriggerPress()
Left.GripPress()
Left.XButtonPress()
Left.YButtonPress()
Left.MenuButtonPress()
Left.JoyStickPress()
(Same for right controller)

Joystick Inputs:
Left.Stick() (this returns a vector2, NOT a bool like the rest.)
(Same for Right Controller)

Current version 0.1.2
