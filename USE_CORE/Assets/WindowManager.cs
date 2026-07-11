/*
===============================================================================================
 BEGINNER'S FILE GUIDE  (annotation -- comments only; no code changed)
===============================================================================================
Tiny Windows-only helper that sets the OS window's title bar text at startup (via a native
user32.dll call). Cosmetic; irrelevant on Mac/web builds.
===============================================================================================
*/
using System.Runtime.InteropServices;
using UnityEngine;
public class WindowManager : MonoBehaviour
{
    [DllImport("user32.dll")]
    public static extern bool SetWindowText(System.IntPtr hwnd, System.String lpString);
    [DllImport("user32.dll")]
    public static extern System.IntPtr GetActiveWindow();
    void Start()
    {
        SetWindowText(GetActiveWindow(), "WindowTitle");
    }
}
