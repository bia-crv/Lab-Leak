#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Editor helper: menu "Lab Leak > Setup Fuse In Open Room".
// Builds the fuse, the fuse counter (HUD) and locks the exit
// in the Level 3 room that is currently open.
public static class LabLeakFuseSetup
{
    private const string FuseSpritePath = "Assets/Sprites/Objects/Fuse.png";
    private static readonly Color Yellow = new Color32(255, 210, 63, 255);

    [MenuItem("Lab Leak/Setup Fuse In Open Room")]
    public static void Setup()
    {
        Sprite fuseSprite = LoadFuseSprite();
        if (fuseSprite == null)
        {
            Debug.LogError("Fuse sprite not found at " + FuseSpritePath);
            return;
        }

        var scene = EditorSceneManager.GetActiveScene();
        bool isRoom1 = scene.name.EndsWith("Room1");

        // ---------- EXIT ----------
        GameObject exitObject = GameObject.Find("ExitSignSprite");
        ExitToNextRoom exit = exitObject != null
            ? exitObject.GetComponent<ExitToNextRoom>()
            : null;

        if (exit == null)
        {
            Debug.LogError("ExitSignSprite with ExitToNextRoom not found in this scene.");
            return;
        }

        var exitSO = new SerializedObject(exit);
        exitSO.FindProperty("startsUnlocked").boolValue = false;
        exitSO.ApplyModifiedProperties();

        // ---------- FUSE ----------
        GameObject fuse = GameObject.Find("Fuse");
        if (fuse == null)
        {
            fuse = new GameObject("Fuse");
            Undo.RegisterCreatedObjectUndo(fuse, "Create Fuse");
        }

        fuse.transform.position = isRoom1
            ? new Vector3(2.5f, 1.4f, 0f)
            : new Vector3(1.6f, 1.3f, 0f);
        fuse.transform.localScale = new Vector3(2.5f, 2.5f, 1f);

        SpriteRenderer sr = GetOrAdd<SpriteRenderer>(fuse);
        sr.sprite = fuseSprite;
        sr.sortingOrder = 3;

        BoxCollider2D col = GetOrAdd<BoxCollider2D>(fuse);
        col.isTrigger = true;
        col.size = new Vector2(0.16f, 0.12f);
        col.offset = Vector2.zero;

        FuseCollect collect = GetOrAdd<FuseCollect>(fuse);
        var fuseSO = new SerializedObject(collect);
        fuseSO.FindProperty("exitToUnlock").objectReferenceValue = exit;
        fuseSO.ApplyModifiedProperties();

        // ---------- HUD ----------
        GameObject canvasObject = GameObject.Find("Level03Canvas");
        if (canvasObject == null)
        {
            Debug.LogError("Level03Canvas not found in this scene.");
            return;
        }

        Transform oldHud = canvasObject.transform.Find("FuseHUD");
        if (oldHud != null)
            Undo.DestroyObjectImmediate(oldHud.gameObject);

        TMP_Text levelText = null;
        foreach (TMP_Text t in canvasObject.GetComponentsInChildren<TMP_Text>(true))
        {
            if (t.gameObject.name == "LevelText")
            {
                levelText = t;
                break;
            }
        }

        // Panel with dark background and yellow border
        GameObject hud = new GameObject("FuseHUD", typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(hud, "Create Fuse HUD");
        hud.transform.SetParent(canvasObject.transform, false);

        RectTransform hudRect = hud.GetComponent<RectTransform>();
        // Top-centre of the screen, aligned with the left side of the top bar,
        // in the space just above "LAB LEAK"
        hudRect.anchorMin = new Vector2(0.5f, 1f);
        hudRect.anchorMax = new Vector2(0.5f, 1f);
        hudRect.pivot = new Vector2(0f, 1f);
        hudRect.anchoredPosition = new Vector2(-240f, -12f);
        hudRect.sizeDelta = new Vector2(132f, 16f);

        Image background = hud.AddComponent<Image>();
        background.color = new Color32(29, 42, 56, 230);
        background.raycastTarget = false;

        Outline outline = hud.AddComponent<Outline>();
        outline.effectColor = Yellow;
        outline.effectDistance = new Vector2(1f, -1f);

        // Text "FUSES 0/3" (copies the font of LevelText)
        TMP_Text fuseText;
        if (levelText != null)
        {
            GameObject textObject = Object.Instantiate(levelText.gameObject, hud.transform);
            textObject.name = "FuseText";
            fuseText = textObject.GetComponent<TMP_Text>();
        }
        else
        {
            GameObject textObject = new GameObject("FuseText", typeof(RectTransform));
            textObject.transform.SetParent(hud.transform, false);
            fuseText = textObject.AddComponent<TextMeshProUGUI>();
        }

        RectTransform textRect = fuseText.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0f, 0f);
        textRect.anchorMax = new Vector2(0f, 1f);
        textRect.pivot = new Vector2(0f, 0.5f);
        textRect.anchoredPosition = new Vector2(5f, 0f);
        textRect.sizeDelta = new Vector2(64f, 0f);
        textRect.localScale = Vector3.one;

        fuseText.text = "FUSES 0/3";
        fuseText.color = Yellow;
        fuseText.fontSize = 10;
        fuseText.enableAutoSizing = false;
        fuseText.alignment = TextAlignmentOptions.MidlineLeft;
        fuseText.raycastTarget = false;

        // 3 fuse icons
        Image[] icons = new Image[3];
        for (int i = 0; i < icons.Length; i++)
        {
            GameObject iconObject = new GameObject("FuseIcon" + (i + 1), typeof(RectTransform));
            iconObject.transform.SetParent(hud.transform, false);

            RectTransform iconRect = iconObject.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0f, 0.5f);
            iconRect.anchorMax = new Vector2(0f, 0.5f);
            iconRect.pivot = new Vector2(0f, 0.5f);
            iconRect.anchoredPosition = new Vector2(68f + i * 20f, 0f);
            iconRect.sizeDelta = new Vector2(16f, 16f);

            Image icon = iconObject.AddComponent<Image>();
            icon.sprite = fuseSprite;
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            icon.color = new Color(1f, 1f, 1f, 0.25f);
            icons[i] = icon;
        }

        // Counter script
        FuseCounter counter = hud.AddComponent<FuseCounter>();
        var counterSO = new SerializedObject(counter);
        counterSO.FindProperty("fuseText").objectReferenceValue = fuseText;
        counterSO.FindProperty("resetFusesOnStart").boolValue = isRoom1;

        SerializedProperty iconsProp = counterSO.FindProperty("fuseIcons");
        iconsProp.arraySize = icons.Length;
        for (int i = 0; i < icons.Length; i++)
            iconsProp.GetArrayElementAtIndex(i).objectReferenceValue = icons[i];

        counterSO.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject = hud;

        Debug.Log("LAB LEAK: fuse setup done in " + scene.name +
                  (isRoom1 ? " (counter resets here)" : ""));
    }

    private static Sprite LoadFuseSprite()
    {
        AssetDatabase.Refresh();

        var importer = AssetImporter.GetAtPath(FuseSpritePath) as TextureImporter;
        if (importer == null)
            return null;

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

        return AssetDatabase.LoadAssetAtPath<Sprite>(FuseSpritePath);
    }

    private static T GetOrAdd<T>(GameObject go) where T : Component
    {
        T component = go.GetComponent<T>();
        return component != null ? component : Undo.AddComponent<T>(go);
    }
}
#endif
