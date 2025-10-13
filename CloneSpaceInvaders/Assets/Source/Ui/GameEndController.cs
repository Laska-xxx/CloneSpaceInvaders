using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEndController : MonoBehaviour
{
    [SerializeField] private InputController input;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private ScoreManager scoreManager;

    private void Awake()
    {
        input.RestartEvent.AddListener(Restart);
    }
    public void Win()
    {
        winPanel.SetActive(true);
        scoreText.text = scoreManager.Score.ToString();
        Time.timeScale = 0f;
    }
    public void Lose()
    {
        losePanel.SetActive(true);
        Time.timeScale = 0f;
    }
    public void Restart()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
