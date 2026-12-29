using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace UnityLearn.Essentials.EditModeTests
{
    /// <summary>
    /// EditMode tests for the Unity Essentials companion scripts.
    /// Run via Window ▸ General ▸ Test Runner ▸ EditMode in the Editor.
    /// </summary>
    public class EssentialsEditModeTests
    {
        private readonly List<GameObject> _created = new List<GameObject>();
        private readonly List<Object> _createdObjects = new List<Object>();

        private GameObject Track(GameObject go)
        {
            _created.Add(go);
            return go;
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
        public void RotatingCollectible_HasDefaultSpeed90()
        {
            var go = Track(new GameObject("Rotating"));
            var rot = go.AddComponent<RotatingCollectible>();
            Assert.AreEqual(90f, rot.rotationSpeed, 0.001f);
        }

        [Test]
        public void PlayerMovement_HasTutorialDefaults()
        {
            var go = Track(new GameObject("Player"));
            var movement = go.AddComponent<PlayerMovement>();
            Assert.AreEqual(6f, movement.speed, 0.001f);
            Assert.AreEqual(180f, movement.rotationSpeed, 0.001f);
        }

        [Test]
        public void PlayerMovement_AwakeCachesRigidbody()
        {
            var go = Track(new GameObject("Player"));
            // RequireComponent(typeof(Rigidbody)) adds the body automatically.
            var movement = go.AddComponent<PlayerMovement>();
            ReflectionTestUtil.InvokePrivate(movement, "Awake");
            var rb = go.GetComponent<Rigidbody>();
            Assert.IsNotNull(rb);
            Assert.AreSame(rb, ReflectionTestUtil.GetPrivateField(movement, "rb"));
        }

        [Test]
        public void Collectible_HasPlayerTagDefault()
        {
            var go = Track(new GameObject("Pickup"));
            var collectible = go.AddComponent<Collectible>();
            Assert.AreEqual("Player", collectible.playerTag);
            Assert.IsNull(collectible.pickupParticles);
        }

        [Test]
        public void Collectible_AwakeMarksColliderAsTrigger()
        {
            var go = Track(new GameObject("Pickup"));
            var collectible = go.AddComponent<Collectible>();
            ReflectionTestUtil.InvokePrivate(collectible, "Awake");
            Assert.IsTrue(go.GetComponent<Collider>().isTrigger);
        }

        [Test]
        public void Collectible_IgnoresNonPlayerObjects()
        {
            var go = Track(new GameObject("Pickup"));
            var collectible = go.AddComponent<Collectible>();
            var other = Track(new GameObject("Rock")); // untagged
            var otherCollider = other.AddComponent<BoxCollider>();
            ReflectionTestUtil.InvokePrivate(collectible, "OnTriggerEnter", otherCollider);
            Assert.IsTrue(go.activeSelf);
        }

        [Test]
        public void BouncyBall_HasTutorialDefaults()
        {
            var go = Track(new GameObject("Ball"));
            var ball = go.AddComponent<BouncyBall>();
            Assert.AreEqual(0.85f, ball.bounciness, 0.001f);
            Assert.AreEqual(6f, ball.launchForce, 0.001f);
            Assert.AreEqual(0.6f, ball.launchDirection.x, 0.001f);
            Assert.AreEqual(0.7f, ball.launchDirection.y, 0.001f);
            Assert.AreEqual(0.4f, ball.launchDirection.z, 0.001f);
        }

        [Test]
        public void BouncyBall_AwakeCreatesBouncyPhysicsMaterial()
        {
            var go = Track(new GameObject("Ball"));
            var ball = go.AddComponent<BouncyBall>();
            ReflectionTestUtil.InvokePrivate(ball, "Awake");
            var sphere = go.GetComponent<SphereCollider>();
            Assert.IsNotNull(sphere);
            Assert.IsNotNull(sphere.material);
            _createdObjects.Add(sphere.material);
            Assert.AreEqual(0.85f, sphere.material.bounciness, 0.001f);
            Assert.AreEqual(PhysicsMaterialCombine.Maximum, sphere.material.bounceCombine);
            Assert.AreEqual(PhysicsMaterialCombine.Minimum, sphere.material.frictionCombine);
        }
    }
}
