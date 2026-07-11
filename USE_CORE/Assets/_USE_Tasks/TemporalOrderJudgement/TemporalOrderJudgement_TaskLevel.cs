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
A temporal-order-judgement task: two (or more) stimuli appear with small timing offsets
and the subject reports which came first -- a psychophysics paradigm for perceived timing.

Trial states: InitTrial -> FixationCross -> Display -> PostDisplayDelay -> Response -> Feedback

FILE ROLES (same 3-file pattern as every task -- see EffortControl for the fully-annotated
reference, and docs/06_ANATOMY_OF_A_TASK.md):
  TemporalOrderJudgement_Namespace.cs  -- data defs (TaskDef/BlockDef/TrialDef/StimDef subclasses).
  TemporalOrderJudgement_TaskLevel.cs  -- per-block setup + summary/report hooks + BlockData columns.
  TemporalOrderJudgement_TrialLevel.cs -- the trial state machine (DefineControlLevel) + TrialData columns.

THIS FILE: block-level logic and summary reporting.
===============================================================================================
*/
using USE_Settings;
using USE_StimulusManagement;
using USE_ExperimentTemplate_Task;
using TemporalOrderJudgement_Namespace;
using UnityEngine;


public class TemporalOrderJudgement_TaskLevel : ControlLevel_Task_Template
{
    TemporalOrderJudgement_BlockDef CurrentBlock => GetCurrentBlockDef<TemporalOrderJudgement_BlockDef>();
    TemporalOrderJudgement_TrialLevel trialLevel;


    public override void DefineControlLevel()
    {
        trialLevel = (TemporalOrderJudgement_TrialLevel)TrialLevel;

        Session.HumanStartPanel.AddTaskDisplayName(TaskName, "Temporal Judgement");
        Session.HumanStartPanel.AddTaskInstructions(TaskName, "Marcus put your instructions here!");

        RunBlock.AddSpecificInitializationMethod(() =>
        {
            SetSkyBox(CurrentBlock.ContextName);
        });

    }


}