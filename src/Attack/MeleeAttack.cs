using UnityEngine;

public class MeleeAttack : MonoBehaviour, IAttack
{
    [SerializeField] private int damage = 2;
    [SerializeField] private float radius = 1.6f;
    [SerializeField] [Range(10f, 180f)] private float coneAngle = 80f; // ampiezza totale del cono
    [SerializeField] private float cooldown = 0.45f;
    [SerializeField] private LayerMask targetMask;

    [Header("Opzionale: visuale 'spada' fissa")]
    [SerializeField] private Transform swordPivot; // ruota verso la direzione di mira

    private float _nextAttackTime;
    private Transform _lastOrigin;
    private Vector2 _lastDir = Vector2.right;

    public void Execute(Transform origin, Vector2 aimDirection, Rigidbody2D ownerRb = null)
    {
        if (origin == null) return;
        if (Time.time < _nextAttackTime) return;

        _nextAttackTime = Time.time + cooldown;
        _lastOrigin = origin;
        _lastDir = aimDirection.sqrMagnitude > 0.0001f ? aimDirection.normalized : Vector2.right;

        if (swordPivot != null)
        {
            float angle = Mathf.Atan2(_lastDir.y, _lastDir.x) * Mathf.Rad2Deg;
            swordPivot.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(origin.position, radius, targetMask);
        float halfAngle = coneAngle * 0.5f;

        foreach (Collider2D hit in hits)
        {
            Vector2 toTarget = (Vector2)hit.transform.position - (Vector2)origin.position;
            if (toTarget.sqrMagnitude < 0.0001f) continue;

            float angleToTarget = Vector2.Angle(_lastDir, toTarget.normalized);
            if (angleToTarget <= halfAngle)
            {
                /*if (hit.TryGetComponent(out Health health))
                {
                    health.TakeDamage(damage);
                }*/
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Transform origin = _lastOrigin != null ? _lastOrigin : transform;
        Vector2 dir = _lastDir.sqrMagnitude > 0.0001f ? _lastDir.normalized : Vector2.right;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(origin.position, radius);

        float halfAngle = coneAngle * 0.5f;
        Vector3 leftDir = Quaternion.Euler(0f, 0f, halfAngle) * dir;
        Vector3 rightDir = Quaternion.Euler(0f, 0f, -halfAngle) * dir;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(origin.position, origin.position + leftDir * radius);
        Gizmos.DrawLine(origin.position, origin.position + rightDir * radius);
    }
}