using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager :Singleton<GameManager>
{
    public enum PlayMode {None , NormalLevel, Instruction }
    public PlayMode CurrentMode = PlayMode.None; //PlayMode.NormalLevel;


    // so ma choi toi da la =8
    public const int MaxLevel = 8;
    //level hien tai dang choi 
    public int CurrentLevel { get;  set; } = 1;
    //mang bool luu cac status da duoc unlock hay chua
    private bool[] unlocked = new bool[MaxLevel];

    private string key = "Button_Level_";
    //so dia hien tai cua tung man choi
    public int amountDisk;
    //khi game moi bat dau thi goi toi ham Awake de dua ve singleton
    protected override void Awake()
    {
        base.Awake();
       
        DontDestroyOnLoad(this.gameObject);
        LoadProgress();

        // ??ng ký s? ki?n load scene
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Reset mode theo scene
        if (scene.name == "MainMenu")
        {
            CurrentMode = PlayMode.None;
        }
        else if (scene.name == "LevelSelection")
        {
            CurrentMode = PlayMode.None;
        }
        else if (scene.name.StartsWith("Level")) // Ví d?: Level1, Level2, Level3
        {
            CurrentMode = PlayMode.NormalLevel;
        }
        else if (scene.name == "InstructionScene")
        {
            CurrentMode = PlayMode.Instruction;
        }

    }



    //Nap chuong trinh vao Game
    private void LoadProgress()
    {
        for(int i=0; i < MaxLevel; i++)
        {
            //nghia la kiem tra xem man nao duoc mo khoa roi va neu nhu duoc mo khoa thi so sanh voi 1
            unlocked[i] = PlayerPrefs.GetInt($"LevelUnlocked_{i+1}",i==0  ? 1 : 0) ==1;

            PlayerPrefs.SetInt(key+(i+1).ToString(), i + 1);
        }
    }
  
    //Luu chuong trinh 
    private void SaveProgress()
    {
        for(int i=0; i < MaxLevel;i++)
        {
            //neu ma man thu i duoc mo khoa roi thi dat la 1 khong thi la 0
            PlayerPrefs.SetInt($"LevelUnlocked_{i+1}", unlocked[i] ? 1 : 0);
        }
        PlayerPrefs.Save();
    }
    //kiem  tra xem man da duoc mo khoa chua 
    public bool IsUnlocked(int level) => unlocked[Mathf.Clamp(level-1, 0, MaxLevel-1)];
  
    //Mo khoa mot man cu the 
    public void UnlockLevel(int level)
    {
        for(int i = 1; i <= level; i++)
        {
            int index = i - 1;
            unlocked[index] = true;
            PlayerPrefs.SetInt($"LevelUnlocked_{i}", 1);
        }
  
        SaveProgress();
    }


    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void GoToLevelSelection()
    {
        SceneManager.LoadScene("LevelSelection");
    }
    public void GoToInstruction()
    {
        SceneManager.LoadScene("InstructionScene");
    }
    public void ReplayGame()
    {
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }

}
