/*
===============================================================================================
 BEGINNER'S FILE GUIDE  (annotation -- comments only; no code changed)
===============================================================================================
WHAT THIS TASK IS
-----------------
An audio-visual task: options are displayed, an audio cue is played, and after a wait the
subject chooses -- used for audio-visual association / matching paradigms.

Trial states: InitTrial -> Preparation -> DisplayOptions -> PlayAudio -> WaitPeriod -> PlayerChoice -> Feedback -> ITI

FILE ROLES (same 3-file pattern as every task -- see EffortControl for the fully-annotated
reference, and docs/06_ANATOMY_OF_A_TASK.md):
  AudioVisual_Namespace.cs  -- data defs (TaskDef/BlockDef/TrialDef/StimDef subclasses).
  AudioVisual_TaskLevel.cs  -- per-block setup + summary/report hooks + BlockData columns.
  AudioVisual_TrialLevel.cs -- the trial state machine (DefineControlLevel) + TrialData columns.

THIS FILE: the data definitions.
===============================================================================================
*/
using System;
using System.Collections.Generic;
using UnityEngine;
using USE_StimulusManagement;
using USE_Def_Namespace;

namespace AudioVisual_Namespace
{
    public class AudioVisual_TaskDef : TaskDef
    {
    }

    public class AudioVisual_BlockDef : BlockDef
    {
    }

    public class AudioVisual_TrialDef : TrialDef
    {
        public string AudioClipName;
        public string CorrectObject;
        public float AudioClipLength;
        public bool ShowTextFeedback;

        public string WaitCueIcon;
        public float WaitCueSize;
        public float[] WaitCueColor;

        public string LeftObjectIcon;
        public float LeftObjectSize;
        public Vector3 LeftObjectPos;
        public float[] LeftObjectColor;

        public string RightObjectIcon;
        public float RightObjectSize;
        public Vector3 RightObjectPos;
        public float[] RightObjectColor;


        public float PreparationDuration;
        public float DisplayOptionsDuration;
        public float WaitPeriodDuration;
        public float ChoiceDuration;
        public float FeedbackDuration;
        public float ItiDuration;

    }

    public class AudioVisual_StimDef : StimDef
    {
    }
}