using UnityEngine;

/// <summary>
/// Junior Programmer — Unit 8: INTERFACES (abstraction, second flavour).
///
/// Classes give you ONE inheritance line; interfaces give you a contract any
/// class can sign — even classes that don't inherit from Character (a breakable
/// crate, a destructible wall). Code written against IDamageable works with all
/// of them. That's how Unit 8's abstraction scales beyond a single hierarchy.
/// </summary>
public interface IDamageable
{
    int CurrentHealth { get; }
    bool IsAlive { get; }
    int TakeDamage(int rawDamage);
}

/// <summary>
/// Adapter: makes every Character damageable through the interface.
/// (Character already satisfies the shape; this shows the pattern —
/// in a bigger project you'd add ` : IDamageable` to Character directly.)
/// </summary>
public static class DamageableExtensions
{
    public static bool TryDamage(this GameObject go, int rawDamage)
    {
        if (go == null) return false;
        var character = go.GetComponent<Character>();
        if (character != null)
        {
            character.TakeDamage(rawDamage);
            return true;
        }
        return false;
    }
}
