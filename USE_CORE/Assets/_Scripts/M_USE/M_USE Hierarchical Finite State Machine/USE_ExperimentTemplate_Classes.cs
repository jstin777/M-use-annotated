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
Two tiny shared "data classes" -- classes that just carry a few values and have essentially no
behavior. They live in their own namespace (USE_ExperimentTemplate_Classes) so that any level
or task can use them by adding "using USE_ExperimentTemplate_Classes;" at the top of a file.
===============================================================================================
*/
using UnityEngine;

namespace USE_ExperimentTemplate_Classes 
{
    // EventCode -- one entry from a task's event-code config file. Event codes are small integers
    // sent to neural-recording hardware at meaningful moments (stimulus on, choice made, reward
    // delivered...) so neural data can later be aligned with behavior. A code is either a single
    // fixed Value or a Range of values: GetRangedValue(n) returns the n-th code within the range,
    // clamping at the top of the range (with a warning) if n is too large.
    public class EventCode
    {
        public int? Value;
        public int[] Range;
        public string Description;

        public int GetRangedValue(int position)
        {
            int newVal = Range[0] + position - 1;
            if (newVal <= Range[1])
                Value = newVal;
            else
            {
                Value = Range[1];
                Debug.LogWarning("Attempted to provide value of " + position + " to event code but this exceeds the maximum range.");
            }

            return Value.Value;
        }
    }
    
    
    // Reward -- a reward specification: how many reward units to deliver (NumReward -- e.g. drops
    // of juice or points) and the Probability (0 to 1) that the reward is delivered at all.
    // * Directly relevant to your planned Risk Aversion task: probabilistic reward is already a
    //   built-in concept in M-USE. A "risky option" is essentially a Reward with Probability < 1
    //   and a larger NumReward, versus a "safe option" with Probability = 1 and a smaller one.
    public class Reward
    {
        public int NumReward;
        public float Probability;
    }
}
