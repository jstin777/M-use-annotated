# Building a Risk Aversion Task — Step-by-Step Blueprint

*A thorough plan for adding a new **Risk Aversion** task to M-USE. This is a **blueprint, not
finished code** — it tells you exactly what to create, where, and why, so you can build it
yourself and understand every piece. It assumes you've read
[06_ANATOMY_OF_A_TASK.md](06_ANATOMY_OF_A_TASK.md) (the EffortControl dissection).*

---

## 1. What we're building

A **Risk Aversion** task: each trial the subject chooses between two options:
- a **SAFE** option — a certain reward (magnitude `M_safe`, probability **1**), and
- a **RISKY** option — a probabilistic reward (magnitude `M_risky` > `M_safe`, probability
  `p_risky` < 1; nothing otherwise).

Across many trials (varying the magnitudes/probabilities) you measure the subject's **risk
preference** — do they prefer the sure thing or the gamble, and how does that change as the
gamble's expected value changes?

**Why EffortControl is the template:** it's already a two-option choice task with per-side
values, choice recording, and reward. You keep its skeleton and swap "effort vs reward" for
"safe vs risky." Where EffortControl has an *effort* (inflate) phase, you insert an *outcome*
phase that resolves the gamble.

---

## 2. Which task to copy from, and the honest options

**Best template: EffortControl** (fully annotated, two-option choice, clean).
Also worth skimming for patterns: `FlexLearning` and `VisualSearch` (selection + token reward,
simpler than EffortControl since they have no second effort phase).

**Two ways to start the files:**
- **Recommended — the wizard** (`USE → Create Task Scripts`): generates correctly-named,
  correctly-registered empty task files you then fill in. Safe and canonical.
- Copy-by-hand from EffortControl: faster to get working code, but you must rename the class,
  files, namespace, scene objects, and registry entry *consistently* — error-prone. If you do
  this, do it carefully and read [08_DESIGN_NOTES.md §3](08_DESIGN_NOTES.md) first.

This guide assumes the **wizard** path, then porting logic from EffortControl.

---

## 3. The proposed trial flow

Simpler than EffortControl (no effort/inflation phase):

```
 SetupTrial(framework) → InitTrial → PresentOptions → Outcome → Feedback → ITI → FinishTrial(framework)
```

| State | What happens |
|---|---|
| **InitTrial** | show the start button; wait for the subject to initiate the trial |
| **PresentOptions** | show the SAFE and RISKY options (with visual cues for magnitude & probability); wait until one is selected; record `ChoseRisky` |
| **Outcome** | if RISKY was chosen, resolve the gamble with `chooseReward(...)`; compute `RewardAmount` and `Rewarded` |
| **Feedback** | show what was won (token bar fills by `RewardAmount`; win/no-win audio) |
| **ITI** | blank inter-trial interval |

Diagram of the decision + outcome logic:
```
 PresentOptions ──choice──► ChoseRisky?
                              │           │
                          no  │           │ yes
                              ▼           ▼
                   RewardAmount =    resolve gamble:
                     M_safe          chooseReward([{M_risky, p}, {0, 1-p}])
                              │           │
                              └────► Outcome sets RewardAmount, Rewarded ──► Feedback
```

---

## 4. Files you'll create (and what goes in each)

After running the wizard for task name **`RiskAversion`**, you'll have these (the wizard also
adds the registry entry in `USE_Tasks_CustomTypes.cs`):

```
_USE_Tasks/RiskAversion/
├── RiskAversion_Namespace.cs    ← data defs — fill in TrialDef/BlockDef fields
├── RiskAversion_TaskLevel.cs    ← block setup + summaries + BlockData columns
├── RiskAversion_TrialLevel.cs   ← the trial state machine (most of your work)
├── RiskAversion.unity           ← the scene (created by "Create Task Scene")
└── Resources/                   ← put stimuli / config here
```

