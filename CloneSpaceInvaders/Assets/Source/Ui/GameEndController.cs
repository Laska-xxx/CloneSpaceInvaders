using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEndController : MonoBehaviour
{
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TextMeshProUGUI winScoreText;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private TextMeshProUGUI loseScoreText;

    private InputController _input;
    private ScoreManager _scoreManager;

    public void Initialize(InputController inputController, ScoreManager scoreManager)
    {
        _input = inputController;
        _scoreManager = scoreManager;
        _input.RestartEvent.AddListener(Restart);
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

    public void Restart()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
