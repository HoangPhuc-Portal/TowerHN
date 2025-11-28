using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePlayManager : MonoBehaviour
{

    public GameObject panelYouWin;
    public GameObject donut;
    public int sizeSpawn;

   
    private void Awake()
    {
        sizeSpawn = GameManager.Instance.amountDisk;
    }
   

  
}
 
