using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameplayUI : MonoBehaviour
{
    public GameObject panelPause;
   
    
    public void OnPausePress()
    {
        if(panelPause != null)
        {
            Time.timeScale = 0;              // D?NG GAMEPLAY
            GameController.Instance.isPaused = true;
            panelPause.SetActive(true);
        }
    }
    public void OnHomePress()
    {
        GameController.Instance.isPaused = false;
        Time.timeScale = 1;
        
        GameManager.Instance.GoToMainMenu();
    }
    public void OnResumePress()
    {
        if (panelPause != null)
        {
            Time.timeScale = 1;
            GameController.Instance.isPaused = false;
            panelPause.SetActive(false);
        }
    }
    public void GoToMainMenu()
    {
       
        GameManager.Instance.GoToMainMenu();

    }
    public void OnReplay()
    {
        GameManager.Instance.ReplayGame();
    }
}
