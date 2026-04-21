using UnityEngine;
using UnityEngine.AI;

public class Action_Investigate : Node
{
    private NavMeshAgent agent;
    private SensoryPerception perception;
    private float searchDuration = 4f;
    private float currentSearchTimer = 0f;

    public Action_Investigate(NavMeshAgent agent, SensoryPerception perception)
    {
        this.agent = agent;
        this.perception = perception;
    }

    public override NodeState Evaluate()
    {
        if (perception.lastKnownLocation == Vector3.zero)
            return NodeState.Failure;

        float distance = Vector3.Distance(agent.transform.position, perception.lastKnownLocation);

        if (distance < 2f)
        {
            currentSearchTimer += Time.deltaTime;
            if (currentSearchTimer > searchDuration)
            {
                currentSearchTimer = 0f;
                perception.lastKnownLocation = Vector3.zero; // Limpa a memória
                return NodeState.Success; 
            }
            return NodeState.Running; // Fica parado "procurando"
        }

        agent.isStopped = false;
        agent.SetDestination(perception.lastKnownLocation);
        return NodeState.Running; 
    }
}