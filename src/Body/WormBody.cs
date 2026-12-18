using UnityEngine;

public class WormBody : MonoBehaviour, IPossessableBody
{
    [SerializeField] private Transform attackOrigin;
    [SerializeField] private Rigidbody2D rb;

    public int DecayAmount { get; set; } = 0;
    private IAttack attack;
    private Vector2 lastAimDirection = Vector2.right;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        // Se non è già stato impostato da codice, pesca l'IAttack sullo stesso GameObject
        if (attack == null)
            attack = GetComponent<IAttack>();
    }

    public void Possess()
    {
        Debug.Log("Il verme è stato posseduto");
    }

    public void setIAttack(IAttack attack)
    {
        this.attack = attack;
    }

    public IAttack GetIAttack()
    {
        return attack;
    }

    public void PerformAttack(Vector2 aimDirection)
    {
        if (aimDirection.sqrMagnitude > 0.0001f)
            lastAimDirection = aimDirection.normalized;

        Transform origin = attackOrigin != null ? attackOrigin : transform;
        attack?.Execute(origin, lastAimDirection, rb);
    }

    public void Release() { }
    public void Decay() { }
    public void ApplyModifiers() { }
}