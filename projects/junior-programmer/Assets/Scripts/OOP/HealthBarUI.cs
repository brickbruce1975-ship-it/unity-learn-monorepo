using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Junior Programmer — Unit 8: ENCAPSULATION + EVENTS done right.
///
/// The UI never touches CharacterStats fields (it can't — they're private).
/// It SUBSCRIBES to OnHealthChanged and reacts. Swap the stat implementation
/// tomorrow and this bar still works. Also demonstrates the Stats-window /
/// Profiler mindset: this Update-free design costs zero per-frame CPU.
/// </summary>
public class HealthBarUI : MonoBehaviour
{
    [Header("Target")]
    public Character character;

    [Header("UI")]
    public Slider healthSlider;
    public Text healthText;

    private CharacterStats stats;

    private void Start()
    {
        if (character == null) character = FindFirstObjectByType<PlayerCharacter>();
        if (character == null)
        {
            Debug.LogWarning("[HealthBarUI] No character assigned/found.");
            return;
        }
        stats = character.Stats;
        stats.OnHealthChanged += Refresh;
        stats.OnDied += () => { if (healthText != null) healthText.text = "DEAD"; };
        Refresh(stats.CurrentHealth, stats.CurrentHealth);
    }

    private void OnDestroy()
    {
        if (stats != null) stats.OnHealthChanged -= Refresh;
    }

    private void Refresh(int oldHp, int newHp)
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = stats.MaxHealth;
            healthSlider.value = newHp;
        }
        if (healthText != null)
            healthText.text = $"{newHp} / {stats.MaxHealth} HP";
    }
}
