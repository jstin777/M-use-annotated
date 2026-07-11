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
THE NEW-TASK WIZARD -- the single most useful file to understand before building your Risk
Aversion task. It adds two menu commands to the Unity Editor's top menu bar:

   USE > Create Task Scripts   -> CreateTaskScripts(taskName)
   USE > Create Task Scene     -> CreateTaskScene(taskName)

"Editor" scripts (this folder) run INSIDE the Unity Editor as tooling; they are not part of a
build. That is why moving/renaming task files by hand is dangerous but THIS tool is safe: it
does the whole job correctly.

WHAT "Create Task Scripts" DOES (run this FIRST)
------------------------------------------------
 1. Makes the folder Assets/_USE_Tasks/<TaskName>/.
 2. Copies the three script templates from Assets/ScriptTemplates, replacing the placeholder
    #TASKNAME# with your task's name, producing:
        <TaskName>_Namespace.cs   (your TaskDef/BlockDef/TrialDef/StimDef/TrialData subclasses)
        <TaskName>_TaskLevel.cs   (your block-level logic; extends ControlLevel_Task_Template)
        <TaskName>_TrialLevel.cs  (your trial-level logic; extends ControlLevel_Trial_Template)
 3. REGISTERS the task by editing _USE_Tasks/USE_Tasks_CustomTypes.cs -- it inserts a
    "using <TaskName>_Namespace;" line and a CustomTaskDictionary entry at the special
    "DO NOT DELETE THIS LINE" markers. This registration is how the Session level later
    finds your task's C# types from just its name string (see the reflection in the
    Session template). Doing this by hand is exactly the error-prone step the tool removes.

WHAT "Create Task Scene" DOES (run this SECOND, after Unity recompiles)
----------------------------------------------------------------------
 Creates <TaskName>.unity, renames its camera to "<TaskName>_Camera", makes a
 "<TaskName>_Scripts" object, and attaches your new TaskLevel + TrialLevel components to it
 (via reflection, since their types only exist after step 1 compiles). It also sets the
 standard flags (isMainLevel=false, CallDefineLevelAutomatically=false, etc.) the engine
 expects. These exact names ("<TaskName>_Camera", "<TaskName>_Scripts") are what the Session
 level's GameObject.Find calls look for at runtime -- another reason to let the tool do it.

The EditorWindow classes at the bottom are just the little pop-up boxes that ask for the
task name. docs/07_BUILD_RISK_AVERSION_TASK.md walks through using all of this end to end.
===============================================================================================
*/
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using System.IO;
using UnityEditor.SceneManagement;
using USE_ExperimentTemplate_Task;
using USE_ExperimentTemplate_Trial;

static class TaskCreation
{
    static private string TaskName,
        ScriptTemplateFolder,
        TaskLevelTemplateFile,
        TrialLevelTemplateFile,
        NameSpaceTemplateFile,
        TaskTypeTemplateFile,
        TaskTypeDefinitionFile,
        USE_TaskFolder,
        USE_TaskFolderPath,
        TaskFolder,
        UsingDirectivesEndComment,
        CustomTypesEndComment;
    static private Dictionary<string, string> TemplateStringConstants;
    static private ControlLevel_Task_Template TaskLevel;
    static private ControlLevel_Trial_Template TrialLevel;

    [MenuItem("USE/Create Task Scripts")]
    static void OpenTaskNameWindow()
    {
        TaskNameSelectionWindow.GetWindow<TaskNameSelectionWindow>();
    }

    [MenuItem("USE/Create Task Scene")]
    static void UpdateTypeReferences()
    {
        GetTaskNameForUpdating.GetWindow<GetTaskNameForUpdating>();
    }

