using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SpawnEnemies : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private float distance;
    [SerializeField] private EnemiesShootController shootController;
    [SerializeField] private ListEnemy listEnemy;

    private void Awake()
    {
        Spawn();
        shootController.FindCanShootEnemies();
        StartCoroutine(shootController.ShootEnemies());
    }

    private void Spawn()
    {
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                Vector2 pos = new Vector2(transform.position.x + (i * distance), transform.position.y - (j * distance));
                var curEnemy = Instantiate(enemyPrefab, pos, Quaternion.identity, transform);
                listEnemy.AddEnemy(curEnemy);
            }
        }
    }
}
