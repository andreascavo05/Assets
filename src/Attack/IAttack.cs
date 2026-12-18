using UnityEngine;
public interface IAttack
{
    void Execute(Transform origin, Vector2 aimDirection, Rigidbody2D ownerRb = null);
}