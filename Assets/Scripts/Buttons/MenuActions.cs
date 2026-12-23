using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

public class QuickSceneTest : MonoBehaviour
{
    
    public string scenePath = "Assets/Scenes/SampleScene.unity";

    public void LoadTestScene()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR
        EditorSceneManager.LoadSceneInPlayMode(
            scenePath,
            new LoadSceneParameters(LoadSceneMode.Single)
        );
#else
        // In a real build, the scene must be in the Build Profiles/Settings scene list apparently
        SceneManager.LoadScene(scenePath);
#endif
    }
}
