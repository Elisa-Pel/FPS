using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int lives = 3;
    public int zombieCount;

    private bool gameEnded;
    public bool visibleCursor;

    public GameObject GameOverScreen;
    public GameObject WinScreen;
    public GameObject MenuScreen;
    public GameObject Life1;
    public GameObject Life2;

    public AudioSource music;
    public AudioSource victory;
    public AudioSource defeat;

    void Start()
    {
        gameEnded = false;

        Time.timeScale = 1.0f;

        music.Play();
    }

    // Update is called once per frame
    void Update()
    {

        Menus();
      
    }
    private void Menus()
    {
        if (lives <= 2)
        {
            Life1.SetActive(false);
        }
        if (lives <= 1)
        {
            Life2.SetActive(false);
        }
        if (lives <= 0 && !gameEnded)
        {
 

            GameOverScreen.SetActive(true);
            gameEnded = true;
            Cursor.lockState = CursorLockMode.Confined;
            Time.timeScale = 0.0f;

            music.Stop();
            defeat.Play();

        }

        if (zombieCount <= 0)
        {
            StartCoroutine(EndGame());
        }

        if (Input.GetKeyDown(KeyCode.Escape) && !gameEnded)
        {
            if (Time.timeScale == 1.0f)
            {
                MenuScreen.SetActive(true);
                Time.timeScale = 0.0f;

                Cursor.lockState = CursorLockMode.Confined;
            }
            else if (Time.timeScale == 0.0f)
            {
                MenuScreen.SetActive(false);
                Time.timeScale = 1.0f;

                Cursor.lockState = CursorLockMode.Locked;
            }

        }
    }

    private IEnumerator EndGame()
    {
        yield return new WaitForSeconds(1);

        WinScreen.SetActive(true);
        gameEnded = true;
        Cursor.lockState = CursorLockMode.Confined;
        Time.timeScale = 0.0f;

        music.Stop();
        victory.Play();

    }
}
