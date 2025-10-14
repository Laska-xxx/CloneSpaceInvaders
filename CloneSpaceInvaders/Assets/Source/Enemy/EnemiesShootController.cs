using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class EnemiesShootController : MonoBehaviour
{
    public List<GameObject> canShootEnemies = new List<GameObject>();

    [SerializeField] private float minCooldown = 0.5f;
    [SerializeField] private float maxCooldown = 1;

    private ListEnemy _listEnemy;

    public void Initialize(ListEnemy listEnemy)
    {
        _listEnemy = listEnemy;
        FindCanShootEnemies();
        StartCoroutine(ShootEnemies());
    }

    public void FindCanShootEnemies()
    {
        canShootEnemies.Clear();
        foreach (GameObject enemy in _listEnemy.Enemies)
        {
            Vector2 curEnemyVector = new Vector2(enemy.transform.position.x, enemy.transform.position.y - 1);
            RaycastHit2D hit = Physics2D.Raycast(curEnemyVector, -Vector2.up);
            if (hit)
            {
                if (!(hit.collider.gameObject.TryGetComponent<EnemyShoot>(out EnemyShoot enemyShoot)))
                {
                    canShootEnemies.Add(enemy);
                }
            }
        }
    }
    
    private IEnumerator ShootEnemies()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minCooldown, maxCooldown));
            ChooseEnemyShoot();
        }
    }

    private void ChooseEnemyShoot()
    {
        if (canShootEnemies.Count != 0)
        {
            var curEnemy = canShootEnemies[Random.Range(0, canShootEnemies.Count)];
            curEnemy.GetComponent<EnemyShoot>().Shoot();
        }
    }
}