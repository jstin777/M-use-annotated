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
WHAT THIS TASK IS
-----------------
A DEMO / TEST task, not a behavioral paradigm: it cycles stimulus GROUPS on and off to
demonstrate (and let developers verify) the StimGroup show/hide machinery. Useful to read as
a minimal example of manipulating stimuli across states.

Trial states: StartScreen -> SetGroupAActive -> SetGroupBActiveAndInactive -> SetGroupC_Stim0Active -> SetGroupC_Stim1ActiveAndInactive -> SetGroupsAandCInactive

FILE ROLES (same 3-file pattern as every task -- see EffortControl for the fully-annotated
reference, and docs/06_ANATOMY_OF_A_TASK.md):
  StimHandling_Namespace.cs  -- data defs (TaskDef/BlockDef/TrialDef/StimDef subclasses).
  StimHandling_TaskLevel.cs  -- per-block setup + summary/report hooks + BlockData columns.
  StimHandling_TrialLevel.cs -- the trial state machine (DefineControlLevel) + TrialData columns.

THIS FILE: the data definitions.
===============================================================================================
*/
using UnityEngine;
using USE_Def_Namespace;
using USE_StimulusManagement;

namespace StimHandling_Namespace
{
    public class StimHandling_TaskDef : TaskDef
    {
    
    }

    public class StimHandling_BlockDef : BlockDef
    {
    
    }

    public class StimHandling_TrialDef : TrialDef
    {
        public string TrialName;
        public int TrialCode;
        public int Context;
        public int[] GroupAIndices;
        public int[] GroupBIndices;
        public int[] GroupCIndices;
        public Vector3[] GroupALocations;
        public Vector3[] GroupBLocations;
        public Vector3[] GroupCLocations;
    }

    public class StimHandling_StimDef : StimDef
    {
    
    }
}