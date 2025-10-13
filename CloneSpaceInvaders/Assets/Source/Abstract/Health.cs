using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public abstract class Health : MonoBehaviour
{
    [SerializeField] protected int health;

    public abstract void GetDamage(int damage);

    protected abstract void Die();
}
