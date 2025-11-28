using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectionUI : MonoBehaviour
{
    public void OnBackPress()
    {
        GameManager.Instance.GoToMainMenu();
    }
    public void OnPlayPress()
    {
        SceneManager.LoadScene("GamePlay");
    }
}
