using UnityEngine;

public class ProjectileAttack : MonoBehaviour, IAttack
{
    [SerializeField] private IsaacProjectile projectilePrefab;
    [SerializeField] private float cooldown = 0.35f;
    [SerializeField] private float spreadAngle = 0f; // > 0 per leggero scarto stile Isaac
    [SerializeField] private LayerMask targetMask;

    private float _nextAttackTime;

    public void Execute(Transform origin, Vector2 aimDirection, Rigidbody2D ownerRb = null)
    {
        if (projectilePrefab == null || origin == null) return;
        if (Time.time < _nextAttackTime) return;

        _nextAttackTime = Time.time + cooldown;

        Vector2 dir = aimDirection.sqrMagnitude > 0.0001f ? aimDirection.normalized : Vector2.right;
        if (spreadAngle > 0f)
        {
            float offset = Random.Range(-spreadAngle * 0.5f, spreadAngle * 0.5f);
            dir = Quaternion.Euler(0f, 0f, offset) * dir;
        }

        IsaacProjectile proj = Instantiate(projectilePrefab, origin.position, Quaternion.identity);
        Vector2 ownerVel = ownerRb != null ? ownerRb.linearVelocity : Vector2.zero;
        proj.Initialize(dir, ownerVel, targetMask);
    }
}