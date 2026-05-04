using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

#if UNITY_EDITOR
using UnityEditor; // Necessari per mostrar el text a l'Editor
#endif

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyPatrol : MonoBehaviour
{
    [Header("Configuració de Patrullatge")]
    public List<Waypoint> waypoints = new List<Waypoint>();
    public float rotationSpeed = 5f; // Velocitat a la que gira el robot

    private NavMeshAgent agent;
    private int currentWaypointIndex = 0;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        
        // CRÍTIC: Desactivem la rotació automàtica del NavMeshAgent 
        // perquè volem controlar manualment quan i com gira el robot.
        agent.updateRotation = false;
        
        if (waypoints.Count > 0)
        {
            StartCoroutine(PatrolSequence());
        }
        else
        {
            Debug.LogWarning("No has afegit cap waypoint a la llista de l'enemic!");
        }
    }

    IEnumerator PatrolSequence()
    {
        while (true) // Bucle infinit per repetir el cicle constantment
        {
            Waypoint target = waypoints[currentWaypointIndex];

            // 1. Rotar per mirar cap al següent punt de pas
            Vector3 directionToTarget = (target.transform.position - transform.position).normalized;
            directionToTarget.y = 0; // Ens assegurem que el robot no miri cap amunt/avall

            if (directionToTarget != Vector3.zero)
            {
                Quaternion lookRotation = Quaternion.LookRotation(directionToTarget);
                // Girem fins que l'angle sigui gairebé 0
                while (Quaternion.Angle(transform.rotation, lookRotation) > 0.5f)
                {
                    transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);
                    yield return null; // Esperem al següent frame
                }
            }

            // 2. Caminar cap al següent punt de pas
            agent.SetDestination(target.transform.position);
            
            // Esperem mentre l'agent estigui calculant la ruta o encara no hagi arribat
            while (agent.pathPending || agent.remainingDistance > agent.stoppingDistance)
            {
                // (Opcional) Si la ruta no és recta, ajustem la rotació a la direcció del moviment
                if (agent.velocity.sqrMagnitude > Mathf.Epsilon)
                {
                    Quaternion moveRotation = Quaternion.LookRotation(agent.velocity.normalized);
                    transform.rotation = Quaternion.Slerp(transform.rotation, moveRotation, rotationSpeed * Time.deltaTime);
                }
                yield return null;
            }

            // 3. Rotar per adaptar-se a l'orientació del punt de pas
            while (Quaternion.Angle(transform.rotation, target.transform.rotation) > 0.5f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, target.transform.rotation, rotationSpeed * Time.deltaTime);
                yield return null;
            }

            // 4. Esperar el temps especificat al punt de pas
            yield return new WaitForSeconds(target.pauseTime);

            // 5. Tornar a repetir des del pas 1 (passem al següent waypoint de la llista)
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Count;
        }
    }

    // Aquesta funció s'encarrega dels 2 Punts Extres
#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Count == 0) return;

        Gizmos.color = Color.red;
        GUIStyle style = new GUIStyle();
        style.normal.textColor = Color.yellow;
        style.fontSize = 24;
        style.fontStyle = FontStyle.Bold;

        for (int i = 0; i < waypoints.Count; i++)
        {
            if (waypoints[i] == null) continue;

            // Dibuixar la línia del recorregut entre waypoints
            int nextIndex = (i + 1) % waypoints.Count;
            if (waypoints[nextIndex] != null)
            {
                Gizmos.DrawLine(waypoints[i].transform.position, waypoints[nextIndex].transform.position);
            }

            // Mostrar el número a sobre de cada waypoint
            Vector3 textPosition = waypoints[i].transform.position + Vector3.up * 2f; // Una mica per sobre
            Handles.Label(textPosition, (i + 1).ToString(), style);
        }
    }
#endif
}