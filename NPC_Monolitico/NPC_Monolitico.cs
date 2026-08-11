using UnityEngine;
using UnityEngine.AI;

// ---------------------------------------------------------
// SCRIPT DE CONTROLE - ARQUITETURA MONOLÍTICA (BASELINE)
// Uso intensivo de Polling, OverlapSphere e lógica acoplada no Update.
// ---------------------------------------------------------
[RequireComponent(typeof(NavMeshAgent))]
public class NPC_Monolitico : MonoBehaviour
{
    public enum EstadoNPC { Patrulhando, Perseguindo, Atacando }
    
    [Header("Configurações Gerais")]
    public EstadoNPC estadoAtual = EstadoNPC.Patrulhando;
    public Transform alvo;
    
    [Header("Sensores (Hardcoded)")]
    public float raioVisao = 15f;
    public float anguloVisao = 45f;
    public float raioAudicao = 10f;
    public LayerMask mascaraObstaculos;
    public float distanciaAtaque = 2f;

    [Header("Patrulha")]
    public Transform[] pontosPatrulha;
    private int indicePatrulhaAtual;

    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (pontosPatrulha.Length > 0)
            agent.SetDestination(pontosPatrulha[0].position);
    }

    // UPDATE: O vilão da performance na arquitetura monolítica
    void Update()
    {
        // 1. Processamento Sensorial ininterrupto todo frame (Polling)
        DetectarAlvo();

        // 2. Lógica de Máquina de Estados baseada em if/else (Spaghetti Code)
        if (estadoAtual == EstadoNPC.Patrulhando)
        {
            ComportamentoPatrulha();
        }
        else if (estadoAtual == EstadoNPC.Perseguindo)
        {
            ComportamentoPerseguicao();
        }
        else if (estadoAtual == EstadoNPC.Atacando)
        {
            ComportamentoAtaque();
        }
    }

    private void DetectarAlvo()
    {
        if (alvo == null) return;

        bool alvoDetectado = false;
        Vector3 direcaoParaAlvo = (alvo.position - transform.position).normalized;
        float distancia = Vector3.Distance(transform.position, alvo.position);

        // CÁLCULO VISUAL MATEMÁTICO (Dot Product puro rodando todo frame)
        if (distancia < raioVisao)
        {
            if (Vector3.Angle(transform.forward, direcaoParaAlvo) < anguloVisao / 2f)
            {
                // Raycast de Oclusão física todo frame
                if (!Physics.Raycast(transform.position, direcaoParaAlvo, distancia, mascaraObstaculos))
                {
                    alvoDetectado = true;
                }
            }
        }

        // CÁLCULO AUDITIVO (Colisão Esférica pesada rodando todo frame)
        Collider[] sonsOuvidos = Physics.OverlapSphere(transform.position, raioAudicao);
        foreach (Collider col in sonsOuvidos)
        {
            if (col.CompareTag("Player"))
            {
                alvoDetectado = true;
            }
        }

        // Chaveamento acoplado
        if (alvoDetectado && estadoAtual == EstadoNPC.Patrulhando)
        {
            estadoAtual = EstadoNPC.Perseguindo;
        }
        else if (!alvoDetectado && estadoAtual == EstadoNPC.Perseguindo)
        {
            estadoAtual = EstadoNPC.Patrulhando;
            agent.SetDestination(pontosPatrulha[indicePatrulhaAtual].position);
        }
    }

    private void ComportamentoPatrulha()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            indicePatrulhaAtual = (indicePatrulhaAtual + 1) % pontosPatrulha.Length;
            agent.SetDestination(pontosPatrulha[indicePatrulhaAtual].position);
        }
    }

    private void ComportamentoPerseguicao()
    {
        // Força recálculo de NavMesh TODO FRAME para a mesma posição (Gera fila/Conga Line com outros NPCs)
        agent.SetDestination(alvo.position);

        if (Vector3.Distance(transform.position, alvo.position) <= distanciaAtaque)
        {
            estadoAtual = EstadoNPC.Atacando;
            agent.isStopped = true;
        }
    }

    private void ComportamentoAtaque()
    {
        // Lógica fantasma de ataque (Ex: atirar, bater)
        // Se o alvo se afastar, volta a perseguir
        if (Vector3.Distance(transform.position, alvo.position) > distanciaAtaque)
        {
            agent.isStopped = false;
            estadoAtual = EstadoNPC.Perseguindo;
        }
    }
}
