using System.Collections.Generic;
using UnityEngine;

public class ListEnemy : MonoBehaviour
{
    public List<GameObject> Enemies = new List<GameObject>();
    private GameEndController _gameEndController;

    public void Initialize(GameEndController gameEndController)
    {
        _gameEndController = gameEndController;
    }

    public void AddEnemy(GameObject enemy)
    {
        Enemies.Add(enemy);
    }

    public void RemoveEnemy(GameObject enemy)
    {
        Enemies.Remove(enemy);
        if (Enemies.Count == 0)
        {
            _gameEndController.Win();
        }
    }
}
