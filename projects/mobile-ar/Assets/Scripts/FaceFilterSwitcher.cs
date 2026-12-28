using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Mobile AR — "Create an interactive face filter" (the code version of the
/// Visual Scripting glasses app): UI buttons swap which glasses/accessory set
/// is visible and recolour all of them from a material. Also mirrors the
/// "Save and load the glasses" tutorial via PlayerPrefs.
/// </summary>
public class FaceFilterSwitcher : MonoBehaviour
{
    [Header("Accessory sets (one active at a time)")]
    public GameObject[] accessorySets;

    [Header("Materials")]
    public Material[] frameMaterials;

    public Toggle[] colorToggles; // optional: tint toggles wired in the UI unit
    private int currentSet;
    private int currentMaterial;

    private void Start()
    {
        currentSet = PlayerPrefs.GetInt("AR_GlassesSet", 0);
        currentMaterial = PlayerPrefs.GetInt("AR_GlassesColor", 0);
        ApplySet(currentSet);
        ApplyMaterial(currentMaterial);
    }

    public void ShowSet(int index)
    {
        ApplySet(index);
        PlayerPrefs.SetInt("AR_GlassesSet", index);
    }

    public void ApplyColor(int materialIndex)
    {
        ApplyMaterial(materialIndex);
        PlayerPrefs.SetInt("AR_GlassesColor", materialIndex);
    }

    private void ApplySet(int index)
    {
        if (accessorySets == null) return;
        currentSet = Mathf.Clamp(index, 0, accessorySets.Length - 1);
        for (int i = 0; i < accessorySets.Length; i++)
            if (accessorySets[i] != null) accessorySets[i].SetActive(i == currentSet);
    }

    private void ApplyMaterial(int index)
    {
        if (frameMaterials == null || frameMaterials.Length == 0) return;
        currentMaterial = Mathf.Clamp(index, 0, frameMaterials.Length - 1);
        var mat = frameMaterials[currentMaterial];
        foreach (var set in accessorySets)
        {
            if (set == null) continue;
            foreach (var rend in set.GetComponentsInChildren<Renderer>())
                rend.material = mat;
        }
    }
}
