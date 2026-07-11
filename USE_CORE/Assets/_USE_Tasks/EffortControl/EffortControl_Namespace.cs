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
WHAT THIS FILE IS
-----------------
The "_Namespace" file of the EffortControl task = its DATA DEFINITIONS. Every task has one.
Here the task subclasses the four framework "Def" base classes (from USE_Def_Namespace.cs +
USE_StimulusManagement.cs) to add its own fields:

  EffortControl_TaskDef   : (empty here) -- task-wide settings; inherits TaskDef's fields.
  EffortControl_BlockDef  : per-block settings PLUS the logic that turns a block into trials.
  EffortControl_TrialDef  : per-trial settings -- one row of the TrialDef config file.
  EffortControl_StimDef   : (empty here) -- per-stimulus settings; inherits StimDef.

EffortControl is a two-option CHOICE task: each trial shows a LEFT and a RIGHT balloon, each
with an EFFORT cost (NumClicks* = how many clicks to inflate it) and a REWARD (NumCoins* =
tokens earned). The subject picks a side, trading effort against reward. Read the field names
below as the knobs of that trade-off.

>>> WHY THIS IS YOUR RISK AVERSION TEMPLATE <<<
Risk Aversion is ALSO a two-option choice, but the axes are "safe vs risky" instead of
"effort vs reward". So your RiskAversion_TrialDef would replace these fields with, e.g.:
    SafeMagnitude, SafeProbability (=1), RiskyMagnitude, RiskyProbability (<1),
    SafeSide ("Left"/"Right")   -- and reuse this exact Def structure.
GenerateTrialDefsFromBlockDef (below) shows how a block spec is expanded into many trials --
you would copy this pattern, carrying your fields onto each generated trial.
===============================================================================================
*/
using System.Collections.Generic;
using UnityEngine;
using USE_Def_Namespace;
using USE_StimulusManagement;


namespace EffortControl_Namespace
{
    public class EffortControl_TaskDef : TaskDef
    {
    }

    // The per-block settings. The Num*Left/Num*Right fields describe the two options for the
    // block; GenerateTrialDefsFromBlockDef stamps them onto each trial. For Risk Aversion these
    // would become your safe/risky magnitudes and probabilities.
    public class EffortControl_BlockDef : BlockDef
    {
        public int NumClicksLeft;
        public int NumClicksRight;
        public int NumCoinsLeft;
        public int NumCoinsRight;
        public int NumPulsesLeft;
        public int NumPulsesRight;
        public int PulseSizeLeft;
        public int PulseSizeRight;
        public int ClicksPerOutline;

        public bool TokensInMiddleOfOutlines;
        

        // Called by the framework when a block's trials are defined by the BLOCK (not listed
        // individually in a TrialDef file). It builds NumTrials TrialDefs, copying this block's
        // option values onto each. Copy this method's shape for Risk Aversion, carrying your own
        // fields onto each generated trial.
        public override void GenerateTrialDefsFromBlockDef()
        {
            //pick # of trials from minmax
            if (RandomMinMaxTrials != null)
            {
                MaxTrials = RandomNumGenerator.Next(RandomMinMaxTrials[0], RandomMinMaxTrials[1]);
                MinTrials = RandomMinMaxTrials[0];
            }
            else if (MinMaxTrials != null)
            {
                MaxTrials = MinMaxTrials[1];
                MinTrials = MinMaxTrials[0];
            }

            if(RandomMinTrialDuration != null)
            {
                int lowestPossibleDuration = (int)(RandomMinTrialDuration[0] * 100);
                int highestPossibleDuration = (int)(RandomMinTrialDuration[1] * 100);
                MinTrialDuration = (RandomNumGenerator.Next(lowestPossibleDuration, highestPossibleDuration)) / 100;
            }
            TrialDefs = new List<EffortControl_TrialDef>().ConvertAll(x => (TrialDef)x);

            for (int iTrial = 0; iTrial < NumTrials; iTrial++) 
            {
                EffortControl_TrialDef td = new EffortControl_TrialDef();
                td.BlockName = BlockName;
                td.ContextName = ContextName;
                td.TokensInMiddleOfOutlines = TokensInMiddleOfOutlines;
                td.NumClicksLeft = NumClicksLeft;
                td.NumClicksRight = NumClicksRight;
                td.NumCoinsLeft = NumCoinsLeft;
                td.NumCoinsRight = NumCoinsRight;
                td.NumPulsesLeft = NumPulsesLeft;
                td.NumPulsesRight = NumPulsesRight;
                td.PulseSizeLeft = PulseSizeLeft;
                td.PulseSizeRight = PulseSizeRight;
                td.ClicksPerOutline = ClicksPerOutline;
                td.DifficultyLevel = DifficultyLevel;
                td.PosStep = PosStep;
                td.NegStep = NegStep;
                td.TrialDefSelectionStyle = TrialDefSelectionStyle;
                td.MaxDiffLevel = MaxDiffLevel;
                td.AvgDiffLevel = AvgDiffLevel;
                td.DiffLevelJitter = DiffLevelJitter;
                td.NumReversalsUntilTerm = NumReversalsUntilTerm;
                td.MinTrialsBeforeTermProcedure = MinTrialsBeforeTermProcedure;
                td.TerminationWindowSize = TerminationWindowSize;
                td.MinTrialDuration = MinTrialDuration;
                TrialDefs.Add(td);
            }
        }
        
        // The other path: when trials ARE listed individually in a TrialDef file, this fills in the
        // block-level fields the per-trial rows do not specify.
        public override void AddToTrialDefsFromBlockDef()
        {
            MaxTrials = TrialDefs.Count;

            for (int iTrial = 0; iTrial < TrialDefs.Count; iTrial++)
            {
                EffortControl_TrialDef td = (EffortControl_TrialDef)TrialDefs[iTrial];
                td.ContextName = ContextName;
                td.TrialDefSelectionStyle = TrialDefSelectionStyle;
                td.MaxDiffLevel = MaxDiffLevel;
                td.AvgDiffLevel = AvgDiffLevel;
                td.DiffLevelJitter = DiffLevelJitter;
                td.NumReversalsUntilTerm = NumReversalsUntilTerm;
                td.MinTrialsBeforeTermProcedure = MinTrialsBeforeTermProcedure;
                td.TerminationWindowSize = TerminationWindowSize;

                TrialDefs[iTrial] = td;
            }
        }
    }

    // One trial = one row of the TrialDef config file. These fields (plus the inherited TrialDef
    // fields like TrialID, BlockCount, ContextName) fully specify a single trial. For Risk
    // Aversion: SafeMag/SafeProb/RiskyMag/RiskyProb/SafeSide etc.
    public class EffortControl_TrialDef : TrialDef
    {
        public int NumClicksLeft;
        public int NumClicksRight;
        public int NumCoinsLeft;
        public int NumCoinsRight;
        public int NumPulsesLeft;
        public int NumPulsesRight;
        public int PulseSizeLeft;
        public int PulseSizeRight;
        public int ClicksPerOutline;
        public bool TokensInMiddleOfOutlines;


    }

    public class EffortControl_StimDef : StimDef
    {    
    }
}