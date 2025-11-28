using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InstructionUI : MonoBehaviour
{
   public void OnBackPress() => GameManager.Instance.GoToMainMenu();
    
    
}
