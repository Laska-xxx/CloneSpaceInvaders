using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovment : MonoBehaviour
{
    [SerializeField] private float speed = 1;

    private InputController _input;
    private Rigidbody2D _rb;

    public void Initialize(InputController input)
    {
        _input = input;
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        OnMove();
    }

    private void OnMove()
    {
        _rb.linearVelocity = new Vector2(_input.GetMove * speed, 0);
    }
}
