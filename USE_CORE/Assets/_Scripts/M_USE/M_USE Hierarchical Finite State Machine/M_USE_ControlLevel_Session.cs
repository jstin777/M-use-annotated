/*
MIT License

Copyright (c) 2023 Multitask - Unified - Suite -for-Expts

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files(the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and / or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/


/*
===============================================================================================
 BEGINNER'S FILE GUIDE  (annotation -- comments only; no code changed)
===============================================================================================
This file looks empty, but it is load-bearing. The line
    ": ControlLevel_Session_Template"  means  "inherits from" --
this class IS the generic session engine (defined in USE_ExperimentTemplate_Session.cs),
with nothing added or changed.

Why does it exist at all? Unity will only attach a script to a scene object when the FILE
name matches the CLASS name, so the template class (whose file is named
USE_ExperimentTemplate_Session.cs) cannot be placed in a scene directly. This small,
correctly-named subclass gives Unity an attachable component.

And it is attached: an object in the master scene (_USE_Session/_TaskSelection.unity)
references this script (verified via the script's GUID in that scene file). That attachment
is what boots the whole experiment -- Unity calls Awake() on it (inherited from
ControlLevel in USE_States.cs), which initializes the Session control level, whose
isMainLevel frame loop then drives everything else in M-USE.
===============================================================================================
*/
using USE_ExperimentTemplate_Session;

public class M_USE_ControlLevel_Session : ControlLevel_Session_Template
{

}