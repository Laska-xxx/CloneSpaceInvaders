using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private int rewardForEnemy;
    [SerializeField] private GameUi gameUi;
    private int score;
    public int Score {  get { return score; } }
    public void AddScore()
    {
        score += rewardForEnemy;
        gameUi.DrowScore(score);
    }
}
