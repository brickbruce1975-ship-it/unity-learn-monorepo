using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Game Development — Unit 2, "Adding AI Navigation": a NavMeshAgent enemy
/// that continuously paths toward the player. Requires a baked NavMesh
/// (Navigation window ▸ Bake) — see README.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyChase : MonoBehaviour
{
    public Transform player;
    private NavMeshAgent agent;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (player == null)
        {
            var found = GameObject.FindWithTag("Player");
            if (found != null) player = found.transform;
        }
    }

    private void Update()
    {
        if (player != null) agent.SetDestination(player.position);
    }
}
