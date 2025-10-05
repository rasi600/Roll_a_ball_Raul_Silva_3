
// Controla el movimiento del enemigo para que siga al jugador usando NavMesh.
using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    public Transform player;
    private NavMeshAgent navMeshAgent;

    // Inicializa el agente de navegación del enemigo.
    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    // Actualiza la posición del enemigo para que siga al jugador cada frame.
     void Update()
    {

     if (player != null)
        {    
            navMeshAgent.SetDestination(player.position);
        }
    }
}
