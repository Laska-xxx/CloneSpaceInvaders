using UnityEngine;

public class PlayerHealth : Health
{
    private GameUi _gameUi;
    private GameEndController _gameEndController;

    public void Initialize(GameUi gameUi, GameEndController gameEndController)
    {
        _gameUi = gameUi;
        _gameEndController = gameEndController;
    }

    public override void GetDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
        _gameUi.DrowGetDamage(health);
    }

    protected override void Die()
    {
        _gameEndController.Lose();
    }
}
