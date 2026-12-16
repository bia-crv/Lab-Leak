#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// Editor helpers for Lab Leak (menu "Lab Leak").
//  - Update Objectives And Info: writes the objective and the INFO text of the open level.
//  - Build Room 3: sets up Level03_Room3 (gas + lasers, reactor, 4 monitors, victory).
public static class LabLeakLevelTools
{
    // ------------------------------------------------------------------
    // TEXTS
    // ------------------------------------------------------------------

    private static readonly Dictionary<string, string> Objectives = new Dictionary<string, string>
    {
        { "Level01",       "OBJECTIVE: OPEN THE DOOR AND UNLOCK THE EXIT." },
        { "Level02",       "OBJECTIVE: CLOSE BOTH VALVES TO STOP THE GAS AND REACH THE EXIT." },
        { "Level03_Room1", "OBJECTIVE: AVOID THE LASERS AND GET THE FUSE." },
        { "Level03_Room2", "OBJECTIVE: BLOCK THE LASER WITH THE CRATE AND GET THE FUSE." },
        { "Level03_Room3", "OBJECTIVE: GET THE LAST FUSE AND RESTART THE REACTOR." },
    };

    private static readonly Dictionary<string, string> InfoTexts = new Dictionary<string, string>
    {
        { "Level01",
          "\n\n\nHOW TO PLAY — LEVEL 1\n\n" +
          "WASD / ARROWS — Move Bolt\n\n" +
          "E — Hold or release the crate\n" +
          "E — Change monitor colours\n" +
          "F — Confirm the security code\n\n" +
          "OBJECTIVE\n" +
          "Place the crate on the red switch.\n" +
          "Memorise the 3-colour sequence.\n" +
          "Match the colours to unlock the EXIT.\n\n\n" },

        { "Level02",
          "\n\n\nHOW TO PLAY — LEVEL 2\n\n" +
          "WASD / ARROWS — Move Bolt\n\n" +
          "E — Close a valve\n\n" +
          "OBJECTIVE\n" +
          "Toxic gas turns on and off.\n" +
          "Wait for the gas to stop, then move.\n" +
          "Close both valves to unlock the EXIT.\n" +
          "Touching the gas costs 1 life.\n\n\n" },

        { "Level03_Room1",
          "\n\n\nHOW TO PLAY — LEVEL 3 (ROOM 1)\n\n" +
          "WASD / ARROWS — Move Bolt\n\n" +
          "OBJECTIVE\n" +
          "Lasers blink on and off.\n" +
          "A thin beam means the laser is about to turn on.\n" +
          "Cross when they are off and grab the FUSE.\n" +
          "The EXIT opens after you collect the fuse.\n\n\n" },

        { "Level03_Room2",
          "\n\n\nHOW TO PLAY — LEVEL 3 (ROOM 2)\n\n" +
          "WASD / ARROWS — Move Bolt\n" +
          "E — Hold or release the crate\n\n" +
          "OBJECTIVE\n" +
          "This laser never turns off.\n" +
          "Put the crate on the red switch:\n" +
          "it blocks the beam and opens the door.\n" +
          "Grab the FUSE and reach the EXIT.\n\n\n" },

        { "Level03_Room3",
          "\n\n\nHOW TO PLAY — LEVEL 3 (ROOM 3)\n\n" +
          "WASD / ARROWS — Move Bolt\n" +
          "E — Close the valve / change monitor colours\n" +
          "F — Start the reactor / confirm the code\n\n" +
          "OBJECTIVE\n" +
          "Avoid the gas and lasers and get the last FUSE.\n" +
          "With 3 fuses the reactor door opens.\n" +
          "Press F at the reactor and memorise 4 colours.\n" +
          "Set the monitors and confirm before time runs out!\n\n\n" },
    };