### 4a. `RiskAversion_Namespace.cs` — the data
Model each trial's two options. Minimum fields on `RiskAversion_TrialDef`:
```
 int   SafeMagnitude;      // certain reward (tokens) for the safe option
 int   RiskyMagnitude;     // reward if the risky gamble pays off
 float RiskyProbability;   // p that the risky option pays RiskyMagnitude (0..1)
 string SafeSide;          // "Left" or "Right" — which side is the safe option (counterbalance!)
```
Put the same fields on `RiskAversion_BlockDef` and copy them onto each trial in
`GenerateTrialDefsFromBlockDef()` (mirror EffortControl's version). Leave `TaskDef` and
`StimDef` as empty subclasses unless you need extra fields. **Keep all four subclasses** even
if empty — the framework requires them.

### 4b. `RiskAversion_TrialLevel.cs` — the behavior (your main effort)
Structure it exactly like `EffortControl_TrialLevel`:
- Convenience accessors:
  `CurrentTrial => GetCurrentTrialDef<RiskAversion_TrialDef>();` etc.
- In `DefineControlLevel()`: create the states from §3, set up a `SelectionHandler` (copy
  EffortControl's mouse/gaze setup), and wire the transitions.
- `PresentOptions`: show two selectable objects (one per side), read
  `SelectionHandler.SuccessfulChoices` to learn which side was chosen, set `ChoseRisky` by
  comparing the chosen side to `CurrentTrial.SafeSide`, and log via a `RecordChoice()` method
  (mirror `RecordChoices`/`CompareValues`).
- `Outcome`: compute the reward (see §5).
- `Feedback`: fill the token bar by `RewardAmount` (see EffortControl's `TokenFBController`
  usage) and play win/no-win audio.
- `DefineTrialData()`: declare your analysis columns (see §6).

### 4c. `RiskAversion_TaskLevel.cs` — block logic + reporting
Mirror `EffortControl_TaskLevel`: set the block context/skybox and reset counters in
`DefineControlLevel()`; declare `DefineBlockData()` columns; override
`GetTaskSummaryData()`/`GetTaskResultsData()`/`SetTaskSummaryString()` to report e.g.
**% chose risky** and **mean reward**.

---

## 5. Resolving the gamble — the one piece to get exactly right

M-USE already has probabilistic reward built in, but **read its semantics carefully**. The
Trial-level helper is:
```csharp
public int chooseReward(Reward[] rewards)   // in USE_ExperimentTemplate_Trial.cs
```
It treats the array as a **categorical distribution whose probabilities must sum to 1**: it
draws one entry at random, weighted by `Probability`, and returns that entry's `NumReward`.
It is **not** "each reward is independently delivered with its own probability."

So model the RISKY option as a **two-outcome distribution** (win vs nothing):
```csharp
// in the Outcome state:
if (ChoseRisky)
{
    Reward[] gamble = new Reward[]
    {
        new Reward { NumReward = CurrentTrial.RiskyMagnitude, Probability = CurrentTrial.RiskyProbability },
        new Reward { NumReward = 0,                           Probability = 1f - CurrentTrial.RiskyProbability },
    };
    RewardAmount = chooseReward(gamble);   // RiskyMagnitude or 0
}
else
{
    RewardAmount = CurrentTrial.SafeMagnitude;   // certain
}
Rewarded = RewardAmount > 0;
```
(`Reward` is defined in `USE_ExperimentTemplate_Classes.cs`.) The two probabilities sum to 1,
which is exactly what `chooseReward` expects — if they don't, it logs an error and rescales.

For a real reward-hardware rig, also deliver the physical reward for `RewardAmount` via the
token bar / SyncBox as EffortControl does; on a human/desktop build the token bar *is* the
reward.

---

## 6. Data you'll want to record

In `DefineTrialData()` (columns become the trial data file your analysis reads):
```csharp
TrialData.AddDatum("TrialID",         () => CurrentTrial.TrialID);
TrialData.AddDatum("SafeMagnitude",   () => CurrentTrial.SafeMagnitude);
TrialData.AddDatum("RiskyMagnitude",  () => CurrentTrial.RiskyMagnitude);
TrialData.AddDatum("RiskyProbability",() => CurrentTrial.RiskyProbability);
TrialData.AddDatum("SafeSide",        () => CurrentTrial.SafeSide);
TrialData.AddDatum("ChoseRisky",      () => ChoseRisky);
TrialData.AddDatum("RewardAmount",    () => RewardAmount);
TrialData.AddDatum("Rewarded",        () => Rewarded);
TrialData.AddDatum("ChoiceRT",        () => ChoiceReactionTime);   // if you record it
```
Derived quantity for analysis (compute offline): the risky option's **expected value** =
`RiskyMagnitude * RiskyProbability`, versus `SafeMagnitude`. Plotting P(chose risky) against
the EV difference gives you the risk-preference curve.

---

## 7. Config & stimuli

- **TrialDef config file:** a tab-delimited table, one row per trial, columns = your TrialDef
  field names (`SafeMagnitude`, `RiskyMagnitude`, `RiskyProbability`, `SafeSide`, plus the
  inherited `TrialID`, `BlockCount`…). Vary the magnitudes/probabilities across rows to sample
  the preference curve. You can generate a blank template with the
  `USE → Create Config File Templates` tool (`GenerateConfigTemplates.cs`).
- **BlockDef / SessionDef / event-code files:** copy EffortControl's as a starting point and
  edit names. Register your task in the session's `TaskMappings` (SessionDef) so it appears in
  the menu.
- **Stimuli:** two selectable objects (the safe and risky "options"). Simplest start: reuse
  simple prefabs/images and encode magnitude/probability as on-screen numbers or bar heights.
  Put images in the task's `Resources/` (or the config folder) and reference them from your
  StimDef/config, matching how EffortControl loads its balloons/coins.

---

## 8. Step-by-step checklist

1. [ ] In Unity, run **`USE → Create Task Scripts`**, name it `RiskAversion`. Wait for recompile.
2. [ ] Run **`USE → Create Task Scene`** (same name). Confirm `RiskAversion.unity`,
       `RiskAversion_Camera`, and `RiskAversion_Scripts` exist.
3. [ ] Fill in `RiskAversion_Namespace.cs`: the four fields on `TrialDef` + `BlockDef`, and
       `GenerateTrialDefsFromBlockDef()` (copy EffortControl's shape).
4. [ ] Build the trial machine in `RiskAversion_TrialLevel.cs` (states from §3; copy the
       SelectionHandler setup and `RecordChoice`/`CompareValues` pattern from EffortControl).
5. [ ] Implement the `Outcome` state with the `chooseReward` two-outcome gamble (§5).
6. [ ] Wire reward/feedback (token bar fill by `RewardAmount`, win/no-win audio).
7. [ ] Declare `DefineTrialData()` columns (§6) and `DefineBlockData()` in the TaskLevel.
8. [ ] Add stimuli to `Resources/` and reference them.
9. [ ] Create config files (TrialDef/BlockDef/SessionDef/event codes) and add `RiskAversion`
       to the session's `TaskMappings`.
10. [ ] Press Play, run a few trials, and open the trial data file — verify `ChoseRisky`,
        `RewardAmount`, `Rewarded` populate correctly, and that safe always pays `SafeMagnitude`
        while risky pays `RiskyMagnitude` at roughly rate `RiskyProbability`.
11. [ ] Counterbalance `SafeSide` across trials so side bias doesn't confound risk preference.

---

## 9. Common pitfalls (especially the Unity gotchas)

- **GUID/naming (the big one):** never rename or move the generated files by hand. If you must
  rename the task, recreate it with the wizard. See [08_DESIGN_NOTES.md §3](08_DESIGN_NOTES.md).
- **Forgetting the registry entry:** if the task doesn't appear or fails to load, check that
  `USE_Tasks_CustomTypes.cs` has the `RiskAversion` entry (the wizard adds it; don't delete the
  `//#…DO NOT DELETE#` markers).
- **`chooseReward` probabilities not summing to 1:** model risky as {win, nothing}; don't pass
  a single {win} entry expecting independent delivery (see §5).
- **Missing one of the four Def subclasses:** all of TaskDef/BlockDef/TrialDef/StimDef must
  exist even if empty.
- **Scene object names:** the camera and scripts object must be `RiskAversion_Camera` /
  `RiskAversion_Scripts` (the wizard sets these — don't rename them).
- **Config field-name typos:** config columns are matched to field names by string; a typo
  gives a runtime parse error, not a compile error. Use the template generator.
- **Side-bias confound:** always counterbalance which side is safe.

---

## 10. Where to look while building

- The reference implementation of every pattern above: **`_USE_Tasks/EffortControl/`** (fully
  annotated).
- The base classes you're extending: `USE_ExperimentTemplate_Trial.cs` (has `chooseReward`)
  and `USE_ExperimentTemplate_Task.cs`.
- Choice detection: `InputHandling/SelectionTracking.cs`.
- Reward display: `FBControllers/TokenFBController/TokenFBController.cs`.
- The probabilistic-reward primitive: `Reward` in `USE_ExperimentTemplate_Classes.cs`.

Build it incrementally — get InitTrial→PresentOptions working and logging the choice first,
then add Outcome, then Feedback. Run and check the data file at each step.
