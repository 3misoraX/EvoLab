using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FloatingText : MonoBehaviour
{
    public InputActionReference pauseAction = null;
    public bool paused = false;
    public GameObject pauseMenu = null;
    public Button EndTurnButton = null;

    private void Update()
    {
        if (pauseAction != null && pauseAction.action.triggered)
        {
            Pause();
        }
    }

    public void Pause()
    {
        if (paused)
        {
            Time.timeScale = 1;
            paused = false;
            pauseMenu.SetActive(false);
            EndTurnButton.enabled = true;
        }
        else
        {
            Time.timeScale = 0;
            paused = true;
            pauseMenu.SetActive(true);
            EndTurnButton.enabled = false;
        }
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void Exit()
    {
        Application.Quit(0);
    }
}
