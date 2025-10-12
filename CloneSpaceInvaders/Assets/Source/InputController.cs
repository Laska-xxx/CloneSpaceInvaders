using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour
{
    public UnityEvent ShootEvent = new();
    public UnityEvent RestartEvent = new();
    private float move;
    public float GetMove { get { return move; } }
    private bool shoot;

    public void OnMove(InputValue value)
    {
        move = value.Get<float>();
    }

    public void OnShoot(InputValue value)
    {
        shoot = value.isPressed;
        ShootEvent?.Invoke();
    }
    public void OnRestart(InputValue value)
    {
        RestartEvent?.Invoke();
    }
}
