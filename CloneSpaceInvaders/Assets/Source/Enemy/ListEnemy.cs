using System.Collections.Generic;
using UnityEngine;

public class ListEnemy : MonoBehaviour
{
    [SerializeField] private GameEndController gameEndController;
   public List<GameObject> Enemies = new List<GameObject>();

    public void AddEnemy(GameObject enemy)
    {
        Enemies.Add(enemy);
    }

    public void RemoveEnemy(GameObject enemy)
    {
        Enemies.Remove(enemy);
        if (Enemies.Count == 0)
        {
            gameEndController.Win();
        }
    }
}
