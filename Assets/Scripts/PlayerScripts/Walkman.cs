using UnityEngine;
using UnityEngine.InputSystem;
public class Walkman : MonoBehaviour
{
    public AudioSource[] audioSources;
    int TrackNumber = 0;
    bool isPlaying = false;
    private AudioSource currentSource;
    int trackCount = 0;

    public GameObject WalkmanMenu;
    public bool inMusicMenu = false;
    public EscapeMenuFunctionalities escMenu;
    void Start(){
        trackCount = audioSources.Length;
        WalkmanMenu.SetActive(false);
    }

    void Update(){
        if (Keyboard.current.tKey.wasPressedThisFrame && escMenu.isPaused == false)
        {   
            if (inMusicMenu){
                WalkmanMenu.SetActive(false);
                inMusicMenu = false;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                Time.timeScale = 1f;
            }else{
                WalkmanMenu.SetActive(true);
                inMusicMenu = true;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                Time.timeScale = 0f;
            }
            
        }
        
    }

    public void TurnOnOff(){
        if (isPlaying == false){
        isPlaying = true;
        currentSource = audioSources[TrackNumber];
        currentSource.Play();
        }else{
        isPlaying = false;
        currentSource.Stop();
        }
        
    }

    public void PlayNext(){
        if (currentSource != null) currentSource.Stop();
        TrackNumber++;
        if (TrackNumber >= trackCount) TrackNumber = 0;
        isPlaying = true;
        currentSource = audioSources[TrackNumber];
        currentSource.Play();
    }
    public void PlayPrevious(){
        if (currentSource != null) currentSource.Stop();
        TrackNumber--;
        if (TrackNumber < 0 ) TrackNumber = trackCount - 1;
        isPlaying = true;
        currentSource = audioSources[TrackNumber];
        currentSource.Play();
    }


}
