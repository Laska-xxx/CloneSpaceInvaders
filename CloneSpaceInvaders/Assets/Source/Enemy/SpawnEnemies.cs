using System.Collections.Generic;
using UnityEngine;

public class SpawnEnemies : MonoBehaviour
{
    [SerializeField] private List<GameObject> enemyPrefabs = new();
    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private float distance;
    private EnemiesShootController _shootController;
    private ListEnemy _listEnemy;
    private ScoreManager _scoreManager;
    private int curEnemyPrefubNum;

    public void Initialize(EnemiesShootController enemiesShootController, ListEnemy listEnemy, ScoreManager scoreManager)
    {
        _shootController = enemiesShootController;
        _listEnemy = listEnemy;
        _scoreManager = scoreManager;
        Spawn();
    }

    private void Spawn()
    {
        curEnemyPrefubNum = 0;
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                Vector2 pos = new Vector2(transform.position.x + (j * distance), transform.position.y - (i * distance));
                var curEnemy = Instantiate(enemyPrefabs[curEnemyPrefubNum], pos, Quaternion.identity, transform);
                curEnemy.GetComponent<EnemyHealth>().Initialize(_shootController, _listEnemy, _scoreManager);
                _listEnemy.AddEnemy(curEnemy);
            }
            curEnemyPrefubNum++;
            if (curEnemyPrefubNum >= enemyPrefabs.Count)
                curEnemyPrefubNum = 0;
        }
    }
}
