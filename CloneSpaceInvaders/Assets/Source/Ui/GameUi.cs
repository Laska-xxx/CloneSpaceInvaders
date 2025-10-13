using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameUi : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private List<GameObject> healthPoints = new List<GameObject>();

    public void DrowScore(int score)
    {
        scoreText.text = score.ToString();
    }

    public void DrowGetDamage(int health)
    {
        Destroy(healthPoints[health]);
    }
}
