using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameUi : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private List<GameObject> healthPoints = new List<GameObject>();

    public void DrowScore(int score)
    {
        if (score < 10)
            scoreText.text = "00" + score.ToString();
        else if (score < 100)
            scoreText.text = "0" + score.ToString();
        else
            scoreText.text = score.ToString();
    }

    public void DrowGetDamage(int health)
    {
        Destroy(healthPoints[health]);
    }
}
