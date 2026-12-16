#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// Menu "Lab Leak > Apply Playtest Fixes (Open Scene)".
// Fixes found in the full playtest. Safe to run more than once.
public static class LabLeakPlaytestFixes
{
    private static readonly Color Yellow = new Color32(255, 210, 63, 255);

    [MenuItem("Lab Leak/Apply Playtest Fixes (Open Scene)")]
    public static void ApplyFixes()
    {
        Scene scene = EditorSceneManager.GetActiveScene();

        if (scene.name == "MainMenu")
        {
            SetupHowToPlay(scene);
        }
        else
        {
            FixPlayer(scene);
            FixSparks(scene);
            FixGas(scene);

            if (scene.name == "Level03_Room1")
                FixRoom1Lasers(scene);

            if (scene.name.StartsWith("Level03_Room"))
                AddRoomLabel(scene);

            if (scene.name == "Level03_Room3")
                FixRoom3Exit(scene);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("LAB LEAK: playtest fixes applied in " + scene.name);
    }

    // 1) Smaller collider with rounded corners: Bolt slides through doorways.
    //    Bolt is drawn in front of props (exit sign, monitors, fuse...).
    private static void FixPlayer(Scene scene)
    {
        GameObject player = FindInScene(scene, "Player");
        if (player == null) return;

        BoxCollider2D col = player.GetComponent<BoxCollider2D>();
        if (col != null)
        {
            Undo.RecordObject(col, "Bolt collider");
            col.size = new Vector2(0.6f, 0.6f);
            col.edgeRadius = 0.05f;
            col.offset = new Vector2(0f, -0.05f);
        }

        SpriteRenderer sr = player.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Undo.RecordObject(sr, "Bolt order");
            sr.sortingOrder = 4;
        }
    }

