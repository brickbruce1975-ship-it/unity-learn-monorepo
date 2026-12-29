using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace UnityLearn.VRDevelopment.EditModeTests
{
    /// <summary>
    /// EditMode tests for the VR Development companion scripts
    /// (balloon inflator, comfort settings, keypad door, scanner).
    /// Run via Window ▸ General ▸ Test Runner ▸ EditMode.
    /// </summary>
    public class VrDevelopmentEditModeTests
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
        public void BalloonInflator_HasMissionDefaults()
        {
            var go = Track(new GameObject("Balloon"));
            var balloon = go.AddComponent<BalloonInflator>();
            Assert.AreEqual(0.4f, balloon.inflateRate, 0.001f);
            Assert.AreEqual(0.15f, balloon.deflateRate, 0.001f);
            Assert.AreEqual(2.5f, balloon.maxScale, 0.001f);
            Assert.AreEqual(0.3f, balloon.minScale, 0.001f);
        }

        [Test]
        public void BalloonInflator_StartAndStopInflatingTogglesFlag()
        {
            var go = Track(new GameObject("Balloon"));
            var balloon = go.AddComponent<BalloonInflator>();
            Assert.IsFalse((bool)ReflectionTestUtil.GetPrivateField(balloon, "inflating"));
            balloon.StartInflating();
            Assert.IsTrue((bool)ReflectionTestUtil.GetPrivateField(balloon, "inflating"));
            balloon.StopInflating();
            Assert.IsFalse((bool)ReflectionTestUtil.GetPrivateField(balloon, "inflating"));
        }

        [Test]
        public void ComfortSettings_HasQuestComfortDefaults()
        {
            var go = Track(new GameObject("Comfort"));
            var comfort = go.AddComponent<ComfortSettings>();
            Assert.AreEqual(80f, comfort.comfortFov, 0.001f);
            Assert.AreEqual(72f, comfort.targetFrameRate, 0.001f);
            Assert.AreEqual(2f, comfort.checkInterval, 0.001f);
        }

        [Test]
        public void KeypadDoor_HasDefaultCodeAndSlideSettings()
        {
            var go = Track(new GameObject("Keypad Door"));
            var door = go.AddComponent<KeypadDoor>();
            Assert.AreEqual("2580", door.correctCode);
            Assert.AreEqual(3f, door.slideDistance, 0.001f);
            Assert.AreEqual(2f, door.slideSpeed, 0.001f);
        }

        [Test]
        public void KeypadDoor_CorrectCodeUnlocks()
        {
            var go = Track(new GameObject("Keypad Door"));
            var door = go.AddComponent<KeypadDoor>();
            door.PressDigit('2');
            door.PressDigit('5');
            door.PressDigit('8');
            Assert.IsFalse((bool)ReflectionTestUtil.GetPrivateField(door, "open"));
            door.PressDigit('0');
            Assert.IsTrue((bool)ReflectionTestUtil.GetPrivateField(door, "open"));
        }

        [Test]
        public void KeypadDoor_WrongCodeStaysLockedAndClearsEntry()
        {
            var go = Track(new GameObject("Keypad Door"));
            var door = go.AddComponent<KeypadDoor>();
            door.PressDigit('1');
            door.PressDigit('1');
            door.PressDigit('1');
            door.PressDigit('1');
            Assert.IsFalse((bool)ReflectionTestUtil.GetPrivateField(door, "open"));
            Assert.AreEqual("", (string)ReflectionTestUtil.GetPrivateField(door, "entered"));
        }

        [Test]
        public void KeypadDoor_PresentKeycardUnlocks()
        {
            var go = Track(new GameObject("Keypad Door"));
            var door = go.AddComponent<KeypadDoor>();
            door.PresentKeycard();
            Assert.IsTrue((bool)ReflectionTestUtil.GetPrivateField(door, "open"));
        }

        [Test]
        public void KeypadDoor_AwakeCapturesClosedPosition()
        {
            var panel = Track(new GameObject("Door Panel"));
            panel.transform.position = new Vector3(1f, 2f, 3f);
            var go = Track(new GameObject("Keypad Door"));
            var door = go.AddComponent<KeypadDoor>();
            door.doorPanel = panel.transform;
            ReflectionTestUtil.InvokePrivate(door, "Awake");
            Assert.AreEqual(new Vector3(1f, 2f, 3f),
                (Vector3)ReflectionTestUtil.GetPrivateField(door, "closedPos"));
        }

        [Test]
        public void Scanner_HasMissionDefaults()
        {
            var go = Track(new GameObject("Scanner"));
            var scanner = go.AddComponent<Scanner>();
            Assert.AreEqual(10f, scanner.maxDistance, 0.001f);
            Assert.AreEqual("Fire1", scanner.scanButton);
        }

        [Test]
        public void Scanner_AwakeDefaultsOriginToOwnTransform()
        {
            var go = Track(new GameObject("Scanner"));
            var scanner = go.AddComponent<Scanner>();
            ReflectionTestUtil.InvokePrivate(scanner, "Awake");
            Assert.AreSame(go.transform, scanner.scannerOrigin);
        }
    }
}
