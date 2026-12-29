using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace UnityLearn.CreativeCore.EditModeTests
{
    /// <summary>
    /// EditMode tests for the Creative Core companion scripts
    /// (animation, audio ambience, camera/light rigs, materials).
    /// Run via Window ▸ General ▸ Test Runner ▸ EditMode.
    /// </summary>
    public class CreativeCoreEditModeTests
    {
        private readonly List<GameObject> _created = new List<GameObject>();
        private readonly List<Object> _createdObjects = new List<Object>();

        private GameObject Track(GameObject go)
        {
            _created.Add(go);
            return go;
        }

        private Material Track(Material mat)
        {
            _createdObjects.Add(mat);
            return mat;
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
        public void AnimatorDemo_HasTutorialDefaults()
        {
            var go = Track(new GameObject("Character"));
            var demo = go.AddComponent<AnimatorDemo>();
            Assert.AreEqual("Speed", demo.speedParam);
            Assert.AreEqual("Jump", demo.jumpTrigger);
            Assert.AreEqual(3f, demo.moveSpeed, 0.001f);
            Assert.IsNotNull(go.GetComponent<Animator>()); // RequireComponent
        }

        [Test]
        public void AudioAmbience_DefaultBlendIsHalfway()
        {
            var go = Track(new GameObject("Ambience"));
            var ambience = go.AddComponent<AudioAmbience>();
            Assert.AreEqual(0.5f, ambience.blend, 0.001f);
        }

        [Test]
        public void AudioAmbience_UpdateCrossfadesLayers()
        {
            var go = Track(new GameObject("Ambience"));
            var layerA = go.AddComponent<AudioSource>();
            var layerBGo = Track(new GameObject("Layer B"));
            var layerB = layerBGo.AddComponent<AudioSource>();
            var ambience = go.AddComponent<AudioAmbience>();
            ambience.layerA = layerA;
            ambience.layerB = layerB;
            ambience.blend = 0.25f;
            ReflectionTestUtil.InvokePrivate(ambience, "Update");
            Assert.AreEqual(0.75f, layerA.volume, 0.001f);
            Assert.AreEqual(0.25f, layerB.volume, 0.001f);
        }

        [Test]
        public void CameraRig_HasStillLifeDefaults()
        {
            var go = Track(new GameObject("Camera Rig"));
            var rig = go.AddComponent<CameraRig>();
            Assert.AreEqual(8f, rig.distance, 0.001f);
            Assert.AreEqual(120f, rig.orbitSpeed, 0.001f);
            Assert.AreEqual(4f, rig.zoomSpeed, 0.001f);
            Assert.AreEqual(20f, (float)ReflectionTestUtil.GetPrivateField(rig, "pitch"), 0.001f);
        }

        [Test]
        public void LightRigController_HasLightingDefaults()
        {
            var go = Track(new GameObject("Key Light"));
            var rig = go.AddComponent<LightRigController>();
            Assert.AreEqual(3f, rig.dayIntensity, 0.001f);
            Assert.AreEqual(1.2f, rig.duskIntensity, 0.001f);
            Assert.AreEqual(0.05f, rig.cycleSpeed, 0.001f);
        }

        [Test]
        public void LightRigController_StartFindsLightComponent()
        {
            var go = Track(new GameObject("Key Light"));
            var light = go.AddComponent<Light>();
            var rig = go.AddComponent<LightRigController>();
            ReflectionTestUtil.InvokePrivate(rig, "Start");
            Assert.AreSame(light, rig.keyLight);
        }

        [Test]
        public void MaterialSwitcher_HasDefaultNextKey()
        {
            var go = Track(new GameObject("Still Life"));
            var switcher = go.AddComponent<MaterialSwitcher>();
            Assert.AreEqual(KeyCode.N, switcher.nextKey);
        }

        [Test]
        public void MaterialSwitcher_ApplySwapsRendererMaterial()
        {
            var matA = Track(new Material(Shader.Find("Standard")));
            var matB = Track(new Material(Shader.Find("Standard")));
            var go = Track(GameObject.CreatePrimitive(PrimitiveType.Cube));
            var switcher = go.AddComponent<MaterialSwitcher>();
            switcher.materials = new[] { matA, matB };

            ReflectionTestUtil.InvokePrivate(switcher, "Apply", 1);
            Assert.AreSame(matB, go.GetComponent<Renderer>().material);

            ReflectionTestUtil.InvokePrivate(switcher, "Apply", 0);
            Assert.AreSame(matA, go.GetComponent<Renderer>().material);
        }
    }
}
