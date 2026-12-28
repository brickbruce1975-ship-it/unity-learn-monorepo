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

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class HeaderAttribute : Attribute
    {
        public HeaderAttribute(string header) { }
    }

    public static class Debug
    {
        public static void Log(object message) { }
        public static void LogWarning(object message) { }
        public static void LogError(object message) { }
    }

    public static class Time
    {
        public static float deltaTime = 0.016f;
        public static float unscaledDeltaTime = 0.016f;
    }

    public struct Vector3
    {
        public float x, y, z;
        public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public static Vector3 zero => new Vector3(0f, 0f, 0f);
        public static Vector3 one => new Vector3(1f, 1f, 1f);
        public float magnitude => (float)Math.Sqrt(x * x + y * y + z * z);
        public Vector3 normalized
        {
            get
            {
                float m = magnitude;
                return m > 0f ? new Vector3(x / m, y / m, z / m) : zero;
            }
        }
        public static Vector3 operator +(Vector3 a, Vector3 b) => new Vector3(a.x + b.x, a.y + b.y, a.z + b.z);
        public static Vector3 operator -(Vector3 a, Vector3 b) => new Vector3(a.x - b.x, a.y - b.y, a.z - b.z);
        public static Vector3 operator *(Vector3 v, float s) => new Vector3(v.x * s, v.y * s, v.z * s);
        public static bool operator ==(Vector3 a, Vector3 b) => a.x == b.x && a.y == b.y && a.z == b.z;
        public static bool operator !=(Vector3 a, Vector3 b) => !(a == b);
        public override bool Equals(object obj) => obj is Vector3 v && this == v;
        public override int GetHashCode() => (x, y, z).GetHashCode();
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
        // Unity semantics: Component.name proxies the GameObject's name.
        public new string name
        {
            get => gameObject.name;
            set => gameObject.name = value;
        }
        internal void Attach(GameObject go) => owner = go;
    }

    public class MonoBehaviour : Component { }

    public class GameObject : Object
    {
        private readonly Transform _transform = new Transform();
        public bool ActiveSelf { get; private set; } = true;
        public Transform transform => _transform;
        private readonly System.Collections.Generic.List<Component> components = new System.Collections.Generic.List<Component>();
        public GameObject() { _transform.Attach(this); }
        public void SetActive(bool value) => ActiveSelf = value;
        public T AddComponent<T>() where T : Component, new()
        {
            var c = new T();
            c.Attach(this);
            components.Add(c);
            return c;
        }
        public T GetComponent<T>() where T : class
        {
            foreach (var c in components)
                if (c is T match) return match;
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
