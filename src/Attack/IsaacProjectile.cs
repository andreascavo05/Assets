using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class IsaacProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifetime = 1.2f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float inheritVelocityRatio = 0.35f; // stile Isaac: un po' di inerzia del corpo

    private Rigidbody2D _rb;
    private LayerMask _targetMask;
    private float _timer;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(Vector2 direction, Vector2 ownerVelocity, LayerMask targetMask)
    {
        if (direction == Vector2.zero)
            direction = Vector2.right;
        else
            direction = direction.normalized;

        _targetMask = targetMask;
        _timer = lifetime;

        Vector2 inertia = ownerVelocity * inheritVelocityRatio;
        _rb.linearVelocity = (direction * speed) + inertia;

        float angleInDegrees = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angleInDegrees);
    }

    private void Update()
    {
        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Controlla se l'oggetto colpito appartiene ai bersagli validi (evita fuoco amico)
        if (((1 << other.gameObject.layer) & _targetMask.value) == 0)
            return;

        /*if (other.TryGetComponent(out Health health))
        {
            health.TakeDamage(damage);
        }*/

        Destroy(gameObject);
    }
}