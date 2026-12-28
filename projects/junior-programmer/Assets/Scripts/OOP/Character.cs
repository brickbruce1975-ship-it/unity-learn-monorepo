using UnityEngine;

/// <summary>
/// Junior Programmer — Unit 8: ABSTRACTION + INHERITANCE base class.
///
/// Abstraction: `Character` defines the contract every character must fulfil
/// (Attack, Describe) without caring HOW a knight vs. a goblin does it.
/// Inheritance: PlayerCharacter and EnemyCharacter extend this class, reuse
/// Move/TakeDamage, and override only what differs.
///
/// You cannot attach this script directly (it's abstract) — attach
/// PlayerCharacter or EnemyCharacter instead. That's abstraction working.
/// </summary>
public abstract class Character : MonoBehaviour
{
    [Header("Character (base)")]
    [SerializeField] protected CharacterStats stats = new CharacterStats(100, 10, 2);
    [SerializeField] protected float moveSpeed = 5f;

    public CharacterStats Stats => stats;
    public bool IsAlive => stats.IsAlive;

    protected virtual void Awake()
    {
        stats.OnDied += HandleDeath;
        stats.OnHealthChanged += (oldHp, newHp) =>
            Debug.Log($"[{name}] HP {oldHp} -> {newHp}");
    }

    protected virtual void OnDestroy() => stats.OnDied -= HandleDeath;

    /// <summary>Every character moves — shared behaviour inherited by all children.</summary>
    public virtual void Move(Vector3 direction)
    {
        if (!IsAlive || direction == Vector3.zero) return;
        transform.position += direction.normalized * moveSpeed * Time.deltaTime;
    }

    /// <summary>Must be implemented by every subclass (abstraction).</summary>
    public abstract void Attack(Character target);

    /// <summary>Polymorphic description — each subclass reports itself differently.</summary>
    public virtual string Describe() =>
        $"{name}: HP {stats.CurrentHealth}/{stats.MaxHealth}, ATK {stats.AttackPower}";

    /// <summary>Template method: damage intake is shared, death behaviour differs.</summary>
    public virtual int TakeDamage(int rawDamage)
    {
        int dealt = stats.TakeDamage(rawDamage);
        Debug.Log($"[{name}] took {dealt} damage.");
        return dealt;
    }

    protected virtual void HandleDeath()
    {
        Debug.Log($"[{name}] has died.");
    }
}
