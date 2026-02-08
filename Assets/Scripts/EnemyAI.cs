using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public Transform[] waypoints;
    public LayerMask obstacleMask;
    public float viewDistance = 15f;
    public float viewAngle = 50f;
    public float proximityRadius = 5f;
    public float waitAtWaypoint = 3f;

    private NavMeshAgent agent;
    private int currentWaypointIndex = 0;
    private bool isWaiting = false;
    private bool canSeePlayer = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (waypoints.Length > 0) GoToNextWaypoint();
    }

    void Update()
    {
        if (!agent.isOnNavMesh)
        {
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 2.0f, NavMesh.AllAreas))
            {
                agent.Warp(hit.position);
            }
            return;
        }

        DetectPlayer();

        if (canSeePlayer)
        {
            StopAllCoroutines();
            isWaiting = false;
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            PatrolLogic();
        }
    }

    void DetectPlayer()
    {
        float dist = Vector3.Distance(transform.position, player.position);
        bool inProximity = dist < proximityRadius;
        Vector3 dirToPlayer = (player.position - transform.position).normalized;
        float angle = Vector3.Angle(transform.forward, dirToPlayer);
        bool inViewCone = (dist < viewDistance && angle < viewAngle);

        if (inProximity || inViewCone)
        {
            if (!Physics.Linecast(transform.position + Vector3.up, player.position + Vector3.up, obstacleMask))
            {
                canSeePlayer = true;
                return;
            }
        }

        canSeePlayer = false;
    }

    void PatrolLogic()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.6f && !isWaiting)
        {
            StartCoroutine(WaitAndMove());
        }

        if (agent.hasPath && agent.pathStatus != NavMeshPathStatus.PathComplete)
        {
            ResetToNearestWaypoint();
        }
    }

    IEnumerator WaitAndMove()
    {
        isWaiting = true;
        agent.isStopped = true;
        yield return new WaitForSeconds(waitAtWaypoint);

        if (!canSeePlayer)
        {
            agent.isStopped = false;
            GoToNextWaypoint();
        }
        isWaiting = false;
    }

    void GoToNextWaypoint()
    {
        if (waypoints.Length == 0) return;
        agent.SetDestination(waypoints[currentWaypointIndex].position);
        currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
    }

    void ResetToNearestWaypoint()
    {
        float closest = Mathf.Infinity;
        for (int i = 0; i < waypoints.Length; i++)
        {
            float d = Vector3.Distance(transform.position, waypoints[i].position);
            if (d < closest) { closest = d; currentWaypointIndex = i; }
        }
        GoToNextWaypoint();
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, proximityRadius);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewDistance);
    }
}