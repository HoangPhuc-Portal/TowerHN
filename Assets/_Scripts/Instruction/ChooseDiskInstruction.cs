using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class ChooseDiskInstruction : MonoBehaviour
{
    public TMP_InputField diskInput;
    private InstructionUI istUI;
    private Button buttonBack;
    private TMP_InputField InputDisk_Text;
    private Button ButtonStart;


    private void Start()
    {
        istUI = FindObjectOfType<InstructionUI>();
        buttonBack = GameObject.Find("Canvas").transform.Find("Button_Back").GetComponent<Button>();
        ButtonStart = GameObject.Find("Canvas").transform.Find("ButtonStart").GetComponent<Button>();
        InputDisk_Text = GameObject.Find("Canvas").transform.Find("InputDisk_Text").GetComponent<TMP_InputField>();
    }

    public void StartInstruction()
    {
        //moi them
        GameManager.Instance.CurrentMode =GameManager.PlayMode.Instruction;
        
        if (!int.TryParse(diskInput.text, out int disk))
        {
            //Debug.LogWarning("Hãy nh?p s?!");
            return;
        }

        if (disk < 1 || disk > 8)
        {
            //Debug.LogWarning("Ch? nh?p t? 1 -> 8 thôi!");
            return;
        }
        //Debug.Log("So dia ma nguoi choi vua nhap la: " + disk);

        
        GameManager.Instance.amountDisk = disk;
        //Debug.Log("Du lieu trong amountDisk la: " + GameManager.Instance.amountDisk);

        DiskManager.Instance.ClearAllDisks();

        DiskManager.Instance.SpawnDisk();


        // Sau khi DiskManager Spawn xong ? ch?y t? ??ng
        StartCoroutine(BeginAfterSpawn());
    }

    IEnumerator BeginAfterSpawn()
    {
        
        
        //cho khi ma disk duoc spawn ra day du thi moi cho auto chay
        yield return new WaitForSeconds(4.6f);

        InstructionAutoPlay auto = FindObjectOfType<InstructionAutoPlay>();
        if (auto == null)
            Debug.LogError("Không tìm th?y InstructionAutoPlay!");
        if(buttonBack)
            buttonBack.gameObject.SetActive(false);
        if(ButtonStart)
            ButtonStart.gameObject.SetActive(false);
        if(InputDisk_Text)
            InputDisk_Text.gameObject.SetActive(false);
        yield return auto.StartAutoPlay();
        
        if(buttonBack)
            buttonBack.gameObject.SetActive(true);
        if(ButtonStart)
            ButtonStart.gameObject.SetActive(true);
        if(InputDisk_Text)
            InputDisk_Text.gameObject.SetActive(true);
    }
}
