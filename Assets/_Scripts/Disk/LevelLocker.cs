using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class LevelLocker : MonoBehaviour
{
    

    private Button button1;
    string key = "Button_Level_";
    

    public TMP_Text amountDiskText;
    public GameObject indexArrow;

    public Button[] buttons; //= gameObject.transform.GetComponentsInChildren<Button>();

    private int numberOfDisk;

    //private bool eventsAssigned = false; // <----- FIX

    private void Start()
    {
        //Debug.Log("So dia duoc lay ra trong ClickButtonLevlel: " + numberOfDisk);
        //EvenButton();
        UpdateAllLevelButtons();

    }
    private void Update()
    {
    }

    //gan tat ca su kien nhan nut cho cac nut 
    public void EvenButton()
    {
        //if (eventsAssigned) return;
        //eventsAssigned = true;
        //Button[] 
        buttons = gameObject.transform.GetComponentsInChildren<Button>();
        
        for(int i=0; i < buttons.Length; i++)
        {
            int level = i+1;
            //them cai nay vao
           // buttons[i].onClick.RemoveAllListeners(); // <---- FIX QUAN TR?NG
            buttons[i].onClick.AddListener(()=>ClickButtonLevlel(level));
        }
    }
    public void NumberOfDiskInLevel(int numberOfDisk)
    {
        string txt = numberOfDisk.ToString();
        amountDiskText.text = txt;
    }
    //ham xu ly su kien nhan nut 
    public void ClickButtonLevlel(int levle)
    {
        if (GameManager.Instance.IsUnlocked(levle))
        {
            //moi them
            GameManager.Instance.CurrentMode =GameManager.PlayMode.NormalLevel;
            
            Vector3 posButton = buttons[levle-1].GetComponent<RectTransform>().anchoredPosition;
            indexArrow.GetComponent<RectTransform>().anchoredPosition = posButton + new Vector3(0, 160, 0);
            //indexArrow.GetComponent<RectTransform>().anchoredPosition = new Vector3(posButton.x
            //    ,posButton.y+161,posButton.z);
            //lay ra so dia cua man
            numberOfDisk = PlayerPrefs.GetInt(key+levle.ToString());

            //gan lai so dia do cho GameManager
            GameManager.Instance.amountDisk = numberOfDisk;
        
            //Moi them cai nay vao
            GameManager.Instance.CurrentLevel = levle;


            //Debug.Log($"So luong dia trong man {levle} la: "+GameManager.Instance.amountDisk);

            //cap nhat text so luong dia 
            NumberOfDiskInLevel(numberOfDisk);
            
            //xem xem la man nao duoc chon

        }
    }

  
    

    private void UpdateAllLevelButtons()
    {
        for (int level = 1; level <= GameManager.MaxLevel; level++)
        {
            bool ok = GameManager.Instance.IsUnlocked(level);
            if (ok)
            {

                //button1 = transform.Find(key + level.ToString()).GetComponent<Button>();
                button1 = buttons[level - 1]; // <---- S?a l?i
                if (button1 == null)
                {
                    Debug.Log("Button1 null");
                    return;
                }
                Image img = button1.transform.GetChild(1).GetComponent<Image>();
                if (img != null)
                {

                    img.gameObject.SetActive(false);

                }


            }
        }
    }

    public void UnlockButton(int level)
    {
        //can toi uu lai cho nay nhe 
        GameManager.Instance.UnlockLevel(level);
        bool ok = GameManager.Instance.IsUnlocked(level);

        if (ok)
        {

            button1 = transform.Find(key + level.ToString()).GetComponent<Button>();
            if (button1 == null)
            {
                Debug.Log("Button1 null");
                return;
            }
            Image img = button1.transform.GetChild(1).GetComponent<Image>();
            if (img != null)
            {

                img.gameObject.SetActive(false);
                
              
            }


        }
    }

}