    // 2) Laser sparks: one small point, yellow, visible on top of the beam.
    private static void FixSparks(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (ParticleSystem ps in root.GetComponentsInChildren<ParticleSystem>(true))
            {
                if (ps.gameObject.name != "LaserSparks") continue;

                Undo.RecordObject(ps, "Sparks");
                var shape = ps.shape;
                Vector3 s = shape.scale;
                shape.scale = new Vector3(0.1f, s.y, s.z);

                var main = ps.main;
                main.startColor = Yellow;
                main.startSize = 0.12f;
                main.startSpeed = 2.5f;
                main.startLifetime = 0.35f;

                ParticleSystemRenderer r = ps.GetComponent<ParticleSystemRenderer>();
                if (r != null)
                {
                    Undo.RecordObject(r, "Sparks order");
                    r.sortingOrder = 5;
                }
                EditorUtility.SetDirty(ps);
            }
        }
    }

    // 3) Gas cloud covers the same area as its damage box.
    private static void FixGas(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (GasHazardDamage hazard in root.GetComponentsInChildren<GasHazardDamage>(true))
            {
                SerializedObject so = new SerializedObject(hazard);
                ParticleSystem gas = so.FindProperty("gasParticles").objectReferenceValue as ParticleSystem;
                BoxCollider2D box = hazard.GetComponent<BoxCollider2D>();
                if (gas == null || box == null) continue;

                Undo.RecordObject(gas.transform, "Gas position");
                Vector3 centre = hazard.transform.TransformPoint(box.offset);
                gas.transform.position = new Vector3(centre.x, centre.y, gas.transform.position.z);

                Undo.RecordObject(gas, "Gas shape");
                // The gas object is rotated -90 on X: local Z is world "up"
                var shape = gas.shape;
                shape.scale = new Vector3(box.size.x * 0.85f, box.size.y * 0.85f, 0.01f);
                shape.rotation = new Vector3(90f, 0f, 0f);

                var noise = gas.noise;
                noise.strength = 0.08f;

                var main = gas.main;
                main.startLifetime = 1.0f;

                EditorUtility.SetDirty(gas);
            }
        }
    }

    // 4) Room 1: space the lasers so Bolt can stop between them.
    private static void FixRoom1Lasers(Scene scene)
    {
        string[] names = { "Laser01", "Laser02", "Laser03", "Laser04" };
        float[] xs = { -1.15f, -0.35f, 1.3f, 2.0f };
        float[] delays = { 0f, 1f, 0f, 1f };

        for (int i = 0; i < names.Length; i++)
        {
            GameObject laser = FindInScene(scene, names[i]);
            if (laser == null) { Debug.LogWarning("Not found: " + names[i]); continue; }

            Undo.RecordObject(laser.transform, "Laser position");
            Vector3 p = laser.transform.position;
            laser.transform.position = new Vector3(xs[i], p.y, p.z);

            LaserBeam beam = laser.GetComponent<LaserBeam>();
            if (beam == null) continue;
            SerializedObject so = new SerializedObject(beam);
            so.FindProperty("activeTime").floatValue = 2f;
            so.FindProperty("inactiveTime").floatValue = 2f;
            so.FindProperty("warningTime").floatValue = 0.5f;
            so.FindProperty("startDelay").floatValue = delays[i];
            so.ApplyModifiedProperties();
        }

        GameObject fuse = FindInScene(scene, "Fuse");
        if (fuse != null)
        {
            Undo.RecordObject(fuse.transform, "Fuse position");
            fuse.transform.position = new Vector3(2.5f, 1.4f, 0f);
        }
    }

    // Room 3: confirm button away from the exit + exit connections checked
    private static void FixRoom3Exit(Scene scene)
    {
        GameObject confirm = FindInScene(scene, "ConfirmButton");
        if (confirm != null)
        {
            Undo.RecordObject(confirm.transform, "Confirm position");
            confirm.transform.position = new Vector3(1.15f, -0.45f, confirm.transform.position.z);
        }

        GameObject exit = FindInScene(scene, "ExitSignSprite");
        VictoryExit ve = exit != null ? exit.GetComponent<VictoryExit>() : null;
        if (ve == null)
        {
            Debug.LogError("Room 3: VictoryExit missing on ExitSignSprite.");
            return;
        }

        SerializedObject so = new SerializedObject(ve);
        if (so.FindProperty("confirmButton").objectReferenceValue == null && confirm != null)
            so.FindProperty("confirmButton").objectReferenceValue = confirm.GetComponent<ConfirmCodeButton>();
        if (so.FindProperty("victoryPanel").objectReferenceValue == null)
            so.FindProperty("victoryPanel").objectReferenceValue = FindInScene(scene, "VictoryPanel");
        so.ApplyModifiedProperties();

        Debug.Log("Room 3 exit: confirm=" + so.FindProperty("confirmButton").objectReferenceValue +
                  " victoryPanel=" + so.FindProperty("victoryPanel").objectReferenceValue);
    }

    // 5) "ROOM 1/3" chip next to the fuse counter.
    private static void AddRoomLabel(Scene scene)
    {
        GameObject canvas = FindInScene(scene, "Level03Canvas");
        GameObject fuseHud = FindInScene(scene, "FuseHUD");
        if (canvas == null || fuseHud == null) return;

        Transform old = canvas.transform.Find("RoomHUD");
        if (old != null) Undo.DestroyObjectImmediate(old.gameObject);

        string number = scene.name.Substring(scene.name.Length - 1);

        GameObject chip = Object.Instantiate(fuseHud, canvas.transform);
        chip.name = "RoomHUD";
        Undo.RegisterCreatedObjectUndo(chip, "Room HUD");

        Object.DestroyImmediate(chip.GetComponent<FuseCounter>());
        foreach (Transform t in chip.GetComponentsInChildren<Transform>(true))
            if (t != chip.transform && t.name.StartsWith("FuseIcon"))
                Object.DestroyImmediate(t.gameObject);

        RectTransform hudRect = fuseHud.GetComponent<RectTransform>();
        RectTransform rect = chip.GetComponent<RectTransform>();
        rect.anchoredPosition = hudRect.anchoredPosition + new Vector2(hudRect.sizeDelta.x + 8f, 0f);
        rect.sizeDelta = new Vector2(70f, hudRect.sizeDelta.y);

        TMP_Text text = chip.GetComponentInChildren<TMP_Text>(true);
        if (text != null)
        {
            text.gameObject.name = "RoomText";
            text.text = "ROOM " + number + "/3";
            RectTransform tr = text.GetComponent<RectTransform>();
            tr.sizeDelta = new Vector2(62f, 0f);
        }
    }

    // 6) Main menu: invisible button over "HOW TO PLAY" + a panel.
    private static void SetupHowToPlay(Scene scene)
    {
        GameObject playButton = FindInScene(scene, "PlayButton");
        GameObject canvas = FindInScene(scene, "Canvas");
        GameObject manager = FindInScene(scene, "MainMenuManager");
        if (playButton == null || canvas == null || manager == null)
        {
            Debug.LogError("PlayButton, Canvas or MainMenuManager not found.");
            return;
        }

        MainMenuController controller = manager.GetComponent<MainMenuController>();
        if (controller == null)
            controller = Undo.AddComponent<MainMenuController>(manager);

        DeleteIfExists(scene, "HowToPlayButton");
        DeleteIfExists(scene, "HowToPlayPanel");

        // Button: copy of PlAY, moved down onto "HOW TO PLAY"
        GameObject howButton = Object.Instantiate(playButton, playButton.transform.parent);
        howButton.name = "HowToPlayButton";
        Undo.RegisterCreatedObjectUndo(howButton, "How To Play button");
        RectTransform pr = playButton.GetComponent<RectTransform>();
        RectTransform hr = howButton.GetComponent<RectTransform>();
        hr.anchoredPosition = pr.anchoredPosition + new Vector2(0f, -75f);

        Button hb = howButton.GetComponent<Button>();
        for (int i = hb.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(hb.onClick, i);
        UnityEventTools.AddPersistentListener(hb.onClick, controller.ShowHowToPlay);

        // Panel
        GameObject panel = new GameObject("HowToPlayPanel", typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(panel, "How To Play panel");
        panel.transform.SetParent(canvas.transform, false);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        Image dim = panel.AddComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.6f);

        GameObject box = new GameObject("Box", typeof(RectTransform));
        box.transform.SetParent(panel.transform, false);
        RectTransform boxRect = box.GetComponent<RectTransform>();
        boxRect.sizeDelta = new Vector2(440f, 380f);
        Image boxImage = box.AddComponent<Image>();
        boxImage.color = new Color32(20, 34, 52, 250);
        Outline outline = box.AddComponent<Outline>();
        outline.effectColor = new Color32(127, 178, 214, 255);
        outline.effectDistance = new Vector2(2f, -2f);

        AddText(box.transform, "Title", "HOW TO PLAY", 26, new Vector2(0f, 155f), new Vector2(400f, 40f), Color.white, TextAlignmentOptions.Center);

        string body =
            "<color=#FFD23F>CONTROLS</color>\n" +
            "WASD / ARROWS — Move Bolt\n" +
            "E — Grab / release crate, change monitor colour, close valve\n" +
            "F — Confirm the code, start the reactor\n\n" +
            "<color=#FFD23F>GOAL</color>\n" +
            "Help Bolt escape the leaking lab.\n" +
            "Level 1 — Crate puzzle and colour code.\n" +
            "Level 2 — Avoid the toxic gas and close the valves.\n" +
            "Level 3 — 3 rooms with lasers: collect 3 fuses\n" +
            "and restart the reactor before time runs out.\n\n" +
            "Levels 2 and 3: you have 3 lives.";
        AddText(box.transform, "Body", body, 13, new Vector2(0f, 0f), new Vector2(400f, 250f), new Color32(220, 230, 240, 255), TextAlignmentOptions.Center);

        // Back button
        GameObject back = new GameObject("BackButton", typeof(RectTransform));
        back.transform.SetParent(box.transform, false);
        RectTransform backRect = back.GetComponent<RectTransform>();
        backRect.anchoredPosition = new Vector2(0f, -155f);
        backRect.sizeDelta = new Vector2(140f, 36f);
        Image backImage = back.AddComponent<Image>();
        backImage.color = new Color32(60, 98, 130, 255);
        Button backButton = back.AddComponent<Button>();
        UnityEventTools.AddPersistentListener(backButton.onClick, controller.HideHowToPlay);
        AddText(back.transform, "Label", "BACK", 16, Vector2.zero, new Vector2(140f, 36f), Color.white, TextAlignmentOptions.Center);

        SerializedObject cso = new SerializedObject(controller);
        cso.FindProperty("howToPlayPanel").objectReferenceValue = panel;
        cso.ApplyModifiedProperties();

        panel.SetActive(false);
    }

    private static void AddText(Transform parent, string name, string content, float size,
                                Vector2 pos, Vector2 box, Color color, TextAlignmentOptions align)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = box;
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.text = content;
        t.fontSize = size;
        t.color = color;
        t.alignment = align;
        t.raycastTarget = false;
    }

    private static GameObject FindInScene(Scene scene, string name)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == name) return t.gameObject;
        return null;
    }

    private static void DeleteIfExists(Scene scene, string name)
    {
        GameObject go = FindInScene(scene, name);
        if (go != null) Undo.DestroyObjectImmediate(go);
    }
}
#endif
