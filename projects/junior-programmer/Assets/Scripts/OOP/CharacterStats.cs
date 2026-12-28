using System;
using UnityEngine;

/// <summary>
/// Junior Programmer — Unit 8 (Apply Object-Oriented Principles):
/// ENCAPSULATION practice.
///
/// Encapsulation = hide the fields, expose controlled access. Health can only
/// change through TakeDamage/Heal, which clamp the value and fire an event —
/// no outside code can ever set health to 9999 or -50.
/// Try it: write a line `stats.CurrentHealth = 9999;` — it won't compile.
/// That's the point.
/// </summary>
[Serializable]
public class CharacterStats
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int attackPower = 10;
    [SerializeField] private int defense = 2;

    private int currentHealth;

    /// <summary>Fired whenever health changes (old, new) — UI subscribes to this.</summary>
    public event Action<int, int> OnHealthChanged;
    public event Action OnDied;

    public CharacterStats(int maxHealth, int attackPower, int defense)
    {
        this.maxHealth = Mathf.Max(1, maxHealth);
        this.attackPower = Mathf.Max(0, attackPower);
        this.defense = Mathf.Max(0, defense);
        currentHealth = this.maxHealth;
    }

    // Read-only from outside: get-only properties (Unit 8: getters/setters).
    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public int AttackPower => attackPower;
    public int Defense => defense;
    public bool IsAlive => currentHealth > 0;
    public float HealthFraction => maxHealth == 0 ? 0f : (float)currentHealth / maxHealth;

    /// <summary>The ONLY way to damage. Returns actual damage dealt after defense.</summary>
    public int TakeDamage(int rawDamage)
    {
        if (!IsAlive) return 0;
        int dealt = Mathf.Max(1, rawDamage - defense);
        int old = currentHealth;
        currentHealth = Mathf.Clamp(currentHealth - dealt, 0, maxHealth);
        OnHealthChanged?.Invoke(old, currentHealth);
        if (currentHealth == 0) OnDied?.Invoke();
        return dealt;
    }

    public void Heal(int amount)
    {
        if (!IsAlive) return;
        int old = currentHealth;
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        OnHealthChanged?.Invoke(old, currentHealth);
    }

    /// <summary>Full restore — used on respawn / pool checkout.</summary>
    public void ResetToFull()
    {
        int old = currentHealth;
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(old, currentHealth);
    }
}
