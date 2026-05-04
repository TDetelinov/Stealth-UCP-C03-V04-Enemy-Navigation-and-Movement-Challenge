using UnityEngine;

public class Waypoint : MonoBehaviour
{
    [Tooltip("Temps en segons que l'enemic s'esperarà en aquest punt.")]
    public float pauseTime = 2f;

    // Dibuixem una petita esfera i una fletxa a l'Editor per veure l'orientació del Waypoint
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, 0.3f);
        Gizmos.DrawRay(transform.position, transform.forward * 1.5f);
    }
}