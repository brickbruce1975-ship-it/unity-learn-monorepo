using UnityEngine;

/// <summary>
/// Unity Essentials — 3D Essentials: "Make a bouncy ball".
/// Gives the sphere a lively physics material and a launch impulse so it
/// bounces off the ramp toward the corner of the room.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class BouncyBall : MonoBehaviour
{
    [Range(0f, 1f)] public float bounciness = 0.85f;
    public Vector3 launchDirection = new Vector3(0.6f, 0.7f, 0.4f);
    public float launchForce = 6f;

    private void Awake()
    {
        var sphere = GetComponent<SphereCollider>();
        if (sphere == null) sphere = gameObject.AddComponent<SphereCollider>();
        var mat = new PhysicsMaterial("BouncyBallMat")
        {
            bounciness = bounciness,
            frictionCombine = PhysicsMaterialCombine.Minimum,
            bounceCombine = PhysicsMaterialCombine.Maximum
        };
        sphere.material = mat;

        var rb = GetComponent<Rigidbody>();
        rb.AddForce(launchDirection.normalized * launchForce, ForceMode.Impulse);
    }
}
