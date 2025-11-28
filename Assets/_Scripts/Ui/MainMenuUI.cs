using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public GameObject panelHowToPlay;
    public void OnStartPress()
    {
       
        GameManager.Instance.GoToLevelSelection();
    }
    public void OnInstructionPress()
    {
        GameManager.Instance.GoToInstruction();
    }
    public void OnHowToPlayPress()
    {
        if (panelHowToPlay != null)
            panelHowToPlay.SetActive(true);
    }
    public void OnClosePress()
    {
        panelHowToPlay.SetActive(false);
        
    }



    
}
