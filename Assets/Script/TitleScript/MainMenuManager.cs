using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    // This function will be called when Start button is clicked
    public void StartGame()
    {
        // Load your game scene
        // Replace "GameScene" with the actual name of your game scene
        SceneManager.LoadScene("GameScene");
        
        Debug.Log("Starting game...");
    }
    
    // This function will be called when Exit button is clicked
    public void ExitGame()
    {
        // This works when you build the game
        Application.Quit();
        
        Debug.Log("Exiting game...");
        
        // For testing in Unity Editor (the above won't work in editor)
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}