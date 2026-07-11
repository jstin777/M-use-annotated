/*
===============================================================================================
 BEGINNER'S FILE GUIDE  (annotation -- comments only; no code changed)
===============================================================================================
A single timer instance/behavior used by TimerController (tracks and displays elapsed/remaining time).
===============================================================================================
*/
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class Timer : MonoBehaviour
{
    public TextMeshProUGUI TimerText;
    public Image TimerFillImage;
}
