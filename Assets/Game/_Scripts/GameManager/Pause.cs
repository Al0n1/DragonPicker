using UnityEngine;
using UnityEngine.SceneManagement;

public class Pause : MonoBehaviour
{
    private bool isPaused = false;
    public GameObject panel;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Cursor.visible = true;
            TogglePause();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Убедимся, что время восстановлено перед выходом из сцены
            Time.timeScale = 1; 
            Cursor.visible = true;

            var sceneIndex = SceneManager.GetActiveScene().buildIndex;

            if (sceneIndex > 0)
            {
                // Если это не главная сцена, возвращаемся на предыдущую
                SceneManager.LoadScene(sceneIndex - 1);
            }
            else
            {
                // Если это главная сцена, перезагружаем её
                SceneManager.LoadScene(0);
            }
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        panel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0 : 1;

        // Находим все активные EnergyShield в сцене
        EnergyShield[] allShields = FindObjectsOfType<EnergyShield>();

        if (isPaused)
        {
            // Отключаем каждый из найденных щитов
            foreach (EnergyShield shield in allShields)
            {
                shield.enabled = false;
            }
            // Показываем курсор, чтобы можно было взаимодействовать с меню паузы
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            // Включаем каждый щит обратно
            foreach (EnergyShield shield in allShields)
            {
                shield.enabled = true;
            }
            // Снова скрываем курсор для удобства игры
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Confined;
        }
    }
}