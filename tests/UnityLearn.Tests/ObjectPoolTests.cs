using UnityEngine;
using Xunit;

/// <summary>
/// Unit tests for the generic pool:
/// projects/junior-programmer/Assets/Scripts/OOP/ObjectPool.cs
/// Runs against the real source via the UnityStub in this project.
/// </summary>
public class ObjectPoolTests
{
    private static ObjectPool<Transform> MakePool(int prewarm)
    {
        var prefab = new Transform();
        return new ObjectPool<Transform>(prefab, prewarm, parent: null);
    }

    [Fact]
    public void Constructor_PrewarmCreatesInactiveInstances()
    {
        var pool = MakePool(prewarm: 3);
        Assert.Equal(3, pool.AvailableCount);
        Assert.Equal(0, pool.InUseCount);
    }

    [Fact]
    public void Get_ActivatesInstanceAndSetsPose()
    {
        var pool = MakePool(prewarm: 1);
        var pos = new Vector3(1f, 2f, 3f);

        var instance = pool.Get(pos, Quaternion.identity);

        Assert.NotNull(instance);
        Assert.True(instance.gameObject.ActiveSelf);
        Assert.Equal(1f, instance.transform.position.x);
        Assert.Equal(2f, instance.transform.position.y);
        Assert.Equal(0, pool.AvailableCount);
        Assert.Equal(1, pool.InUseCount);
    }

    [Fact]
    public void Get_WhenPoolEmpty_InstantiatesNewOne()
    {
        var pool = MakePool(prewarm: 0);
        var instance = pool.Get(Vector3.zero, Quaternion.identity);
        Assert.NotNull(instance);
        Assert.Equal(1, pool.InUseCount);
    }

    [Fact]
    public void Release_DeactivatesAndReturnsToPool_ThenGetReusesIt()
    {
        var pool = MakePool(prewarm: 1);
        var first = pool.Get(Vector3.zero, Quaternion.identity);

        pool.Release(first);
        Assert.False(first.gameObject.ActiveSelf);
        Assert.Equal(1, pool.AvailableCount);
        Assert.Equal(0, pool.InUseCount);

        var second = pool.Get(new Vector3(9f, 0f, 0f), Quaternion.identity);
        Assert.Same(first, second); // recycled, not re-instantiated
        Assert.Equal(9f, second.transform.position.x);
    }

    [Fact]
    public void Release_DoubleRelease_IsIgnored()
    {
        var pool = MakePool(prewarm: 1);
        var instance = pool.Get(Vector3.zero, Quaternion.identity);
        pool.Release(instance);
        pool.Release(instance); // must not duplicate the pooled instance
        Assert.Equal(1, pool.AvailableCount);
    }

    [Fact]
    public void ReleaseAll_ReturnsEveryInUseInstance()
    {
        var pool = MakePool(prewarm: 2);
        pool.Get(Vector3.zero, Quaternion.identity);
        pool.Get(Vector3.zero, Quaternion.identity);
        Assert.Equal(2, pool.InUseCount);

        pool.ReleaseAll();
        Assert.Equal(0, pool.InUseCount);
        Assert.Equal(2, pool.AvailableCount);
    }

    [Fact]
    public void TryDamage_OnGameObjectWithoutCharacter_ReturnsFalse()
    {
        var go = new GameObject();
        Assert.False(DamageableExtensions.TryDamage(go, 10));
        Assert.False(DamageableExtensions.TryDamage(null, 10));
    }
}
