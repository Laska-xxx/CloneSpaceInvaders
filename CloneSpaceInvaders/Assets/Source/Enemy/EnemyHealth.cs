using UnityEngine;

public class EnemyHealth : Health
{
    [SerializeField] private EnemiesShootController shootController;
    [SerializeField] private ListEnemy listEnemy;
    [SerializeField] private ScoreManager scoreManager;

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
        listEnemy.RemoveEnemy(gameObject);
        shootController.FindCanShootEnemies();
        scoreManager.AddScore();
        Destroy(gameObject);
    }
}
