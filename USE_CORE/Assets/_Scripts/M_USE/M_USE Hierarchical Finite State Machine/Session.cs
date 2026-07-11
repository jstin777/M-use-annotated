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
The global "switchboard" of a running M-USE build. "static class" means there is exactly ONE
Session -- never created, never destroyed -- and any script anywhere can read or write
Session.<something> without being handed a reference. Nearly every module and task file talks
to the rest of the system through the fields collected here.

Think of it as the whiteboard in mission control: whoever needs the EventCodeManager, the
currently-running TrialLevel, the data paths, or the "are we storing data?" flags looks here.

WHY IT EXISTS
-------------
Without it, every object would need references to dozens of other objects passed along
chains of constructors. The tradeoff (worth knowing as you learn): global state makes code
much shorter but hides who-depends-on-whom. docs/08_DESIGN_NOTES.md will discuss this.

WHO FILLS IT IN
---------------
Mostly the session-startup code (SetupSession_Level.cs and USE_ExperimentTemplate_Session.cs)
as the various modules are created; after that, everyone else just reads it.
===============================================================================================
*/
using System.Collections.Generic;
using SelectionTracking;
using UnityEngine;
using USE_Def_Namespace;
using USE_DisplayManagement;
using USE_ExperimenterDisplay;
using USE_ExperimentTemplate_Data;
using USE_ExperimentTemplate_Session;
using USE_ExperimentTemplate_Task;
using USE_ExperimentTemplate_Trial;
using USE_UI;


public static class Session
{

    // -- Web-experiment (browser build) support --------------------------------------------------
    // Prolific is an online participant-recruitment platform. When M-USE runs as a web build,
    // these parameters arrive via the page URL and identify the study, session, and participant.
    public static Prolific_Controller Prolific_Controller_Session;

    public static string StudyID_Param = ""; //Set to "nonprolific" for it to NOT send to prolific upon completion
    public static string SessionID_Param = "";
    public static string PlayerID_Param = "";
    public static string ConfigFolderName_Param = "";


    public static bool WebBuild; //opposite is local build

    public static bool WebBuild_ParametersProvided //   1) Prolific and 2) NonProlific Parameters provided for human testing     (whether or not to send to prolific depends on boolean down below)
    {
        get
        {
            return WebBuild && !string.IsNullOrEmpty(PlayerID_Param);
        }
    }

    public static bool SendToProlificUponCompletion
    {
        get
        {
            return WebBuild_ParametersProvided && !string.IsNullOrEmpty(StudyID_Param) && StudyID_Param != "nonprolific";
        }
    }

    // -- Where experiment configuration comes from; exactly one of these three is true ----------
    // Default = built-in configs bundled inside the build (Resources folder);
    // Local   = a config folder on this computer (the typical lab setup);
    // Server  = configs downloaded from a web server (web builds).
    public static bool UsingDefaultConfigs;
    public static bool UsingLocalConfigs;
    public static bool UsingServerConfigs;

    // -- Whether/where data files get written: locally, to a server, both, or neither -----------
    public static bool StoringDataLocally;
    public static bool StoringDataOnServer;
    public static bool StoreData
    {
        get
        {
            return StoringDataLocally || StoringDataOnServer;
        }
    }

    public static bool Using2DStim;

    public static readonly string DefaultStimFolderPath = "DefaultResources/Stimuli";
    public static readonly string DefaultContextFolderPath = "DefaultResources/Contexts";

    public static string SubjectID;
    public static string SubjectAge;



    // -- References to the live module objects, filled in during session startup ----------------
    // Each module is annotated in its own file; the names are descriptive: audio, timers, the
    // experimenter's second-screen display, data-file controllers, input trackers (MouseTracker,
    // and GazeTracker/Tobii for eye tracking), event codes, serial-port / SyncBox neurophysiology
    // hardware, selection tracking, and so on.
    public static FullScreenController FullScreenController;
    public static SessionAudioController SessionAudioController;
    public static TimerController TimerController;

    public static SessionInfoPanel SessionInfoPanel;
    public static USE_StartButton USE_StartButton;
    public static GameObject TaskSelectionCanvasGO;
    public static GameObject InitCamGO;


    //New main canvas:
    public static GameObject MainExperimenterCanvas_GO;
    public static GameObject MainExperimenterCanvas_LoadingText_GO;

    public static GameObject ParticipantCanvas_GO;
    public static GameObject ParticipantCanvas_LoadingText_GO;

    public static HumanStartPanel HumanStartPanel;
    public static ExperimenterDisplayController ExperimenterDisplayController;
    public static SessionDataControllers SessionDataControllers;
    public static LocateFile LocateFile;
    public static string SessionDataPath;
    public static string TaskSelectionDataPath;
    public static string FilePrefix;

    public static SerialRecvData SerialRecvData;
    public static SerialSentData SerialSentData;
    public static GazeData GazeData;
    public static GameObject InputTrackers;
    public static MouseTracker MouseTracker;
    public static GazeTracker GazeTracker;
    public static GazeCalibrationController GazeCalibrationController;
    public static TobiiEyeTrackerController TobiiEyeTrackerController;
    public static GameObject InputManager;
    public static FlashPanelController FlashPanelController;

    public static EventCodeManager EventCodeManager;

    public static LogWriter LogWriter;

    public static ApplicationQuit ApplicationQuit;
    
    public static string ConfigFolderPath;

    public static SyncBoxController SyncBoxController;
    public static SerialPortThreaded SerialPortController;

    public static SelectionTracker SelectionTracker;

    // -- The three levels of the running state-machine hierarchy --------------------------------
    // SessionLevel exists for the entire run; TaskLevel and TrialLevel point at whichever task is
    // CURRENTLY running and are swapped out each time a new task starts. SessionDef holds the
    // settings read from the session config file.
    public static ControlLevel_Session_Template SessionLevel;
    public static ControlLevel_Task_Template TaskLevel;
    public static ControlLevel_Trial_Template TrialLevel;
    public static SessionDef SessionDef;

    //FOR EVENT CODES:
    public static List<GameObject> TargetObjects, DistractorObjects, IrrelevantObjects;



    // A "static constructor" runs automatically, once, the first time any code touches Session.
    static Session()
    {
        TargetObjects = new List<GameObject>();
        DistractorObjects = new List<GameObject>();
        IrrelevantObjects = new List<GameObject>();
    }



    public static void ClearStimLists()
    {
        TargetObjects?.Clear();
        DistractorObjects?.Clear();
        IrrelevantObjects?.Clear();
    }


    // Zero-pads a number to 4 digits (7 -> "0007") so that file names sort in order.
    public static string GetNiceIntegers(int desiredNum)
    {
        if (desiredNum >= 999)
            return desiredNum.ToString();
        else if (desiredNum >= 99)
            return "0" + desiredNum;
        else if (desiredNum >= 9)
            return "00" + desiredNum;
        else
            return "000" + desiredNum;
    }



}
