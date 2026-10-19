Documentation for EVI.
(This package only works with meta quest headsets. Tested on a quest 3s, havent tested on a quest3, quest 2, or more.)
(Unity version (NOT OPTIONAL) 2021.3.16f)

To use the package, go into your unity project, window > package manager > add from git url > git@github.com:Prodiacy/Easy-Vr-Inputs.git

At the top of your script put "using EVI;"

Left hand inputs:
if(Left.Trigger())
{

}
Right hand inputs:
if(Right.Trigger())
{

}

The only input detections i currently have in the package is Triggers. 
I will soon add Grip Detection, X Y A B Button detections, and joystick detections.
