using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

[RequireComponent(typeof(SensoryPerception), typeof(NavMeshAgent))]
public class NPCBrain : MonoBehaviour
{
    public enum NPCState { Patrol, Alert, Combat }
    public NPCState currentState = NPCState.Patrol;
    
    public Transform[] patrolWaypoints; // Arraste pontos do cenário aqui no Inspector

    private SensoryPerception perception;
    private NavMeshAgent navAgent;
    private Node rootNode; // A raiz da Behavior Tree

    void Awake()
    {
        perception = GetComponent<SensoryPerception>();
        navAgent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        ConstructBehaviorTree();
    }

    void OnEnable() { SensoryPerception.OnTargetSpottedBySquad += HandleSquadAlert; }
    void OnDisable() { SensoryPerception.OnTargetSpottedBySquad -= HandleSquadAlert; }

    void Update()
    {
        UpdateFSM();
        rootNode?.Evaluate(); // Roda a árvore todo frame
    }

    private void UpdateFSM()
    {
        if (perception.currentTarget != null)
        {
            currentState = NPCState.Combat;
        }
        else if (perception.currentTarget == null && perception.lastKnownLocation != Vector3.zero)
        {
            currentState = NPCState.Alert; 
        }
        else
        {
            currentState = NPCState.Patrol;
        }
    }

    private void ConstructBehaviorTree()
    {
        // Constrói a árvore: Seletor -> [Combate] ou [Alerta] ou [Patrulha]
        Action_Seek seekNode = new Action_Seek(navAgent, perception);
        Action_Investigate investigateNode = new Action_Investigate(navAgent, perception);
        Action_Patrol patrolNode = new Action_Patrol(navAgent, patrolWaypoints);

        rootNode = new Selector(new List<Node> { seekNode, investigateNode, patrolNode });
    }

    private void HandleSquadAlert(Vector3 spottedLocation)
    {
        if (currentState == NPCState.Patrol)
        {
            perception.lastKnownLocation = spottedLocation;
            currentState = NPCState.Alert;
        }
    }
}