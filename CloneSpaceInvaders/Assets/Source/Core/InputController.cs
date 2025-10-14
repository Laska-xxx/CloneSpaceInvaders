using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour
{
    public UnityEvent ShootEvent = new();
    public UnityEvent RestartEvent = new();
    private float _move;
    public float GetMove { get { return _move; } }

    public void OnMove(InputValue value)
    {
        _move = value.Get<float>();
    }

    public void OnShoot()
    {
        ShootEvent?.Invoke();
    }
    public void OnRestart()
    {
        RestartEvent?.Invoke();
    }
}
