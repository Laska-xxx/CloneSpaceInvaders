using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 1;
    [SerializeField] private int damage = 1;
    private float direction;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void InitializeBullet(bool isPlayer)
    {
        if (isPlayer) 
            direction = 1;
        else 
            direction = -1;
    }

    private void Update()
    {
        rb.linearVelocity = new Vector2 (0, speed * direction);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<Health>(out Health health))
        {
            health.GetDamage(damage);
        }
        Destroy(gameObject);
    }
}
