using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleMenu : MonoBehaviour {

    [SerializeField] private string gameSceneName = "SampleScene";

    public void PlayGame() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName); 
    }

    public void QuitGame() {
        Application.Quit();

        #if UNITY_EDITOR // Works inside the Unity editor
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