    private static void UpdateFields(string taskName)
    {
        TaskName = taskName;
        USE_TaskFolder = "_USE_Tasks";
        USE_TaskFolderPath = "Assets/" + USE_TaskFolder;
        TaskFolder = USE_TaskFolderPath + "/" + TaskName;
        ScriptTemplateFolder = "Assets/ScriptTemplates";
        TaskLevelTemplateFile = "82-USE Scripts__Task Level-NewTaskLevel.cs.txt";
        TrialLevelTemplateFile = "82-USE Scripts__Trial Level-NewTrialLevel.cs.txt";
        NameSpaceTemplateFile = "82-USE Scripts__Task Namespace-NewTaskNamespace.cs.txt";
        TaskTypeTemplateFile = "TaskTypesDictionaryTemplate.txt";
        TaskTypeDefinitionFile = "USE_Tasks_CustomTypes.cs";
        UsingDirectivesEndComment = "//#END OF USING DIRECTIVES - DO NOT DELETE THIS LINE#";
        CustomTypesEndComment = "//#END OF CUSTOMTASKTYPES DICTIONARY - DO NOT DELETE THIS LINE#";
        TemplateStringConstants = new Dictionary<string, string>() {{"#TASKNAME#",TaskName}, {"#NOTRIM#", "\n"}};
    }
    
    // STEP 1 of making a task (menu: USE > Create Task Scripts). See the header for the full
    // sequence: create folder -> copy the 3 templates with #TASKNAME# filled in -> register the
    // task in USE_Tasks_CustomTypes.cs at the DO-NOT-DELETE markers.
    public static void CreateTaskScripts(string taskName)
    {
        UpdateFields(taskName);

        if (string.IsNullOrEmpty(taskName))
        {
            Debug.LogWarning("Attempted to create task with empty name, no further actions taken.");
            return;
        }
        else if (AssetDatabase.IsValidFolder(TaskFolder))
        {
            Debug.LogWarning("Attempted to create task with name " + TaskName + ", but a task with this name already exists, no further action taken.");
            return;
        }

        if (!AssetDatabase.IsValidFolder(USE_TaskFolderPath))
            AssetDatabase.CreateFolder("Assets", USE_TaskFolder);

        AssetDatabase.CreateFolder(USE_TaskFolderPath, TaskName);

        CreateScriptFromTemplate(ScriptTemplateFolder + "/" + NameSpaceTemplateFile,
            TaskName + "_Namespace", TaskFolder);
        CreateScriptFromTemplate(ScriptTemplateFolder + "/" + TaskLevelTemplateFile,
            TaskName + "_TaskLevel", TaskFolder);
        CreateScriptFromTemplate(ScriptTemplateFolder + "/" + TrialLevelTemplateFile,
            TaskName + "_TrialLevel", TaskFolder);

        AddToScriptFromString("using " + TaskName + "_Namespace;", TaskTypeDefinitionFile,
            USE_TaskFolderPath, UsingDirectivesEndComment);
        AddToScriptFromTemplate(ScriptTemplateFolder + "/" + TaskTypeTemplateFile, TaskTypeDefinitionFile,
            USE_TaskFolderPath, CustomTypesEndComment);
        
        AssetDatabase.Refresh();
    }

    static void CreateScriptFromTemplate(string templatePath, string scriptName, string destinationFolder)
    {
        string newScript = ReplaceConstants(File.ReadAllText(templatePath));
        string scriptPath = destinationFolder + "/" + scriptName + ".cs";
        File.WriteAllText(scriptPath, newScript);
    }

    static void AddToScriptFromTemplate(string templatePath, string scriptName, string scriptFolder,
        string editPointMarker)
    {
        string textToAdd = ReplaceConstants(File.ReadAllText(templatePath));
        AddToScriptFromString(textToAdd, scriptName, scriptFolder, editPointMarker);
    }

    static void AddToScriptFromString(string textToAdd, string scriptName, string scriptFolder,
        string editPointMarker)
    {
        string originalScript = File.ReadAllText(scriptFolder + Path.DirectorySeparatorChar + scriptName);
        string editedScript = originalScript.Replace(editPointMarker, textToAdd + "\n" + editPointMarker);
        File.WriteAllText(scriptFolder + Path.DirectorySeparatorChar+scriptName, editedScript);
    }

    static private string ReplaceConstants(string text)
    {
        foreach (string key in TemplateStringConstants.Keys)
            text = text.Replace(key, TemplateStringConstants[key]);

        return text;
    }
    
