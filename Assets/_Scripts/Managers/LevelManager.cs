using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class LevelManager : MonoBehaviour
{
    
    
    private LevelLocker levelLocker;
    private void Awake()
    {
        levelLocker = FindObjectOfType<LevelLocker>();
        if (levelLocker)
        {
            //Gan cac nut trong level
            levelLocker.EvenButton();
            
            //mo khoa man
            levelLocker.UnlockButton(GameManager.Instance.CurrentLevel);
        }
        

    }



}
