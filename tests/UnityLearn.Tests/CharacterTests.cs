using UnityEngine;
using Xunit;

/// <summary>
/// Tests for the abstract base class (linked real source):
/// projects/junior-programmer/Assets/Scripts/OOP/Character.cs
/// Character is abstract, so tests use a minimal concrete subclass —
/// the same way PlayerCharacter/EnemyCharacter do in the game.
/// </summary>
public class CharacterTests
{
    private sealed class TestCharacter : Character
    {
        public int AttackCalls;
        public Character LastTarget;
        public override void Attack(Character target)
        {
            AttackCalls++;
            LastTarget = target;
            target?.TakeDamage(Stats.AttackPower);
        }
    }

    private static TestCharacter Make(string name = "Hero")
    {
        var go = new GameObject { name = name };
        return go.AddComponent<TestCharacter>();
    }

    [Fact]
    public void Defaults_AreAliveWithBaseStats()
    {
        var c = Make();
        Assert.True(c.IsAlive);
        Assert.Equal(100, c.Stats.CurrentHealth);
        Assert.Equal(10, c.Stats.AttackPower);
    }

    [Fact]
    public void Describe_ReportsNameHpAndAttack()
    {
        var c = Make("Hero");
        Assert.Contains("Hero", c.Describe());
        Assert.Contains("100/100", c.Describe());
        Assert.Contains("ATK 10", c.Describe());
    }

    [Fact]
    public void TakeDamage_RoutesThroughStatsAndReturnsDealt()
    {
        var c = Make();
        int dealt = c.TakeDamage(12); // defense 2 -> 10
        Assert.Equal(10, dealt);
        Assert.Equal(90, c.Stats.CurrentHealth);
    }

    [Fact]
    public void Move_DisplacesAlongDirection_AndZeroIsNoOp()
    {
        var c = Make();
        c.transform.position = Vector3.zero;

        c.Move(Vector3.zero);
        Assert.Equal(Vector3.zero, c.transform.position);

        // moveSpeed 5 * deltaTime 0.016 (stub) = 0.08 along +X
        c.Move(new Vector3(1f, 0f, 0f));
        Assert.Equal(0.08f, c.transform.position.x, precision: 4);
    }

    [Fact]
    public void Attack_IsPolymorphicThroughBaseReference()
    {
        Character attacker = Make("Attacker");
        var target = Make("Target");

        attacker.Attack(target);

        // AttackPower 10 through target defense 2 = 8 damage.
        Assert.Equal(92, target.Stats.CurrentHealth);
    }

    [Fact]
    public void TryDamage_ViaGameObject_DamagesAttachedCharacter()
    {
        var go = new GameObject();
        var c = go.AddComponent<TestCharacter>();

        bool ok = go.TryDamage(12);

        Assert.True(ok);
        Assert.Equal(90, c.Stats.CurrentHealth);
    }
}
