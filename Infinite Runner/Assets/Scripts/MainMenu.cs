using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private void Start()
    {
        AudioManager.Instance.PlayMainMenuMusic();
    }

    public void PlayGame()
    {
        AudioManager.Instance.PlayButtonClick();
        SceneManager.LoadScene("Main");
    }
}