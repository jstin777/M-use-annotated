/*
===============================================================================================
 BEGINNER'S FILE GUIDE  (annotation -- comments only; no code changed)
===============================================================================================
WHAT THIS TASK IS
-----------------
An 'endless runner' game-like task: the player character runs forward and the subject steers
(via movement circles) to collect target FRUIT items and avoid others, with score and
celebration feedback. The most game-engine-heavy task -- most files are managers for the
floor, items, player, camera, audio, and scoring rather than experiment logic.

Trial states: InitTrial -> Setup -> Play -> Celebration -> ITI

FILE ROLES (same 3-file pattern as every task -- see EffortControl for the fully-annotated
reference, and docs/06_ANATOMY_OF_A_TASK.md). This task also has several HELPER files (listed
below) because it is more game-like than the others:
  FruitRunner_Namespace.cs  -- data defs (TaskDef/BlockDef/TrialDef/StimDef subclasses).
  FruitRunner_TaskLevel.cs  -- per-block setup + summary/report hooks + BlockData columns.
  FruitRunner_TrialLevel.cs -- the trial state machine (DefineControlLevel) + TrialData columns.

THIS FILE: the data definitions.
===============================================================================================
*/
using System;
using System.Collections.Generic;
using UnityEngine;
using USE_StimulusManagement;
using USE_Def_Namespace;
using USE_ExperimentTemplate_Classes;


namespace FruitRunner_Namespace
{
    public class FruitRunner_TaskDef : TaskDef
    {
    }

    public class FruitRunner_BlockDef : BlockDef
    {
        public float FogStrength;
    }

    public class FruitRunner_TrialDef : TrialDef
    {
        public int[] TrialStimIndices; //indices of the stim for the trial 
        public Reward[][] ProbabilisticTokenReward; //Maps to trialStimIndices

        public int[][] TrialGroup_InSpawnOrder; //Trial stim indices in spawn order. Blockade is -1. 
        public string[][] TrialStimGeneralPositions; //Left, Middle, Right. Mapped to TrialGroup_InSpawnOrder.

        public int NumGroups;

        public int BlockadeTokenLoss;
        public int BananaTokenGain; //Token reward for when using the banana prefab instead of quaddle. 

        public float FloorMovementSpeed;
        public float FloorTileLength;
        public bool AllowItemPickupAnimations; //Happy and sad animations for when they go over a quaddle.
        public string SkyboxName;

        public bool ShowUI;

        public bool StimFacingCamera;

        public bool SkipCelebrationState;
    }

    public class FruitRunner_StimDef : StimDef
    {
        public string QuaddleFeedbackType;
    }
}