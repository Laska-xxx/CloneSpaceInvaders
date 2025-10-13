using UnityEngine;

public class LoseZone : MonoBehaviour
{
    [SerializeField] private GameEndController gameEndController;
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out EnemyHealth enemy))
        {
            gameEndController.Lose();
        }
    }
}