    [MenuItem("Lab Leak/Update Objectives And Info (Open Scene)")]
    public static void UpdateTexts()
    {
        Scene scene = EditorSceneManager.GetActiveScene();
        bool changed = false;

        if (Objectives.TryGetValue(scene.name, out string objective))
        {
            TMP_Text objectiveText = FindComponent<TMP_Text>(scene, "ObjectiveText");
            if (objectiveText != null)
            {
                Undo.RecordObject(objectiveText, "Objective text");
                objectiveText.text = objective;
                EditorUtility.SetDirty(objectiveText);
                changed = true;
            }
        }

        if (InfoTexts.TryGetValue(scene.name, out string info))
        {
            GameObject infoPanel = FindInScene(scene, "InfoPanel");
            if (infoPanel != null)
            {
                foreach (TMP_Text t in infoPanel.GetComponentsInChildren<TMP_Text>(true))
                {
                    if (t.gameObject.name != "InstructionText") continue;
                    Undo.RecordObject(t, "Info text");
                    t.text = info;
                    EditorUtility.SetDirty(t);
                    changed = true;
                }
            }
        }

        // The MAIN MENU button of the Game Over panel had no action
        WireMainMenuButton(scene, "GameOverPanel");

        if (changed)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("LAB LEAK: objective and info updated in " + scene.name);
        }
        else
        {
            Debug.LogWarning("LAB LEAK: no texts defined/found for " + scene.name);
        }
    }

    // ------------------------------------------------------------------
    // ROOM 3
    // ------------------------------------------------------------------

    private const string ReactorSpritePath = "Assets/Sprites/Objects/Reactor.png";
    private const string EmitterSpritePath = "Assets/Sprites/Environment/laser_emitter (1).png";

    [MenuItem("Lab Leak/Build Room 3 (Open Scene)")]
    public static void BuildRoom3()
    {
        Scene scene = EditorSceneManager.GetActiveScene();
        if (!scene.name.EndsWith("Room3"))
        {
            Debug.LogError("Open Level03_Room3 first.");
            return;
        }

        GameObject player = FindInScene(scene, "Player");
        GameObject canvas = FindInScene(scene, "Level03Canvas");
        if (player == null || canvas == null)
        {
            Debug.LogError("Player or Level03Canvas not found.");
            return;
        }

        ColorSequenceManager codeManager = canvas.GetComponent<ColorSequenceManager>();
        CountdownTimer timer = canvas.GetComponent<CountdownTimer>();

        // ---- Remove Room 2 puzzle ----
        SetActive(scene, "Laser01", false);
        SetActive(scene, "Crate", false);
        SetActive(scene, "Switch_Red", false);
        SetActive(scene, "Valve02", false);
        SetActive(scene, "GasLeak02", false);
        SetActive(scene, "GasHazard02", false);
        SetActive(scene, "ExitController", false);
        SetActive(scene, "MonitorBlocker", false);
        SetActive(scene, "ExitBlocker", false);
        DeleteIfExists(scene, "Laser3A");
        DeleteIfExists(scene, "Laser3B");
        DeleteIfExists(scene, "Laser3C");
        DeleteIfExists(scene, "Laser3D");
        DeleteIfExists(scene, "Reactor");
        DeleteIfExists(scene, "Terminal04");
        DeleteIfExists(scene, "VictoryPanel");

        // ---- Player start and decoration ----
        Move(player, -2.3f, 1.6f);
        Move(FindInScene(scene, "Lab_Chemical_Tank_0"), -0.15f, 1.7f);

        // ---- LEFT SIDE: lasers + gas + valve + fuse 3 ----
        CreateLaser("Laser3A", new Vector2(-2.82f, 1.0f), 3.1f, 2f, 1.5f, 0f);
        CreateLaser("Laser3B", new Vector2(-2.82f, -0.85f), 3.1f, 2f, 1.5f, 1.2f);

        GameObject gas = FindInScene(scene, "GasLeak01");
        GameObject gasHazard = FindInScene(scene, "GasHazard01");
        if (gas != null)
        {
            gas.SetActive(true);
            Move(gas, -0.25f, 0.15f);
            ParticleSystem ps = gas.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                Undo.RecordObject(ps, "Gas shape");
                var shape = ps.shape;
                Vector3 s = shape.scale;
                shape.scale = new Vector3(0.9f, s.y, s.z);
                EditorUtility.SetDirty(ps);
            }
            GasCycle cycle = gas.GetComponent<GasCycle>();
            if (cycle != null)
                SetFields(cycle, ("activeTime", 3f), ("inactiveTime", 2.5f), ("startDelay", 0f));
        }
        if (gasHazard != null)
        {
            gasHazard.SetActive(true);
            Move(gasHazard, -0.25f, 0.15f);
            BoxCollider2D box = gasHazard.GetComponent<BoxCollider2D>();
            if (box != null)
            {
                Undo.RecordObject(box, "Gas hazard size");
                box.size = new Vector2(0.9f, 0.9f);
            }
        }

        GameObject valve = FindInScene(scene, "Valve01");
        if (valve != null)
        {
            valve.SetActive(true);
            Move(valve, -2.45f, -1.62f);
            ValveInteraction vi = valve.GetComponent<ValveInteraction>();
            if (vi != null)
                SetRefs(vi, ("player", player.transform), ("gasLeak", gas));
        }

        GameObject fuse = FindInScene(scene, "Fuse");
        if (fuse != null)
        {
            fuse.SetActive(true);
            Move(fuse, -0.6f, -1.62f);
            FuseCollect fc = fuse.GetComponent<FuseCollect>();
            if (fc != null)
                SetRefs(fc, ("exitToUnlock", null));
        }

        // Reactor door: opens with 3 fuses
        GameObject door = FindInScene(scene, "SecurityDoor");
        if (door != null)
        {
            door.SetActive(true);
            DoorOpening opening = door.GetComponent<DoorOpening>();
            if (opening != null)
                SetRefs(opening, ("colorSequenceManager", null));
            FuseGate gate = GetOrAdd<FuseGate>(door);
            SetRefs(gate, ("messageDisplay", codeManager));
        }

        // ---- RIGHT SIDE: reactor, lasers, monitors, confirm ----
        CreateLaser("Laser3C", new Vector2(0.66f, 0.95f), 2.17f, 1.5f, 1.5f, 0.5f);
        CreateLaser("Laser3D", new Vector2(0.66f, -1.05f), 2.17f, 1.5f, 1.2f, 1.0f);

        Sprite reactorSprite = LoadPixelSprite(ReactorSpritePath);
        GameObject reactor = new GameObject("Reactor");
        Undo.RegisterCreatedObjectUndo(reactor, "Reactor");
        reactor.transform.position = new Vector3(1.75f, 1.5f, 0f);
        reactor.transform.localScale = new Vector3(2f, 2f, 1f);
        SpriteRenderer rsr = reactor.AddComponent<SpriteRenderer>();
        rsr.sprite = reactorSprite;
        rsr.sortingOrder = 2;
        BoxCollider2D rcol = reactor.AddComponent<BoxCollider2D>();
        rcol.size = new Vector2(0.26f, 0.22f);
        ReactorController rc = reactor.AddComponent<ReactorController>();
        SetRefs(rc, ("player", player.transform), ("codeManager", codeManager));

        // 4 monitors in a row (same order as the code)
        GameObject t1 = FindInScene(scene, "Terminal01");
        GameObject t2 = FindInScene(scene, "Terminal02");
        GameObject t3 = FindInScene(scene, "Terminal03");
        GameObject t4 = null;
        if (t3 != null)
        {
            t4 = Object.Instantiate(t3, t3.transform.parent);
            t4.name = "Terminal04";
            Undo.RegisterCreatedObjectUndo(t4, "Terminal04");
        }
        GameObject[] terminals = { t1, t2, t3, t4 };
        float[] xs = { 0.9f, 1.5f, 2.1f, 2.7f };
        MonitorColorSelector[] monitors = new MonitorColorSelector[4];
        for (int i = 0; i < 4; i++)
        {
            if (terminals[i] == null) continue;
            terminals[i].SetActive(true);
            Move(terminals[i], xs[i], -1.62f);
            monitors[i] = terminals[i].GetComponent<MonitorColorSelector>();
            SpriteRenderer indicator = null;
            foreach (SpriteRenderer sr in terminals[i].GetComponentsInChildren<SpriteRenderer>(true))
                if (sr.gameObject != terminals[i]) indicator = sr;
            SetRefs(monitors[i], ("player", player.transform), ("colorIndicator", indicator));
            SetFields(monitors[i], ("interactionDistance", 0.28f));
        }

        GameObject confirm = FindInScene(scene, "ConfirmButton");
        ConfirmCodeButton confirmButton = null;
        if (confirm != null)
        {
            confirm.SetActive(true);
            Move(confirm, 1.15f, -0.45f);
            confirmButton = confirm.GetComponent<ConfirmCodeButton>();
            SetRefs(confirmButton, ("player", player.transform), ("codeManager", codeManager),
                    ("countdownTimer", timer), ("monitorBlocker", null));
            SetFields(confirmButton, ("interactionDistance", 0.6f));
            SerializedObject so = new SerializedObject(confirmButton);
            SerializedProperty arr = so.FindProperty("monitors");
            arr.arraySize = 4;
            for (int i = 0; i < 4; i++)
                arr.GetArrayElementAtIndex(i).objectReferenceValue = monitors[i];
            so.ApplyModifiedProperties();
        }

        // ---- 4 squares in the Security Code panel ----
        GameObject codePanel = FindInScene(scene, "SecurityCodePanel");
        GameObject instructionPanel = FindInScene(scene, "InstructionPanel");
        if (codePanel != null && codeManager != null)
        {
            Transform c4 = codePanel.transform.Find("CodeColor04");
            if (c4 != null) Undo.DestroyObjectImmediate(c4.gameObject);

            Transform c3 = codePanel.transform.Find("CodeColor03");
            GameObject code4 = Object.Instantiate(c3.gameObject, codePanel.transform);
            code4.name = "CodeColor04";
            Undo.RegisterCreatedObjectUndo(code4, "CodeColor04");

            string[] names = { "CodeColor01", "CodeColor02", "CodeColor03", "CodeColor04" };
            float[] px = { -120f, -40f, 40f, 120f };
            SerializedObject so = new SerializedObject(codeManager);
            SerializedProperty squares = so.FindProperty("codeSquares");
            squares.arraySize = 4;
            for (int i = 0; i < 4; i++)
            {
                RectTransform rt = codePanel.transform.Find(names[i]).GetComponent<RectTransform>();
                Undo.RecordObject(rt, "Code square");
                rt.anchoredPosition = new Vector2(px[i], rt.anchoredPosition.y);
                squares.GetArrayElementAtIndex(i).objectReferenceValue = rt.GetComponent<Image>();
            }
            so.FindProperty("securityCodePanel").objectReferenceValue = codePanel;
            so.FindProperty("instructionPanel").objectReferenceValue = instructionPanel;
            so.FindProperty("countdownTimer").objectReferenceValue = timer;
            so.ApplyModifiedProperties();
        }

        if (timer != null)
            SetFields(timer, ("totalTime", 75f));

        // ---- Victory panel (copy of the Game Over panel) ----
        GameObject gameOver = FindInScene(scene, "GameOverPanel");
        GameObject victory = null;
        if (gameOver != null)
        {
            victory = Object.Instantiate(gameOver, gameOver.transform.parent);
            victory.name = "VictoryPanel";
            Undo.RegisterCreatedObjectUndo(victory, "VictoryPanel");
            victory.SetActive(false);

            foreach (TMP_Text t in victory.GetComponentsInChildren<TMP_Text>(true))
            {
                if (t.gameObject.name == "GameOverTitle")
                {
                    t.text = "LAB SECURED!";
                    t.color = new Color32(105, 230, 163, 255);
                }
            }
            foreach (Transform child in victory.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == "TryAgainButton")
                    child.gameObject.SetActive(false);
            }
            WireMainMenuButton(victory);
        }

        // ---- Final exit ----
        GameObject exit = FindInScene(scene, "ExitSignSprite");
        if (exit != null)
        {
            ExitToNextRoom oldExit = exit.GetComponent<ExitToNextRoom>();
            if (oldExit != null) Undo.DestroyObjectImmediate(oldExit);
            ExitLevel01 oldExit1 = exit.GetComponent<ExitLevel01>();
            if (oldExit1 != null) Undo.DestroyObjectImmediate(oldExit1);

            VictoryExit ve = GetOrAdd<VictoryExit>(exit);
            SetRefs(ve, ("confirmButton", confirmButton), ("victoryPanel", victory), ("messageDisplay", codeManager));
        }

        WireMainMenuButton(scene, "GameOverPanel");

        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("LAB LEAK: Room 3 built. Now run 'Update Objectives And Info' and save.");
    }

    // ------------------------------------------------------------------
    // LEVEL 2 EXIT
    // ------------------------------------------------------------------

    // Level 2's exit still used ExitLevel01 (waits for the Level 1 colour code
    // and pointed to Level02). The valves already remove the ExitBlocker,
    // so the exit itself only needs to load Level 3.
    [MenuItem("Lab Leak/Fix Level 2 Exit (Open Level02)")]
    public static void FixLevel2Exit()
    {
        Scene scene = EditorSceneManager.GetActiveScene();
        if (scene.name != "Level02")
        {
            Debug.LogError("Open Level02 first.");
            return;
        }

        GameObject exit = FindInScene(scene, "ExitSignSprite");
        if (exit == null)
        {
            Debug.LogError("ExitSignSprite not found.");
            return;
        }

        ExitLevel01 oldExit = exit.GetComponent<ExitLevel01>();
        if (oldExit != null)
            Undo.DestroyObjectImmediate(oldExit);

        ExitToNextRoom newExit = GetOrAdd<ExitToNextRoom>(exit);
        SerializedObject so = new SerializedObject(newExit);
        so.FindProperty("nextScene").stringValue = "Level03_Room1";
        so.FindProperty("startsUnlocked").boolValue = true;
        so.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("LAB LEAK: Level 2 exit now loads Level03_Room1.");
    }

    // ------------------------------------------------------------------
    // TESTING
    // ------------------------------------------------------------------

    // Use while in Play mode to test Room 3 without playing Rooms 1 and 2
    [MenuItem("Lab Leak/Test - Give 3 Fuses (Play Mode)")]
    public static void GiveFuses()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("Press Play first.");
            return;
        }

        for (int i = 1; i <= FuseCounter.TotalFuses; i++)
            FuseCounter.Collect("TEST/Fuse" + i);
    }

    // ------------------------------------------------------------------
    // HELPERS
    // ------------------------------------------------------------------

    private static void CreateLaser(string name, Vector2 start, float length,
                                    float onTime, float offTime, float delay)
    {
        GameObject laser = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(laser, name);
        laser.transform.position = new Vector3(start.x, start.y, 0f);

        LineRenderer lr = laser.AddComponent<LineRenderer>();
        lr.useWorldSpace = false;
        lr.positionCount = 2;
        lr.SetPosition(0, Vector3.zero);
        lr.SetPosition(1, new Vector3(length, 0f, 0f));
        lr.startWidth = 0.08f;
        lr.endWidth = 0.08f;
        lr.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
        Color red = new Color32(255, 48, 48, 255);
        lr.startColor = red;
        lr.endColor = red;
        lr.sortingOrder = 2;

        BoxCollider2D col = laser.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(length, 0.12f);
        col.offset = new Vector2(length / 2f, 0f);

        LaserBeam beam = laser.AddComponent<LaserBeam>();
        SetFields(beam, ("activeTime", onTime), ("inactiveTime", offTime),
                  ("warningTime", 0.5f), ("startDelay", delay));

        Sprite emitterSprite = null;
        foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(EmitterSpritePath))
            if (o is Sprite sp) { emitterSprite = sp; break; }

        GameObject emitter = new GameObject("LaserEmitter");
        emitter.transform.SetParent(laser.transform, false);
        emitter.transform.localScale = new Vector3(2.5f, 2.5f, 1f);
        SpriteRenderer esr = emitter.AddComponent<SpriteRenderer>();
        esr.sprite = emitterSprite;
        esr.sortingOrder = 3;
    }

    private static Sprite LoadPixelSprite(string path)
    {
        AssetDatabase.Refresh();
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return null;

        if (importer.textureType != TextureImporterType.Sprite ||
            importer.filterMode != FilterMode.Point ||
            importer.textureCompression != TextureImporterCompression.Uncompressed)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static void WireMainMenuButton(Scene scene, string panelName)
    {
        GameObject panel = FindInScene(scene, panelName);
        if (panel != null) WireMainMenuButton(panel);
    }

    private static void WireMainMenuButton(GameObject panel)
    {
        GameOverButtons buttons = GetOrAdd<GameOverButtons>(panel);
        foreach (Button b in panel.GetComponentsInChildren<Button>(true))
        {
            if (b.gameObject.name != "MainMenuButton") continue;
            if (b.onClick.GetPersistentEventCount() > 0) continue;
            UnityEventTools.AddPersistentListener(b.onClick, buttons.GoToMainMenu);
            EditorUtility.SetDirty(b);
        }
    }

    private static GameObject FindInScene(Scene scene, string name)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == name) return t.gameObject;
        return null;
    }

    private static T FindComponent<T>(Scene scene, string objectName) where T : Component
    {
        GameObject go = FindInScene(scene, objectName);
        return go != null ? go.GetComponent<T>() : null;
    }

    private static void SetActive(Scene scene, string name, bool active)
    {
        GameObject go = FindInScene(scene, name);
        if (go == null) return;
        Undo.RecordObject(go, "Set active");
        go.SetActive(active);
    }

    private static void DeleteIfExists(Scene scene, string name)
    {
        GameObject go = FindInScene(scene, name);
        if (go != null) Undo.DestroyObjectImmediate(go);
    }

    private static void Move(GameObject go, float x, float y)
    {
        if (go == null) return;
        Undo.RecordObject(go.transform, "Move");
        go.transform.position = new Vector3(x, y, go.transform.position.z);
    }

    private static T GetOrAdd<T>(GameObject go) where T : Component
    {
        T c = go.GetComponent<T>();
        return c != null ? c : Undo.AddComponent<T>(go);
    }

    private static void SetFields(Object target, params (string name, float value)[] fields)
    {
        if (target == null) return;
        SerializedObject so = new SerializedObject(target);
        foreach (var f in fields)
        {
            SerializedProperty p = so.FindProperty(f.name);
            if (p != null) p.floatValue = f.value;
            else Debug.LogWarning(target.name + ": field not found " + f.name);
        }
        so.ApplyModifiedProperties();
    }

    private static void SetRefs(Object target, params (string name, Object value)[] refs)
    {
        if (target == null) return;
        SerializedObject so = new SerializedObject(target);
        foreach (var r in refs)
        {
            SerializedProperty p = so.FindProperty(r.name);
            if (p != null) p.objectReferenceValue = r.value;
            else Debug.LogWarning(target.name + ": field not found " + r.name);
        }
        so.ApplyModifiedProperties();
    }
}
#endif
