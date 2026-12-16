// Temporary tool: captures screenshots for the submission document. Delete before submitting.
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LabLeakScreenshots
{
    struct Shot { public string scene, file; public Action setup; }
    static List<Shot> shots;
    static int index;
    static double nextTime;
    static int stage;
    static string folder;

    [MenuItem("Lab Leak/Capture Screenshots")]
    static void Start()
    {
        folder = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Screenshots");
        Directory.CreateDirectory(folder);
        EditorPrefs.SetBool("LL_Shots", true);
        EditorApplication.isPlaying = true;
    }

    [InitializeOnLoadMethod]
    static void Init()
    {
        EditorApplication.playModeStateChanged += s =>
        {
            if (s == PlayModeStateChange.EnteredPlayMode && EditorPrefs.GetBool("LL_Shots", false))
            {
                EditorPrefs.SetBool("LL_Shots", false);
                folder = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Screenshots");
                Build(); index = 0; stage = 0; nextTime = EditorApplication.timeSinceStartup + 1;
                EditorApplication.update += Tick;
            }
        };
    }

    static void Build()
    {
        shots = new List<Shot> {
            new Shot{scene="MainMenu", file="01_MainMenu"},
            new Shot{scene="MainMenu", file="02_HowToPlay", setup=()=>{ var m=UnityEngine.Object.FindFirstObjectByType<MainMenuController>(); if(m) m.ShowHowToPlay(); }},
            new Shot{scene="Level01", file="03_Level1"},
            new Shot{scene="Level02", file="04_Level2"},
            new Shot{scene="Level03_Room1", file="05_Level3_Room1"},
            new Shot{scene="Level03_Room2", file="06_Level3_Room2"},
            new Shot{scene="Level03_Room3", file="07_Level3_Room3"},
            new Shot{scene="Level02", file="08_GameOver", setup=()=>{ var h=UnityEngine.Object.FindFirstObjectByType<PlayerHealth>(); if(h) typeof(PlayerHealth).GetMethod("GameOver",BindingFlags.NonPublic|BindingFlags.Instance)?.Invoke(h,null); }},
            new Shot{scene="Level03_Room3", file="09_Victory", setup=()=>{ var v=UnityEngine.Object.FindFirstObjectByType<VictoryExit>(); var p=UnityEngine.Object.FindFirstObjectByType<PlayerMovement>(); if(v) typeof(VictoryExit).GetMethod("Win",BindingFlags.NonPublic|BindingFlags.Instance)?.Invoke(v,new object[]{p}); }},
        };
    }

    static DateTime requested;
    static void Tick()
    {
        if (!EditorApplication.isPlaying) { EditorApplication.update -= Tick; return; }
        UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        if (EditorApplication.timeSinceStartup < nextTime) return;
        var s = shots[index];
        string path = Path.Combine(folder, s.file + ".png");
        if (stage == 0) { Time.timeScale = 1; SceneManager.LoadScene(s.scene); stage = 1; nextTime = EditorApplication.timeSinceStartup + 2.0; }
        else if (stage == 1) { try { s.setup?.Invoke(); } catch (Exception e) { Debug.LogWarning(e); } stage = 2; nextTime = EditorApplication.timeSinceStartup + 1.5; }
        else if (stage == 2) { requested = DateTime.Now; ScreenCapture.CaptureScreenshot(path, 2); stage = 3; nextTime = EditorApplication.timeSinceStartup + 0.3; }
        else {
            bool done = File.Exists(path) && File.GetLastWriteTime(path) >= requested.AddSeconds(-0.5);
            if (!done && EditorApplication.timeSinceStartup < nextTime + 10) return;
            index++; stage = 0; nextTime = EditorApplication.timeSinceStartup + 0.3;
            if (index >= shots.Count) { EditorApplication.update -= Tick; Time.timeScale = 1; Debug.Log("Screenshots saved to " + folder); EditorApplication.isPlaying = false; }
        }
    }
}
