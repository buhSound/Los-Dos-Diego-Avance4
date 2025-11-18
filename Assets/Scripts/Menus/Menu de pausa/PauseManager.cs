using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

//toda la script gestiona el menu de pausa - Hecho por Dieguito
public class PauseManager : MonoBehaviour
{
    public static PauseManager Instances;
    public GameObject pauseMenuUI;
    private bool isPaused = false;

    private void Awake()
    {
        if (Instances == null)
        {
            Instances = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }
    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;//vuelve el tiempo original
        isPaused = false;
    }

    public void Pause()
    {
        if(pauseMenuUI == null)
        {
            Debug.Log("Ta mala la wea");
            return;
        }
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;//pausa el tiempo
        isPaused = true;
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("MenuPrincipal"); 
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
    // Start is called before the first frame update
    

    // Update is called once per frame
   

