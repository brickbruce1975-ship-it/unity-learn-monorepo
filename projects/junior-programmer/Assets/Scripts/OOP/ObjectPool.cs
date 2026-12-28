using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Junior Programmer — Unit 8 + profiling lesson: GENERICS + object pooling.
///
/// Instantiate/Destroy churn causes GC spikes — exactly what the Profiler
/// lesson tells you to hunt. A pool pre-creates N objects and recycles them:
/// Get() activates one, Release() deactivates it for reuse. Generic &lt;T&gt; so
/// the same pool class serves enemies, projectiles, pickups…
///
/// Pairs with EnemyCharacter.HandleDeath (which hides instead of destroying).
/// </summary>
public class ObjectPool<T> where T : Component
{
    private readonly T prefab;
    private readonly Transform parent;
    private readonly Queue<T> available = new Queue<T>();
    private readonly HashSet<T> inUse = new HashSet<T>();

    public int AvailableCount => available.Count;
    public int InUseCount => inUse.Count;

    public ObjectPool(T prefab, int prewarmCount, Transform parent)
    {
        this.prefab = prefab;
        this.parent = parent;
        for (int i = 0; i < prewarmCount; i++)
        {
            var instance = Object.Instantiate(prefab, parent);
            instance.gameObject.SetActive(false);
            available.Enqueue(instance);
        }
    }

    /// <summary>Grab an instance (creates one only if the pool is empty).</summary>
    public T Get(Vector3 position, Quaternion rotation)
    {
        T instance = available.Count > 0
            ? available.Dequeue()
            : Object.Instantiate(prefab, parent);
        instance.transform.SetPositionAndRotation(position, rotation);
        instance.gameObject.SetActive(true);
        inUse.Add(instance);
        return instance;
    }

    /// <summary>Return an instance for reuse instead of Destroy()-ing it.</summary>
    public void Release(T instance)
    {
        if (instance == null || !inUse.Remove(instance)) return;
        instance.gameObject.SetActive(false);
        available.Enqueue(instance);
    }

    public void ReleaseAll()
    {
        foreach (var instance in new List<T>(inUse)) Release(instance);
    }
}
