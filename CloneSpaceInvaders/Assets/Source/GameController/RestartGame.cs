using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartGame : MonoBehaviour
{
    private InputController _input;

    public void Initialize( InputController inputController)
    {
        _input = inputController;
        _input.RestartEvent.AddListener(Restart);
    }

    public void Restart()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}