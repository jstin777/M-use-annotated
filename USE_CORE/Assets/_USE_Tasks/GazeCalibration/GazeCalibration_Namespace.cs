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
The eye-tracker CALIBRATION 'task' (not a behavioral paradigm). The subject fixates a
target that shrinks at each screen location; gaze samples are collected and a calibration is
computed and confirmed. It runs as a real task so it can reuse the framework, and is invoked
by the session's gaze-calibration states and the GazeCalibrationController.

Trial states: Init -> Blink -> Shrink -> CollectData -> Reward -> ApplyCalibration -> ConfirmResults -> ITI

FILE ROLES (same 3-file pattern as every task -- see EffortControl for the fully-annotated
reference, and docs/06_ANATOMY_OF_A_TASK.md):
  GazeCalibration_Namespace.cs  -- data defs (TaskDef/BlockDef/TrialDef/StimDef subclasses).
  GazeCalibration_TaskLevel.cs  -- per-block setup + summary/report hooks + BlockData columns.
  GazeCalibration_TrialLevel.cs -- the trial state machine (DefineControlLevel) + TrialData columns.

THIS FILE: the data definitions.
===============================================================================================
*/
using System;
using System.Collections.Generic;
using UnityEngine;
using USE_StimulusManagement;
using USE_Def_Namespace;


namespace GazeCalibration_Namespace
{
    public class GazeCalibration_TaskDef : TaskDef
    {
        public string RewardStructure = "PerPoint";
        public int AcceptableDistance_Pixels = 500;
    }

    public class GazeCalibration_BlockDef : BlockDef
    {
        public float[] CalibPointsInset;
        public float MaxCircleScale;
        public float MinCircleScale;
        public float ShrinkDuration;

        public override void GenerateTrialDefsFromBlockDef()
        {
            TrialDefs = new List<GazeCalibration_TrialDef>().ConvertAll(x => (TrialDef)x);

            GazeCalibration_TrialDef td = new GazeCalibration_TrialDef();
            td.NumPulses = NumPulses;
            td.PulseSize = PulseSize;
            td.CalibPointsInset = CalibPointsInset;
            td.MaxCircleScale = MaxCircleScale;
            td.MinCircleScale = MinCircleScale;
            td.ShrinkDuration = ShrinkDuration;

            TrialDefs.Add(td);
        }
    }

    public class GazeCalibration_TrialDef : TrialDef
    {
        public float[] CalibPointsInset = new float[] {0.15f, 0.15f};
        public float MaxCircleScale = 0.075f;
        public float MinCircleScale = 0.015f;
        public float ShrinkDuration = 1.5f;
    }

    public class GazeCalibration_StimDef : StimDef
    {

    }

}