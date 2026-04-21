using UnityEngine;
using UnityEngine.AI;

public class Action_Patrol : Node
{
    private NavMeshAgent agent;
    private Transform[] waypoints;
    private int currentWaypointIndex = 0;

    public Action_Patrol(NavMeshAgent agent, Transform[] waypoints)
    {
        this.agent = agent;
        this.waypoints = waypoints;
    }

    public override NodeState Evaluate()
    {
        if (waypoints == null || waypoints.length == 0) return NodeState.Failure;

        if (Vector3.Distance(agent.transform.position, waypoints[currentWaypointIndex].position) < 2f)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }

        agent.isStopped = false;
        agent.SetDestination(waypoints[currentWaypointIndex].position);
        return NodeState.Running;
    }
}