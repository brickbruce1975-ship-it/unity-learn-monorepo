using System.Collections.Generic;
using UnityEngine;
using Xunit;

/// <summary>
/// Unit tests for the Junior Programmer Unit 8 encapsulation exemplar:
/// projects/junior-programmer/Assets/Scripts/OOP/CharacterStats.cs
/// (linked into this test project — these run against the real source).
/// </summary>
public class CharacterStatsTests
{
    [Fact]
    public void Constructor_ClampsNegativeValues()
    {
        var stats = new CharacterStats(maxHealth: -50, attackPower: -5, defense: -99);
        Assert.Equal(1, stats.MaxHealth);
        Assert.Equal(0, stats.AttackPower);
        Assert.Equal(0, stats.Defense);
        Assert.Equal(1, stats.CurrentHealth);
    }

    [Fact]
    public void Constructor_StartsAtFullHealthAndAlive()
    {
        var stats = new CharacterStats(100, 10, 2);
        Assert.Equal(100, stats.CurrentHealth);
        Assert.True(stats.IsAlive);
        Assert.Equal(1f, stats.HealthFraction, precision: 4);
    }

    [Fact]
    public void TakeDamage_AppliesDefenseWithMinimumOfOne()
    {
        var stats = new CharacterStats(100, 10, 5);
        int dealt = stats.TakeDamage(3); // 3 - 5 < 1 -> minimum 1
        Assert.Equal(1, dealt);
        Assert.Equal(99, stats.CurrentHealth);
    }

    [Fact]
    public void TakeDamage_ReducesHealthAndFiresEvent()
    {
        var stats = new CharacterStats(100, 10, 2);
        var events = new List<(int, int)>();
        stats.OnHealthChanged += (oldHp, newHp) => events.Add((oldHp, newHp));

        int dealt = stats.TakeDamage(12); // 12 - 2 = 10
        Assert.Equal(10, dealt);
        Assert.Equal(90, stats.CurrentHealth);
        Assert.Single(events);
        Assert.Equal((100, 90), events[0]);
    }

    [Fact]
    public void TakeDamage_OverkillClampsAtZeroAndFiresDiedOnce()
    {
        var stats = new CharacterStats(30, 10, 0);
        int diedCount = 0;
        stats.OnDied += () => diedCount++;

        stats.TakeDamage(999);
        Assert.Equal(0, stats.CurrentHealth);
        Assert.False(stats.IsAlive);
        Assert.Equal(0f, stats.HealthFraction, precision: 4);
        Assert.Equal(1, diedCount);

        // Further damage on a corpse: no-op, no second death event.
        Assert.Equal(0, stats.TakeDamage(50));
        Assert.Equal(1, diedCount);
    }

    [Fact]
    public void Heal_RestoresButNeverAboveMax_AndCannotReviveDead()
    {
        var stats = new CharacterStats(100, 10, 0);
        stats.TakeDamage(40);
        stats.Heal(999);
        Assert.Equal(100, stats.CurrentHealth);

        stats.TakeDamage(200);
        stats.Heal(50);
        Assert.Equal(0, stats.CurrentHealth);
        Assert.False(stats.IsAlive);
    }

    [Fact]
    public void ResetToFull_RestoresHealthAndFiresEvent()
    {
        var stats = new CharacterStats(80, 10, 0);
        stats.TakeDamage(80);
        var seen = new List<int>();
        stats.OnHealthChanged += (o, n) => seen.Add(n);

        stats.ResetToFull();
        Assert.Equal(80, stats.CurrentHealth);
        Assert.True(stats.IsAlive);
        Assert.Equal(new[] { 80 }, seen);
    }

    [Fact]
    public void HealthFraction_TracksDamage()
    {
        var stats = new CharacterStats(200, 10, 0);
        stats.TakeDamage(50);
        Assert.Equal(0.75f, stats.HealthFraction, precision: 4);
    }
}

public class WeaponTests
{
    [Fact]
    public void Weapon_DefaultAssetValues()
    {
        var weapon = ScriptableObject.CreateInstance<Weapon>();
        Assert.Equal("Training Sword", weapon.WeaponName);
        Assert.Equal(5, weapon.BonusDamage);
        Assert.Equal(2f, weapon.Weight, precision: 4);
    }
}
