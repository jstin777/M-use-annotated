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

THIS FILE: block-level logic and summary reporting.
===============================================================================================
*/
using USE_ExperimentTemplate_Task;
using AudioVisual_Namespace;
using UnityEngine;
using System.Collections.Specialized;


public class AudioVisual_TaskLevel : ControlLevel_Task_Template
{
    AudioVisual_BlockDef CurrentBlock => GetCurrentBlockDef<AudioVisual_BlockDef>();
    AudioVisual_TrialLevel trialLevel;

    [HideInInspector] public int TrialsCompleted_Task;
    [HideInInspector] public int TrialsCorrect_Task;
    [HideInInspector] public int TokenBarCompletions_Task;



    public override void DefineControlLevel()
    {
        trialLevel = (AudioVisual_TrialLevel) TrialLevel;

        CurrentBlockString = "";
        DefineBlockData();

        Session.HumanStartPanel.AddTaskDisplayName(TaskName, "Audio Visual");
        Session.HumanStartPanel.AddTaskInstructions(TaskName, "Select the correct object based on the sound frequency you hear!");

        RunBlock.AddSpecificInitializationMethod(() =>
        {
            SetSkyBox(CurrentBlock.ContextName.Trim());
            SetBlockSummaryString();
            trialLevel.ResetBlockVariables();
        });
    }


    public override void SetTaskSummaryString()
    {
        CurrentTaskSummaryString.Clear();
        base.SetTaskSummaryString();
        CurrentTaskSummaryString.Append($"\t<b># TbFilled:</b> {TokenBarCompletions_Task}");
    }


    public override OrderedDictionary GetTaskSummaryData()
    {
        OrderedDictionary data = base.GetTaskSummaryData();
        data["Trials Correct"] = TrialsCorrect_Task;
        data["TokenBar Completions"] = TokenBarCompletions_Task;

        return data;
    }

    public override OrderedDictionary GetTaskResultsData()
    {
        OrderedDictionary data = base.GetTaskResultsData();
        data["Trials Completed"] = TrialsCompleted_Task;
        data["Trials Correct"] = TrialsCorrect_Task;
        data["TokenBar Completions"] = TokenBarCompletions_Task;

        return data;
    }

    private void DefineBlockData()
    {
        BlockData.AddDatum("BlockName", () => CurrentBlock.BlockName);
        BlockData.AddDatum("BlockCount", () => CurrentBlock.BlockCount);
        BlockData.AddDatum("ContextName", () => CurrentBlock.ContextName);

        BlockData.AddDatum("NumCorrect", () => trialLevel.NumCorrect_Block);

        BlockData.AddDatum("TokenBarCompletions", () => trialLevel.NumTbCompletions_Block);
        BlockData.AddDatum("TimeToChoice", () => trialLevel.AvgTimeToChoice_Block);
        BlockData.AddDatum("TimeToCompletion", () => trialLevel.TimeToCompletion_Block);
    }

    public override void SetBlockSummaryString()
    {
        CurrentBlockString = "";
        CurrentBlockSummaryString.Clear();

        CurrentBlockString =
                "\nCorrect: " + trialLevel.NumCorrect_Block +
                "\nTbCompletions: " + trialLevel.NumTbCompletions_Block +
                "\nAvgTimeToChoice: " + trialLevel.AvgTimeToChoice_Block.ToString("0.00") + "s" +
                "\nTimeToCompletion: " + trialLevel.TimeToCompletion_Block.ToString("0.00") + "s" +
                "\nReward Pulses: " + NumRewardPulses_InBlock;


        ////Add CurrentBlockString if block wasn't aborted:
        if (trialLevel.AbortCode == 0)
            CurrentBlockSummaryString.AppendLine(CurrentBlockString.ToString());
    }


}