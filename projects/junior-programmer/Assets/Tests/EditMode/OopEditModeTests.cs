using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace UnityLearn.JuniorProgrammer.EditModeTests
{
    /// <summary>
    /// EditMode tests for the Unit 8 OOP practice scripts — the in-Unity
    /// counterpart of the headless xUnit suite in tests/UnityLearn.Tests.
    /// Run via Window ▸ General ▸ Test Runner ▸ EditMode.
    /// </summary>
    public class OopEditModeTests
    {
        private readonly List<GameObject> _created = new List<GameObject>();
        private readonly List<Object> _createdObjects = new List<Object>();

        private GameObject Track(GameObject go)
        {
            _created.Add(go);
            return go;
        }

        private Weapon Track(Weapon weapon)
        {
            _createdObjects.Add(weapon);
            return weapon;
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = _created.Count - 1; i >= 0; i--)
                if (_created[i] != null) Object.DestroyImmediate(_created[i]);
            _created.Clear();
            foreach (var o in _createdObjects)
                if (o != null) Object.DestroyImmediate(o);
            _createdObjects.Clear();
        }

        [Test]
        public void Weapon_HasTrainingSwordDefaults()
        {
            var weapon = Track(ScriptableObject.CreateInstance<Weapon>());
            Assert.AreEqual("Training Sword", weapon.WeaponName);
            Assert.AreEqual(5, weapon.BonusDamage);
            Assert.AreEqual(2f, weapon.Weight, 0.001f);
        }

        [Test]
        public void CharacterStats_ConstructorClampsNegatives()
        {
            var stats = new CharacterStats(-50, -5, -99);
            Assert.AreEqual(1, stats.MaxHealth);
            Assert.AreEqual(0, stats.AttackPower);
            Assert.AreEqual(0, stats.Defense);
            Assert.AreEqual(1, stats.CurrentHealth);
        }

        [Test]
        public void CharacterStats_TakeDamageRespectsDefenseWithMinimumOne()
        {
            var stats = new CharacterStats(100, 10, 5);
            int dealt = stats.TakeDamage(3); // 3 - 5 would be negative
            Assert.AreEqual(1, dealt);
            Assert.AreEqual(99, stats.CurrentHealth);
        }

        [Test]
        public void CharacterStats_DeathFiresOnceAndBlocksFurtherDamageAndHealing()
        {
            var stats = new CharacterStats(30, 10, 0);
            int deaths = 0;
            stats.OnDied += () => deaths++;
            stats.TakeDamage(999);
            Assert.AreEqual(0, stats.CurrentHealth);
            Assert.IsFalse(stats.IsAlive);
            Assert.AreEqual(1, deaths);
            Assert.AreEqual(0, stats.TakeDamage(50));
            stats.Heal(50);
            Assert.AreEqual(0, stats.CurrentHealth);
            Assert.AreEqual(1, deaths);
        }

        [Test]
        public void CharacterStats_HealClampsAtMaxHealth()
        {
            var stats = new CharacterStats(100, 10, 0);
            stats.TakeDamage(40);
            stats.Heal(999);
            Assert.AreEqual(100, stats.CurrentHealth);
            Assert.AreEqual(1f, stats.HealthFraction, 0.001f);
        }

        [Test]
        public void PlayerCharacter_AttackDealsWeaponBonusDamage()
        {
            var weapon = Track(ScriptableObject.CreateInstance<Weapon>());
            var playerGo = Track(new GameObject("Hero"));
            var player = playerGo.AddComponent<PlayerCharacter>();
            player.equippedWeapon = weapon;
            var enemyGo = Track(new GameObject("Goblin"));
            var enemy = enemyGo.AddComponent<EnemyCharacter>();

            int before = enemy.Stats.CurrentHealth;
            player.Attack(enemy);
            // Player ATK 10 + weapon bonus 5, minus enemy DEF 2 = 13 dealt.
            Assert.AreEqual(before - 13, enemy.Stats.CurrentHealth);
        }

        [Test]
        public void PlayerCharacter_ComboHitEveryThirdAttack()
        {
            var playerGo = Track(new GameObject("Hero"));
            var player = playerGo.AddComponent<PlayerCharacter>(); // fists: ATK 10
            var enemyGo = Track(new GameObject("Goblin"));
            var enemy = enemyGo.AddComponent<EnemyCharacter>(); // DEF 2

            player.Attack(enemy); // hit 1: 10 - 2 = 8
            player.Attack(enemy); // hit 2: 8
            int beforeCombo = enemy.Stats.CurrentHealth;
            player.Attack(enemy); // hit 3: double = 20 - 2 = 18
            Assert.AreEqual(beforeCombo - 18, enemy.Stats.CurrentHealth);
        }

        [Test]
        public void PlayerCharacter_DescribeReportsPlayerAndWeapon()
        {
            var playerGo = Track(new GameObject("Hero"));
            var player = playerGo.AddComponent<PlayerCharacter>();
            StringAssert.Contains("PLAYER Hero", player.Describe());
            StringAssert.Contains("weapon: none", player.Describe());
        }

        [Test]
        public void EnemyCharacter_DescribeReportsLootAndAggro()
        {
            var enemyGo = Track(new GameObject("Goblin"));
            var enemy = enemyGo.AddComponent<EnemyCharacter>();
            StringAssert.Contains("ENEMY Goblin", enemy.Describe());
            StringAssert.Contains("loot: 25g", enemy.Describe());
        }

        [Test]
        public void Character_PolymorphismThroughBaseReference()
        {
            var playerGo = Track(new GameObject("Hero"));
            Character player = playerGo.AddComponent<PlayerCharacter>();
            var enemyGo = Track(new GameObject("Goblin"));
            Character enemy = enemyGo.AddComponent<EnemyCharacter>();

            var roster = new List<Character> { player, enemy };
            StringAssert.Contains("PLAYER", roster[0].Describe());
            StringAssert.Contains("ENEMY", roster[1].Describe());

            int before = enemy.Stats.CurrentHealth;
            roster[0].Attack(enemy); // dispatches to PlayerCharacter.Attack
            Assert.Less(enemy.Stats.CurrentHealth, before);
        }

        [Test]
        public void ObjectPool_PrewarmGetReleaseRecycles()
        {
            var parent = Track(new GameObject("PoolParent"));
            var prefabGo = Track(new GameObject("Pooled"));
            var prefab = prefabGo.AddComponent<EnemyCharacter>();

            var pool = new ObjectPool<EnemyCharacter>(prefab, 2, parent.transform);
            Assert.AreEqual(2, pool.AvailableCount);
            Assert.AreEqual(0, pool.InUseCount);

            var instance = pool.Get(Vector3.zero, Quaternion.identity);
            Assert.IsTrue(instance.gameObject.activeSelf);
            Assert.AreEqual(1, pool.AvailableCount);
            Assert.AreEqual(1, pool.InUseCount);

            pool.Release(instance);
            Assert.IsFalse(instance.gameObject.activeSelf);
            Assert.AreEqual(2, pool.AvailableCount);
            Assert.AreEqual(0, pool.InUseCount);
        }

        [Test]
        public void TryDamage_OnGameObjectWithCharacterDealsDamage()
        {
            var go = Track(new GameObject("Goblin"));
            go.AddComponent<EnemyCharacter>();
            Assert.IsTrue(go.TryDamage(12));
        }

        [Test]
        public void TryDamage_OnPlainGameObjectReturnsFalse()
        {
            var go = Track(new GameObject("Crate"));
            Assert.IsFalse(go.TryDamage(12));
        }

        [Test]
        public void TryDamage_OnNullReturnsFalse()
        {
            GameObject missing = null;
            Assert.IsFalse(missing.TryDamage(12));
        }
    }
}
