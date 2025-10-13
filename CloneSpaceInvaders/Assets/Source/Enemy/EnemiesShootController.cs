using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class EnemiesShootController : MonoBehaviour
{
    
    [SerializeField] private float cooldown = 1;
    [SerializeField] private ListEnemy listEnemy;
    public List<GameObject> canShootEnemies = new List<GameObject>();

    public void FindCanShootEnemies()
    {
        canShootEnemies.Clear();
        foreach (GameObject enemy in listEnemy.Enemies)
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
    
    public IEnumerator ShootEnemies()
    {
        while (true)
        {
            yield return new WaitForSeconds(cooldown);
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