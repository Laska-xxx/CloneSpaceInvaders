using UnityEngine;

[RequireComponent(typeof(EnemyReward))]
public class EnemyHealth : Health
{
    private EnemiesShootController _shootController;
    private ListEnemy _listEnemy;
    private ScoreManager _scoreManager;
    private int _reward;

    public void Initialize(EnemiesShootController enemiesShootController, ListEnemy listEnemy, ScoreManager scoreManager)
    {
        _shootController = enemiesShootController;
        _listEnemy = listEnemy;
        _scoreManager = scoreManager;
        _reward = GetComponent<EnemyReward>().Reward;
    }

    public override void GetDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    protected override void Die()
    {
        _listEnemy.RemoveEnemy(gameObject);
        _shootController.FindCanShootEnemies();
        _scoreManager.AddScore(_reward);
        Destroy(gameObject);
    }
}
