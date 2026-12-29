using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace UnityLearn.MobileAR.EditModeTests
{
    /// <summary>
    /// EditMode tests for the Mobile AR companion scripts. Only the
    /// device-independent FaceFilterSwitcher is tested here: the
    /// AR Foundation scripts (PlanePlacer, ImageTrackerHandler) need a
    /// running AR session and are exercised on-device per the pathway.
    /// Run via Window ▸ General ▸ Test Runner ▸ EditMode.
    /// </summary>
    public class MobileArEditModeTests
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
            PlayerPrefs.DeleteKey("AR_GlassesSet");
            PlayerPrefs.DeleteKey("AR_GlassesColor");
        }

        private FaceFilterSwitcher MakeSwitcher(out GameObject[] sets)
        {
            sets = new[]
            {
                Track(new GameObject("Glasses A")),
                Track(new GameObject("Glasses B")),
                Track(new GameObject("Glasses C")),
            };
            var go = Track(new GameObject("Face Filter Switcher"));
            var switcher = go.AddComponent<FaceFilterSwitcher>();
            switcher.accessorySets = sets;
            return switcher;
        }

        [Test]
        public void ShowSet_ActivatesOnlyTheRequestedSet()
        {
            var switcher = MakeSwitcher(out var sets);
            switcher.ShowSet(1);
            Assert.IsFalse(sets[0].activeSelf);
            Assert.IsTrue(sets[1].activeSelf);
            Assert.IsFalse(sets[2].activeSelf);
        }

        [Test]
        public void ShowSet_ClampsOutOfRangeIndex()
        {
            var switcher = MakeSwitcher(out var sets);
            switcher.ShowSet(99); // clamps to the last set
            Assert.IsFalse(sets[0].activeSelf);
            Assert.IsFalse(sets[1].activeSelf);
            Assert.IsTrue(sets[2].activeSelf);
            Assert.AreEqual(2, (int)ReflectionTestUtil.GetPrivateField(switcher, "currentSet"));
        }

        [Test]
        public void ShowSet_NegativeIndexClampsToFirstSet()
        {
            var switcher = MakeSwitcher(out var sets);
            switcher.ShowSet(-5);
            Assert.IsTrue(sets[0].activeSelf);
            Assert.AreEqual(0, (int)ReflectionTestUtil.GetPrivateField(switcher, "currentSet"));
        }

        [Test]
        public void ShowSet_PersistsChoiceInPlayerPrefs()
        {
            var switcher = MakeSwitcher(out _);
            switcher.ShowSet(2);
            Assert.AreEqual(2, PlayerPrefs.GetInt("AR_GlassesSet", -1));
        }

        [Test]
        public void ApplyColor_RecoloursAllAccessoryRenderers()
        {
            var switcher = MakeSwitcher(out var sets);
            var red = Track(new Material(Shader.Find("Standard")));
            var blue = Track(new Material(Shader.Find("Standard")));
            // Each set gets a child cube with a renderer to recolour.
            foreach (var set in sets)
            {
                var child = Track(GameObject.CreatePrimitive(PrimitiveType.Cube));
                child.transform.SetParent(set.transform);
            }
            switcher.frameMaterials = new[] { red, blue };
            switcher.ApplyColor(1);
            foreach (var set in sets)
            {
                var rend = set.GetComponentInChildren<Renderer>();
                Assert.IsNotNull(rend);
                Assert.AreSame(blue, rend.material);
            }
        }

        [Test]
        public void ApplyColor_PersistsChoiceInPlayerPrefs()
        {
            var switcher = MakeSwitcher(out _);
            var red = Track(new Material(Shader.Find("Standard")));
            switcher.frameMaterials = new[] { red };
            switcher.ApplyColor(0);
            Assert.AreEqual(0, PlayerPrefs.GetInt("AR_GlassesColor", -1));
        }

        [Test]
        public void ShowSet_WithNoAccessorySets_DoesNotThrow()
        {
            var go = Track(new GameObject("Face Filter Switcher"));
            var switcher = go.AddComponent<FaceFilterSwitcher>();
            switcher.accessorySets = null;
            Assert.DoesNotThrow(() => switcher.ShowSet(0));
        }
    }
}
