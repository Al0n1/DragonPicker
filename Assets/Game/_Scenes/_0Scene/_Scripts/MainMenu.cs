using UnityEngine;
using UnityEngine.SceneManagement;


public class MainMenu : MonoBehaviour
{

    void Start()
    {
        // При попадании в главное меню ВСЕГДА сбрасываем все сохраненные данные
        PlayerPrefs.DeleteKey("CurrentLevel");
        PlayerPrefs.DeleteKey("ScoreAtLevelStart");
        PlayerPrefs.DeleteKey("InfiniteMode");
        PlayerPrefs.Save();
        
        // Убеждаемся что курсор виден в меню
        Cursor.visible = true;
        Time.timeScale = 1f;
        
        Debug.Log("Главное меню: все сохраненные данные сброшены");
    }

    public void PlayGame()
    {
        Cursor.visible = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    

    public void QuitGame()
    {
        Application.Quit();
    }

}
