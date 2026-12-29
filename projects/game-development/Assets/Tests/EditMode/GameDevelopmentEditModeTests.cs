using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace UnityLearn.GameDevelopment.EditModeTests
{
    /// <summary>
    /// EditMode tests for the Game Development companion scripts
    /// (Roll-a-Ball, 2D flyer, NavMesh chase, audio triggers).
    /// Run via Window ▸ General ▸ Test Runner ▸ EditMode.
    /// </summary>
    public class GameDevelopmentEditModeTests
    {
        private readonly List<GameObject> _created = new List<GameObject>();

        private GameObject Track(GameObject go)
        {
            _created.Add(go);
            return go;
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = _created.Count - 1; i >= 0; i--)
                if (_created[i] != null) UnityEngine.Object.DestroyImmediate(_created[i]);
            _created.Clear();
        }

        [Test]
        public void ScoreCounter_AddScoreAccumulatesAndWinsAtTotal()
        {
            var go = Track(new GameObject("Score"));
            var counter = go.AddComponent<ScoreCounter>();
            counter.totalPickups = 3;
            counter.AddScore(1);
            counter.AddScore(2);
            Assert.AreEqual(3, (int)ReflectionTestUtil.GetPrivateField(counter, "score"));
        }

        [Test]
        public void ScoreCounter_DefaultTotalPickupsIsTwelve()
        {
            var go = Track(new GameObject("Score"));
            var counter = go.AddComponent<ScoreCounter>();
            Assert.AreEqual(12, counter.totalPickups);
        }

        [Test]
        public void CameraFollow_HasTutorialOffset()
        {
            var go = Track(new GameObject("Main Camera"));
            var follow = go.AddComponent<CameraFollow>();
            Assert.AreEqual(new Vector3(0f, 8f, -10f), follow.offset);
        }

        [Test]
        public void CameraFollow_LateUpdateKeepsOffsetFromTarget()
        {
            var target = Track(new GameObject("Ball"));
            target.transform.position = new Vector3(2f, 0f, 3f);
            var go = Track(new GameObject("Main Camera"));
            var follow = go.AddComponent<CameraFollow>();
            follow.target = target.transform;
            ReflectionTestUtil.InvokePrivate(follow, "LateUpdate");
            Assert.AreEqual(new Vector3(2f, 8f, -7f), go.transform.position);
        }

        [Test]
        public void Pickup_HasDefaultPoints()
        {
            var go = Track(new GameObject("Pickup"));
            var pickup = go.AddComponent<Pickup>();
            Assert.AreEqual(1, pickup.points);
        }

        [Test]
        public void Pickup_AwakeMarksColliderAsTrigger()
        {
            var go = Track(new GameObject("Pickup"));
            var pickup = go.AddComponent<Pickup>();
            ReflectionTestUtil.InvokePrivate(pickup, "Awake");
            Assert.IsTrue(go.GetComponent<Collider>().isTrigger);
        }

        [Test]
        public void Pickup_IgnoresNonPlayerObjects()
        {
            var go = Track(new GameObject("Pickup"));
            var pickup = go.AddComponent<Pickup>();
            var other = Track(new GameObject("Rock")); // untagged
            var col = other.AddComponent<BoxCollider>();
            ReflectionTestUtil.InvokePrivate(pickup, "OnTriggerEnter", col);
            Assert.IsTrue(go.activeSelf);
        }

        [Test]
        public void GameManager2D_StartsAtZeroScore()
        {
            var go = Track(new GameObject("Game Manager"));
            var gm = go.AddComponent<GameManager2D>();
            Assert.AreEqual(0, gm.score);
        }

        [Test]
        public void AudioTrigger_HasDefaultPitchVariance()
        {
            var go = Track(new GameObject("Audio Trigger"));
            var trigger = go.AddComponent<AudioTrigger>();
            Assert.AreEqual(0.15f, trigger.pitchVariance, 0.001f);
            Assert.IsNotNull(go.GetComponent<AudioSource>()); // RequireComponent
        }

        [Test]
        public void Obstacle2D_HasTutorialDefaults()
        {
            var go = Track(new GameObject("Obstacle"));
            var obstacle = go.AddComponent<Obstacle2D>();
            Assert.AreEqual(3f, obstacle.speed, 0.001f);
            Assert.AreEqual(12f, obstacle.boundX, 0.001f);
        }

        [Test]
        public void RollBallPlayer_HasDefaultMoveForce()
        {
            var go = Track(new GameObject("Ball"));
            var player = go.AddComponent<RollBallPlayer>();
            Assert.AreEqual(10f, player.moveForce, 0.001f);
            Assert.IsNotNull(go.GetComponent<Rigidbody>()); // RequireComponent
        }

        [Test]
        public void Player2D_HasDefaultSpeed()
        {
            var go = Track(new GameObject("Flyer"));
            var player = go.AddComponent<Player2D>();
            Assert.AreEqual(8f, player.speed, 0.001f);
        }

        [Test]
        public void EnemyChase_RequiresNavMeshAgent()
        {
            var go = Track(new GameObject("Enemy"));
            go.AddComponent<EnemyChase>();
            Assert.IsNotNull(go.GetComponent<UnityEngine.AI.NavMeshAgent>());
        }
    }
}
