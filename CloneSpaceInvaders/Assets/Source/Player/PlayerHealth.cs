using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : Health
{
    [SerializeField] private GameUi gameUi;
    [SerializeField] private GameEndController gameEndController;

    public override void GetDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
        gameUi.DrowGetDamage(health);
    }

    protected override void Die()
    {
        gameEndController.Lose();
    }
}
