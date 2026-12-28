using UnityEngine;

/// <summary>
/// Junior Programmer — Unit 8: INHERITANCE + POLYMORPHISM (enemy side).
///
/// EnemyCharacter IS-A Character too, but overrides Attack with chases-and-
/// bites behaviour and HandleDeath with a loot drop. A List&lt;Character&gt; can
/// hold PlayerCharacter and EnemyCharacter together and call Attack() on
/// each — polymorphism. See PolymorphismDemo.cs.
/// </summary>
public class EnemyCharacter : Character
{
    [Header("Enemy")]
    public float aggroRange = 10f;
    public float attackRange = 1.8f;
    public float attackCooldown = 1.2f;
    public int lootGold = 25;

    private Character prey;
    private float cooldownTimer;

    protected override void Awake()
    {
        base.Awake();
        // Demo default: find the player once at startup.
        var player = FindFirstObjectByType<PlayerCharacter>();
        if (player != null) prey = player;
    }

    private void Update()
    {
        if (!IsAlive || prey == null || !prey.IsAlive) return;

        cooldownTimer -= Time.deltaTime;
        float distance = Vector3.Distance(transform.position, prey.transform.position);

        if (distance > attackRange && distance <= aggroRange)
        {
            // Inherited Move() — chase the prey.
            Move(prey.transform.position - transform.position);
            transform.LookAt(prey.transform.position);
        }
        else if (distance <= attackRange && cooldownTimer <= 0f)
        {
            Attack(prey);
            cooldownTimer = attackCooldown;
        }
    }

    public override void Attack(Character target)
    {
        if (!IsAlive || target == null || !target.IsAlive) return;
        int damage = stats.AttackPower + Random.Range(0, 4); // wild bite variance
        target.TakeDamage(damage);
        Debug.Log($"[{name}] bites {target.name} for {damage}.");
    }

    public override string Describe() =>
        $"ENEMY {base.Describe()} | loot: {lootGold}g | aggro: {aggroRange}m";

    protected override void HandleDeath()
    {
        base.HandleDeath();
        Debug.Log($"[{name}] dropped {lootGold} gold!");
        gameObject.SetActive(false); // demo: hide; ObjectPool.cs shows the pooled version
    }
}
