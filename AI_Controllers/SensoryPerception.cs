using UnityEngine;

public class SensoryPerception : MonoBehaviour
{
    [Header("Vision Settings")]
    public float viewRadius = 15f;
    [Range(0, 360)] public float viewAngle = 90f;

    [Header("Hearing Settings")]
    public float hearingRadius = 20f;

    [Header("Masks")]
    public LayerMask targetMask;
    public LayerMask obstacleMask;

    [HideInInspector] public Transform currentTarget;
    [HideInInspector] public Vector3 lastKnownLocation = Vector3.zero;
    
    public delegate void TargetSpottedAction(Vector3 targetPos);
    public static event TargetSpottedAction OnTargetSpottedBySquad;

    void Start()
    {
        InvokeRepeating(nameof(FindTargetsWithDelay), 0.2f, 0.2f);
    }

    void FindTargetsWithDelay()
    {
        currentTarget = null;
        Collider[] targetsInViewRadius = Physics.OverlapSphere(transform.position, viewRadius, targetMask);

        for (int i = 0; i < targetsInViewRadius.Length; i++)
        {
            Transform target = targetsInViewRadius[i].transform;
            Vector3 dirToTarget = (target.position - transform.position).normalized;

            if (Vector3.Angle(transform.forward, dirToTarget) < viewAngle / 2)
            {
                float dstToTarget = Vector3.Distance(transform.position, target.position);
                
                if (!Physics.Raycast(transform.position, dirToTarget, dstToTarget, obstacleMask))
                {
                    currentTarget = target;
                    lastKnownLocation = target.position;
                    OnTargetSpottedBySquad?.Invoke(lastKnownLocation);
                    return; 
                }
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, hearingRadius);

        Vector3 viewAngleA = DirFromAngle(-viewAngle / 2, false);
        Vector3 viewAngleB = DirFromAngle(viewAngle / 2, false);
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.position + viewAngleA * viewRadius);
        Gizmos.DrawLine(transform.position, transform.position + viewAngleB * viewRadius);

        if (currentTarget == null && lastKnownLocation != Vector3.zero)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(lastKnownLocation, 1f);
            Gizmos.DrawLine(transform.position, lastKnownLocation); 
        }
    }

    public Vector3 DirFromAngle(float angleInDegrees, bool angleIsGlobal)
    {
        if (!angleIsGlobal) angleInDegrees += transform.eulerAngles.y;
        return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
    }
}