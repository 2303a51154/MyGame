using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartGame : MonoBehaviour
{
    public void ResetLevel()
    {
        // 1. Reset time speed (crucial if you paused the game on Game Over)
        Time.timeScale = 1f;

        // 2. Reload the current active race track
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMapSelector()
    {
        Time.timeScale = 1f;
        // Change "MapSelectorSceneName" to the actual name of your map menu scene
        SceneManager.LoadScene("awakeScene"); 
    }
}