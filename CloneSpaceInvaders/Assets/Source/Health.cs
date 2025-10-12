using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public abstract class Health : MonoBehaviour
{
    [SerializeField] protected int health;

    public virtual void GetDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    protected abstract void Die();
}