    // STEP 2 (menu: USE > Create Task Scene). Run only AFTER step 1's scripts have compiled.
    // Builds the .unity scene and attaches your TaskLevel/TrialLevel to a "<TaskName>_Scripts"
    // object, with the camera named "<TaskName>_Camera" -- the exact names the Session level
    // searches for when it loads your task.
    public static void CreateTaskScene(string taskName)
    {
        UpdateFields(taskName);
        
        if (!AssetDatabase.IsValidFolder(USE_TaskFolderPath + "/" + TaskName))
        {
            Debug.LogError("A folder with the name " + TaskName + " has not yet been created. Run the USE/Create Task Scripts menu command first.");
            return;
        }
        
        var taskScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        taskScene.name = TaskName;
        GameObject.Find("Main Camera").name = TaskName + "_Camera";
        GameObject scriptObject = new GameObject(TaskName + "_Scripts");
        Type taskType = USE_Tasks_CustomTypes.CustomTaskDictionary[TaskName].TaskLevelType;
        Type trialType = USE_Tasks_CustomTypes.CustomTaskDictionary[TaskName].TrialLevelType;

        var methodInfo = typeof(ReflectionTypes).GetMethod(nameof(ReflectionTypes.UpdateTaskLevel));
        MethodInfo updateTaskLevel = methodInfo.MakeGenericMethod(new Type[] {taskType});
        TaskLevel = (ControlLevel_Task_Template)updateTaskLevel.Invoke(new ReflectionTypes(), new object[] {scriptObject});
        
        methodInfo = typeof(ReflectionTypes).GetMethod(nameof(ReflectionTypes.UpdateTrialLevel));
        MethodInfo updateTrialLevel = methodInfo.MakeGenericMethod(new Type[] {trialType});
        TrialLevel = (ControlLevel_Trial_Template)updateTrialLevel.Invoke(new ReflectionTypes(), new object[] {scriptObject});
        

        TaskLevel.ControlLevelName = taskName + "_TaskLevel";
        TaskLevel.isMainLevel = false;
        TaskLevel.CallDefineLevelAutomatically = false;
        TaskLevel.quitApplicationAtEnd = false;
        TaskLevel.DebugActive = true;
        TaskLevel.TaskName = TaskName;
        TaskLevel.TrialLevel = TrialLevel;
        
        TrialLevel.ControlLevelName = taskName + "_TrialLevel";
        TrialLevel.isMainLevel = false;
        TrialLevel.CallDefineLevelAutomatically = false;
        TrialLevel.quitApplicationAtEnd = false;
        TrialLevel.DebugActive = true;

        EditorSceneManager.SaveScene(taskScene, TaskFolder + "/" + TaskName + ".unity");
    }


}

// Helper: adds a component of a type only known at runtime (your new Task/Trial level) to a
// GameObject. Needed because those types don't exist until step 1's scripts compile.
public class ReflectionTypes
{
    public ControlLevel_Trial_Template UpdateTrialLevel<T>(GameObject scriptObject) where T : ControlLevel_Trial_Template
    {
        return scriptObject.AddComponent(typeof(T)) as T;
    }
        
    public ControlLevel_Task_Template UpdateTaskLevel<T>(GameObject scriptObject) where T : ControlLevel_Task_Template
    {
        return scriptObject.AddComponent(typeof(T)) as T;
    }
}

public class TaskNameSelectionWindow : EditorWindow
{
    string textPrompt = "Input the desired task name: ";
    public string taskName = "";

    public void OnGUI()
    {
        taskName = EditorGUILayout.TextField(textPrompt, taskName);

        if (GUILayout.Button("Create task scripts"))
        {
            TaskCreation.CreateTaskScripts(taskName);
            Close();
        }

        if (GUILayout.Button("Abort"))
        {
            Close();
        }
    }

}

public class GetTaskNameForUpdating : EditorWindow
{
    string textPrompt = "Input the desired task name: ";
    public string taskName = "";

    public void OnGUI()
    {
        taskName = EditorGUILayout.TextField(textPrompt, taskName);

        if (GUILayout.Button("Create Task Scene"))
        {
            TaskCreation.CreateTaskScene(taskName);
            Close();
        }

        if (GUILayout.Button("Abort"))
        {
            Close();
        }
    }

}