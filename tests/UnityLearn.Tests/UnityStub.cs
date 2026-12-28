// Minimal UnityEngine stub so the REAL game scripts compile and run
// headlessly under plain .NET (dotnet test) in GitHub Actions — no Unity
// Editor required. Only the surface used by the linked production files
// (CharacterStats, ObjectPool, Weapon, IDamageable) is implemented.
// Behaviour mirrors Unity semantics for the members used:
//   Mathf.Clamp/Max, Object.Instantiate (fresh instance), GameObject.SetActive,
//   Transform.SetPositionAndRotation, ScriptableObject as a plain object.
using System;

namespace UnityEngine
{
    public static class Mathf
    {
        public static int Max(int a, int b) => Math.Max(a, b);
        public static float Max(float a, float b) => Math.Max(a, b);
        public static int Clamp(int value, int min, int max) => Math.Min(Math.Max(value, min), max);
        public static float Clamp(float value, float min, float max) => Math.Min(Math.Max(value, min), max);
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SerializeField : Attribute { }

    [AttributeUsage(AttributeTargets.Class)]
    public sealed class CreateAssetMenuAttribute : Attribute
    {
        public string menuName { get; set; }
        public string fileName { get; set; }
    }

    public struct Vector3
    {
        public float x, y, z;
        public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public static Vector3 zero => new Vector3(0f, 0f, 0f);
        public static Vector3 one => new Vector3(1f, 1f, 1f);
    }

    public struct Quaternion
    {
        public float x, y, z, w;
        public static Quaternion identity => new Quaternion { w = 1f };
    }

    public class Object
    {
        public string name;
        public static T Instantiate<T>(T original, Transform parent = null) where T : Object
        {
            var copy = (T)Activator.CreateInstance(typeof(T), nonPublic: true);
            copy.name = original != null ? original.name : null;
            return copy;
        }
    }

    public class Component : Object
    {
        private GameObject owner;
        public GameObject gameObject => owner ?? (owner = new GameObject());
        public Transform transform => gameObject.transform;
        internal void Attach(GameObject go) => owner = go;
    }

    public class GameObject : Object
    {
        private readonly Transform _transform = new Transform();
        public bool ActiveSelf { get; private set; } = true;
        public Transform transform => _transform;
        public GameObject() { _transform.Attach(this); }
        public void SetActive(bool value) => ActiveSelf = value;
        public T AddComponent<T>() where T : Component, new()
        {
            var c = new T();
            c.Attach(this);
            return c;
        }
        public T GetComponent<T>() where T : class
        {
            // Stub: only Character lookups are used (IDamageableExtensions.TryDamage);
            // tests attach components explicitly instead.
            return null;
        }
    }

    public class Transform : Component
    {
        public Vector3 position;
        public Quaternion rotation;
        public void SetPositionAndRotation(Vector3 p, Quaternion r) { position = p; rotation = r; }
    }

    public class ScriptableObject : Object
    {
        public static T CreateInstance<T>() where T : ScriptableObject, new() => new T();
    }
}
