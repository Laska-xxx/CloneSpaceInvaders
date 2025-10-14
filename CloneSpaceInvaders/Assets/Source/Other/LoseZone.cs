using UnityEngine;

public class LoseZone : MonoBehaviour
{
    private GameEndController _gameEndController;

    public void Initialize(GameEndController gameEndController)
    {
        _gameEndController = gameEndController;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out EnemyHealth enemy))
        {
            _gameEndController.Lose();
        }
    }
}
