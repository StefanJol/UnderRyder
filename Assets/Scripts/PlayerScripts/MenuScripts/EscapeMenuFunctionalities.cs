using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class EscapeMenuFunctionalities : MonoBehaviour
{
    public bool isPaused = false;
    public PlayerHealth Health;
    public GameObject ResumeKey;
    public GameObject SettingsKey;
    public GameObject QuitGameKey;
    public GameObject SettingsPanel;
    public bool settingsOpen = false;
    public Walkman walkman;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Resume();
        SettingsPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.backquoteKey.wasPressedThisFrame && Health.isDead == false && walkman.inMusicMenu == false) //change to escape later
        {
            
            if (isPaused == false){
                
                OpenMenu();
            } else if (isPaused == true && settingsOpen == false){
                Resume();
            }
                
                
            
            if (settingsOpen == true){
                BackInSettings();
            }

            }

            
        
    }

    public void OpenMenu(){
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                ResumeKey.SetActive(true);
                SettingsKey.SetActive(true);
                QuitGameKey.SetActive(true);
                isPaused = true;
                Cursor.visible = true;
    }

   public void Resume(){
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        isPaused = false;
        ResumeKey.SetActive(false);
        SettingsKey.SetActive(false);
        QuitGameKey.SetActive(false);
        settingsOpen = false;
        Cursor.visible = false;
    }

   public void Quit(){
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

  public  void Settings(){
        settingsOpen = true;
        SettingsPanel.SetActive(true);
        ResumeKey.SetActive(false);
        SettingsKey.SetActive(false);
        QuitGameKey.SetActive(false);
    }

  public  void BackInSettings(){
        SettingsPanel.SetActive(false);
                ResumeKey.SetActive(true);
                SettingsKey.SetActive(true);
                QuitGameKey.SetActive(true);
        settingsOpen = false;
    }
}
