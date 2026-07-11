/*
===============================================================================================
 BEGINNER'S FILE GUIDE  (annotation -- comments only; no code changed)
===============================================================================================
WHAT THIS TASK IS
-----------------
A multiple-object-tracking / keep-track task: a TARGET is shown, then among moving
distractors the subject must keep track of it and select it. Uses Pac-Man-style animated
objects.

Trial states: InitTrial -> DisplayTarget -> DisplayDistractors -> Play -> ITI

FILE ROLES (same 3-file pattern as every task -- see EffortControl for the fully-annotated
reference, and docs/06_ANATOMY_OF_A_TASK.md):
  KeepTrack_Namespace.cs  -- data defs (TaskDef/BlockDef/TrialDef/StimDef subclasses).
  KeepTrack_TaskLevel.cs  -- per-block setup + summary/report hooks + BlockData columns.
  KeepTrack_TrialLevel.cs -- the trial state machine (DefineControlLevel) + TrialData columns.

THIS FILE: the data definitions.
===============================================================================================
*/
using USE_StimulusManagement;
using USE_Def_Namespace;
using UnityEngine;


namespace KeepTrack_Namespace
{
    public class KeepTrack_TaskDef : TaskDef
    {
        public float ColorChangeDuration;
        public Vector3 CorrectSelectionColor;
        public Vector3 IncorrectSelectionColor;
    }

    public class KeepTrack_BlockDef : BlockDef
    {
    }

    public class KeepTrack_TrialDef : TrialDef
    {
        public int[] TrialObjectIndices; //Where you will specify the ObjectNames you wish to use in the trial
        public float DisplayTargetDuration;
        public float DisplayDistractorsDuration;
    }

    public class KeepTrack_StimDef : StimDef
    {
    }

}