using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace UnityLearn.JuniorProgrammer.EditModeTests
{
    /// <summary>
    /// EditMode tests for the Junior Programmer core-loop scripts
    /// (Units 1-3, 5 and 7). Run via Window ▸ General ▸ Test Runner ▸ EditMode.
    /// </summary>
    public class JuniorProgrammerEditModeTests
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
        public void PlayerController_HasTutorialDefaults()
        {
            var go = Track(new GameObject("Car"));
            var pc = go.AddComponent<PlayerController>();
            Assert.AreEqual(20f, pc.speed, 0.001f);
            Assert.AreEqual(45f, pc.turnSpeed, 0.001f);
        }

        [Test]
        public void PlaneController_HasChallengeDefaults()
        {
            var go = Track(new GameObject("Plane"));
            var pc = go.AddComponent<PlaneController>();
            Assert.AreEqual(30f, pc.speed, 0.001f);
            Assert.AreEqual(60f, pc.pitchSpeed, 0.001f);
            Assert.AreEqual(45f, pc.turnSpeed, 0.001f);
        }

        [Test]
        public void MoveForward_HasTutorialDefaults()
        {
            var go = Track(new GameObject("Projectile"));
            var mf = go.AddComponent<MoveForward>();
            Assert.AreEqual(30f, mf.speed, 0.001f);
            Assert.AreEqual(30f, mf.zDestroyBound, 0.001f);
        }

        [Test]
        public void MoveLeft_HasRunnerDefaults()
        {
            var go = Track(new GameObject("Obstacle"));
            var ml = go.AddComponent<MoveLeft>();
            Assert.AreEqual(30f, ml.speed, 0.001f);
            Assert.AreEqual(-15f, ml.leftBound, 0.001f);
        }

        [Test]
        public void SpawnManager_HasStampedeDefaults()
        {
            var go = Track(new GameObject("Spawn Manager"));
            var sm = go.AddComponent<SpawnManager>();
            Assert.AreEqual(2f, sm.spawnInterval, 0.001f);
            Assert.AreEqual(20f, sm.xRange, 0.001f);
            Assert.AreEqual(25f, sm.spawnZ, 0.001f);
            Assert.AreEqual(-8f, sm.animalSpeed, 0.001f);
        }

        [Test]
        public void SpawnRandomAnimal_WithNoPrefabs_DoesNotThrow()
        {
            var go = Track(new GameObject("Spawn Manager"));
            var sm = go.AddComponent<SpawnManager>();
            sm.animalPrefabs = null;
            Assert.DoesNotThrow(() => sm.SpawnRandomAnimal());
            sm.animalPrefabs = new GameObject[0];
            Assert.DoesNotThrow(() => sm.SpawnRandomAnimal());
        }

        [Test]
        public void TopDownPlayer_HasLessonDefaults()
        {
            var go = Track(new GameObject("Player"));
            var tp = go.AddComponent<TopDownPlayer>();
            Assert.AreEqual(10f, tp.speed, 0.001f);
            Assert.AreEqual(10f, tp.xRange, 0.001f);
            Assert.AreEqual(30f, tp.projectileSpeed, 0.001f);
        }

        [Test]
        public void PlayerJump_HasJumpDefaultsAndRigidbody()
        {
            var go = Track(new GameObject("Runner"));
            var pj = go.AddComponent<PlayerJump>();
            Assert.AreEqual(10f, pj.jumpForce, 0.001f);
            Assert.IsTrue(pj.isOnGround);
            Assert.AreEqual(2f, pj.gravityModifier, 0.001f);
            Assert.IsNotNull(go.GetComponent<Rigidbody>()); // RequireComponent
        }

        [Test]
        public void RepeatBackground_StartCachesPositionAndWidth()
        {
            var go = Track(GameObject.CreatePrimitive(PrimitiveType.Cube));
            go.transform.position = new Vector3(5f, 0f, 0f);
            var rb = go.AddComponent<RepeatBackground>();
            ReflectionTestUtil.InvokePrivate(rb, "Start");
            Assert.AreEqual(new Vector3(5f, 0f, 0f),
                (Vector3)ReflectionTestUtil.GetPrivateField(rb, "startPos"));
            // Primitive cube collider bounds are 1 unit wide.
            Assert.AreEqual(1f, (float)ReflectionTestUtil.GetPrivateField(rb, "repeatWidth"), 0.001f);
        }

        [Test]
        public void FollowPlayerCamera_HasOffsetDefault()
        {
            var go = Track(new GameObject("Main Camera"));
            var cam = go.AddComponent<FollowPlayerCamera>();
            Assert.AreEqual(new Vector3(0f, 5f, -8f), cam.cameraOffset);
        }

        [Test]
        public void FollowPlayerCamera_StartFindsTaggedPlayer()
        {
            var player = Track(new GameObject("Hero"));
            player.tag = "Player";
            var go = Track(new GameObject("Main Camera"));
            var cam = go.AddComponent<FollowPlayerCamera>();
            ReflectionTestUtil.InvokePrivate(cam, "Start");
            Assert.AreSame(player.transform, cam.player);
        }

        [Test]
        public void GameManagerScore_AddScoreAccumulates()
        {
            var go = Track(new GameObject("Game Manager"));
            var gm = go.AddComponent<GameManagerScore>();
            Assert.IsTrue(gm.isGameActive);
            gm.AddScore(5);
            gm.AddScore(3);
            Assert.AreEqual(8, gm.score);
        }

        [Test]
        public void GameManagerScore_GameOverStopsGame()
        {
            var go = Track(new GameObject("Game Manager"));
            var gm = go.AddComponent<GameManagerScore>();
            gm.GameOver();
            Assert.IsFalse(gm.isGameActive);
        }

        [Test]
        public void DetectCollisions_GameOverEventReachesSubscriber()
        {
            var go = Track(new GameObject("Food"));
            var dc = go.AddComponent<DetectCollisions>();
            var animal = Track(new GameObject("Animal"));
            animal.tag = "Animal";
            var animalCollider = animal.AddComponent<BoxCollider>();

            bool raised = false;
            Action handler = () => raised = true;
            DetectCollisions.OnGameOver += handler;
            try
            {
                ReflectionTestUtil.InvokePrivate(dc, "OnCollisionEnter",
                    new Collision(new[] { animalCollider }));
            }
            finally
            {
                DetectCollisions.OnGameOver -= handler;
            }
            Assert.IsTrue(raised);
        }

        [Test]
        public void MainManager_SaveBestScoreKeepsHigherScore()
        {
            var go = Track(new GameObject("Main Manager"));
            var mm = go.AddComponent<MainManager>();
            mm.data.bestScore = 10;
            mm.data.playerName = "Ada";
            mm.SaveBestScore("Bo", 5); // lower score: ignored
            Assert.AreEqual(10, mm.data.bestScore);
            Assert.AreEqual("Ada", mm.data.playerName);
        }

        [Test]
        public void MainManager_LoadSaveWithNoFile_KeepsDefaults()
        {
            var go = Track(new GameObject("Main Manager"));
            var mm = go.AddComponent<MainManager>();
            mm.data.playerName = "Default";
            mm.data.bestScore = 7;
            Assert.DoesNotThrow(() => mm.LoadSave());
            // Without a save file on disk the in-memory defaults survive.
            Assert.AreEqual("Default", mm.data.playerName);
            Assert.AreEqual(7, mm.data.bestScore);
        }
    }
}
