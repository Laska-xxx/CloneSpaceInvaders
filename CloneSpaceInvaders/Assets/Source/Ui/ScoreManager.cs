using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private int score;
    public int Score { get { return score; } }
    private GameUi _gameUi;

    public void Initialize(GameUi gameUi)
    {
        _gameUi = gameUi;
    }
    public void AddScore(int reward)
    {
        score += reward;
        _gameUi.DrowScore(score);
    }
}
