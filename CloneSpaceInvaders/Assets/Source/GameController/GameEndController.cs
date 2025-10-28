using TMPro;
using UnityEngine;

public class GameEndController : MonoBehaviour
{
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TextMeshProUGUI winScoreText;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private TextMeshProUGUI loseScoreText;

    private ScoreManager _scoreManager;

    public void Initialize(ScoreManager scoreManager)
    {
        _scoreManager = scoreManager;
    }

    public void Win()
    {
        winPanel.SetActive(true);
        winScoreText.text = _scoreManager.Score.ToString();
        Time.timeScale = 0f;
    }

    public void Lose()
    {
        losePanel.SetActive(true);
        loseScoreText.text = _scoreManager.Score.ToString();
        Time.timeScale = 0f;
    }
}
