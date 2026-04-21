using UnityEngine;
using UnityEngine.AI;

public class Action_Seek : Node
{
    private NavMeshAgent agent;
    private SensoryPerception perception;

    public Action_Seek(NavMeshAgent agent, SensoryPerception perception)
    {
        this.agent = agent;
        this.perception = perception;
    }

    public override NodeState Evaluate()
    {
        if (perception.currentTarget == null)
            return NodeState.Failure;

        agent.isStopped = false;
        agent.SetDestination(perception.currentTarget.position);
        return NodeState.Running;
    }
}