using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Keeps track of the fuses Bolt has collected in Level 3.
// The count is "static", so it survives when a new room (scene) is loaded.
// Put this on a TextMeshPro text in each room's Canvas.
public class FuseCounter : MonoBehaviour
{
    public const int TotalFuses = 3;

    // Fuses already collected (scene name + fuse name)
    private static readonly HashSet<string> collected = new HashSet<string>();

    public static int Count => collected.Count;

    public static event Action<int> FusesChanged;

    [Header("UI")]
    [SerializeField] private TMP_Text fuseText;

    [Tooltip("The 3 fuse icons: they light up one by one")]
    [SerializeField] private Image[] fuseIcons = new Image[TotalFuses];
    [SerializeField] private Color iconOnColor = Color.white;
    [SerializeField] private Color iconOffColor = new Color(1f, 1f, 1f, 0.25f);

    [Header("Room 1 only")]
    [Tooltip("Tick ONLY in Level03_Room1: starts Level 3 with 0 fuses")]
    [SerializeField] private bool resetFusesOnStart = false;

    // Clears the list every time Play mode starts in the Editor
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        collected.Clear();
        FusesChanged = null;
    }

    private void Awake()
    {
        if (fuseText == null)
            fuseText = GetComponent<TMP_Text>();

        if (resetFusesOnStart)
            collected.Clear();

        FusesChanged += UpdateText;
        UpdateText(Count);
    }

    private void OnDestroy()
    {
        FusesChanged -= UpdateText;
    }

    public static bool IsCollected(string fuseId)
    {
        return collected.Contains(fuseId);
    }

    public static void Collect(string fuseId)
    {
        // Add() returns false if this fuse was already counted
        if (collected.Add(fuseId))
        {
            Debug.Log("FUSE COLLECTED: " + Count + "/" + TotalFuses);
            FusesChanged?.Invoke(Count);
        }
    }

    private void UpdateText(int count)
    {
        if (fuseText != null)
            fuseText.text = $"FUSES {count}/{TotalFuses}";

        if (fuseIcons == null)
            return;

        for (int i = 0; i < fuseIcons.Length; i++)
        {
            if (fuseIcons[i] != null)
                fuseIcons[i].color = i < count ? iconOnColor : iconOffColor;
        }
    }
}
