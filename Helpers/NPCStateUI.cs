using UnityEngine;
using UnityEngine.UI; // Se for usar TextMeshPro, troque para TMPro

public class NPCStateUI : MonoBehaviour
{
    public Text stateText; // Arraste um componente de Texto UI aqui
    private NPCBrain brain;
    private Camera mainCamera;

    void Start()
    {
        brain = GetComponentInParent<NPCBrain>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (brain != null && stateText != null)
        {
            // Atualiza o texto com base no estado da FSM
            stateText.text = "[" + brain.currentState.ToString().ToUpper() + "]";
            
            // Muda a cor para ficar bonito no vídeo
            switch (brain.currentState)
            {
                case NPCBrain.NPCState.Patrol: stateText.color = Color.white; break;
                case NPCBrain.NPCState.Alert: stateText.color = Color.yellow; break;
                case NPCBrain.NPCState.Combat: stateText.color = Color.red; break;
            }
        }

        // Faz o texto sempre olhar para a câmera
        if (mainCamera != null)
        {
            transform.LookAt(transform.position + mainCamera.transform.rotation * Vector3.forward,
                             mainCamera.transform.rotation * Vector3.up);
        }
    }
}