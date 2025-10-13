using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovment : MonoBehaviour
{
    [SerializeField] private InputController input;
    [SerializeField] private float speed = 1;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        OnMove();
    }

    private void OnMove()
    {
        rb.linearVelocity = new Vector2(input.GetMove * speed, 0);
    }
}
