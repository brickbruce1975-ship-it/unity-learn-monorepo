using UnityEngine;

/// <summary>
/// Creative Core — Shaders and Materials unit.
/// Cycles a renderer through a list of materials (e.g. your still-life set:
/// metallic, glass-like transparent, bump-mapped) with a key press — a handy
/// way to compare URP/Lit settings side by side while you work through the unit.
/// </summary>
public class MaterialSwitcher : MonoBehaviour
{
    public Material[] materials;
    public KeyCode nextKey = KeyCode.N;
    private int index;
    private Renderer rend;

    private void Start()
    {
        rend = GetComponent<Renderer>();
        Apply(0);
    }

    private void Update()
    {
        if (Input.GetKeyDown(nextKey) && materials != null && materials.Length > 0)
            Apply((index + 1) % materials.Length);
    }

    private void Apply(int i)
    {
        index = i;
        if (rend != null && materials != null && materials.Length > 0)
            rend.material = materials[i];
    }
}
