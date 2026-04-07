using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public AudioSource audioSource;

    public void Retry()
    {
        SceneManager.LoadScene("FPS");
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("GameClosed");
    }

    public void Resume()
    {
        Time.timeScale = 1.0f;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void SFX()
    {
        audioSource.PlayOneShot(audioSource.clip);
    }

}
