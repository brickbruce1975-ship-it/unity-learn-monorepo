using UnityEngine;

/// <summary>
/// Junior Programmer — Unit 8: INHERITANCE + POLYMORPHISM (player side).
///
/// PlayerCharacter IS-A Character. It inherits Move/TakeDamage/Stats and
/// overrides Attack with player-specific behaviour (combo bonus on every
/// 3rd hit). Because Attack is virtual/abstract, code holding a `Character`
/// reference calls THIS version automatically — that's polymorphism.
/// </summary>
public class PlayerCharacter : Character
{
    [Header("Player")]
    public Weapon equippedWeapon;
    public KeyCode attackKey = KeyCode.Space;

    private int hitCounter;

    private void Update()
    {
        if (!IsAlive) return;

        // Simple WASD movement routed through the inherited Move().
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Move(new Vector3(x, 0f, z));

        if (Input.GetKeyDown(attackKey))
        {
            var enemy = FindFirstObjectByType<EnemyCharacter>();
            if (enemy != null) Attack(enemy);
        }
    }

    public override void Attack(Character target)
    {
        if (!IsAlive || target == null || !target.IsAlive) return;

        hitCounter++;
        int damage = stats.AttackPower;
        if (equippedWeapon != null) damage += equippedWeapon.BonusDamage;

        // Combo: every 3rd hit deals double — player-only flavour on shared API.
        if (hitCounter % 3 == 0)
        {
            damage *= 2;
            Debug.Log($"[{name}] COMBO HIT!");
        }

        target.TakeDamage(damage);
        Debug.Log($"[{name}] attacks {target.name} for {damage} (weapon: {(equippedWeapon != null ? equippedWeapon.WeaponName : "fists")}).");
    }

    public override string Describe() =>
        $"PLAYER {base.Describe()} | weapon: {(equippedWeapon != null ? equippedWeapon.WeaponName : "none")} | combo: {hitCounter % 3}/3";

    protected override void HandleDeath()
    {
        base.HandleDeath();
        Debug.Log("Game over — press R to respawn (demo).");
        if (Input.GetKeyDown(KeyCode.R)) stats.ResetToFull();
    }
}
