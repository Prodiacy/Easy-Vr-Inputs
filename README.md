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
Grip Detections:
if(Left.Grip())
{

}
if(Right.Grip())
{

}
X Y B A Button Detection:
if(Left.XButton())
{

}
if(Left.YButton())
{

}
if(Right.AButton())
{

}
if(Right.BButton())
{

}

Current version 0.1.1
