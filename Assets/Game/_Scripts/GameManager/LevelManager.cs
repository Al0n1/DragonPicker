using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("UI элементы")]
    public TextMeshProUGUI levelText;
    public GameObject levelUpPanel;
    public GameObject infiniteModePanel;
    public TextMeshProUGUI levelUpText;

    private int currentLevel = 1;
    private int scoreAtLevelStart = 0;
    private DragonPicker dragonPicker;
    private EnemyDragon enemyDragon;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        dragonPicker = FindObjectOfType<DragonPicker>();
        enemyDragon = FindObjectOfType<EnemyDragon>();

        // Если UI элементы не назначены, пытаемся найти их
        if (levelText == null) levelText = GameObject.FindWithTag("LevelText")?.GetComponent<TextMeshProUGUI>();
        if (levelUpPanel == null) levelUpPanel = GameObject.FindWithTag("LevelUpPanel");
        if (infiniteModePanel == null) infiniteModePanel = GameObject.FindWithTag("InfiniteModePanel");

        // Получаем сохраненные данные уровня
        currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);
        scoreAtLevelStart = PlayerPrefs.GetInt("ScoreAtLevelStart", 0);
        
        // Проверяем, находимся ли мы в бесконечном режиме
        bool isInfiniteMode = PlayerPrefs.GetInt("InfiniteMode", 0) == 1;
        
        // Восстанавливаем счет во всех режимах (и в обычном, и в бесконечном)
        if (scoreAtLevelStart > 0 && ScoreManager.Instance != null)
        {
            // Сбрасываем текущий счет и устанавливаем сохраненное значение
            ScoreManager.Instance.ResetScore();
            for (int i = 0; i < scoreAtLevelStart; i++)
            {
                ScoreManager.Instance.AddPoint();
            }
        }

        // Устанавливаем уровень дракона
        if (enemyDragon != null)
        {
            enemyDragon.SetLevel(currentLevel);
        }

        UpdateUI();

        // Скрываем панели при старте
        if (levelUpPanel != null) levelUpPanel.SetActive(false);
        if (infiniteModePanel != null) infiniteModePanel.SetActive(false);
    }

    void Update()
    {
        CheckLevelProgress();
    }

    void CheckLevelProgress()
    {
        if (dragonPicker == null) return;

        // Проверяем, если мы в бесконечном режиме - не проверяем прогресс уровней
        bool isInfiniteMode = PlayerPrefs.GetInt("InfiniteMode", 0) == 1;
        if (isInfiniteMode)
        {
            return; // В бесконечном режиме не переходим на новые уровни
        }

        int currentScore = ScoreManager.Instance.GetScore();
        int pointsNeededForNextLevel = scoreAtLevelStart + dragonPicker.pointsPerLevel;

        if (currentScore >= pointsNeededForNextLevel)
        {
            if (currentLevel >= dragonPicker.maxLevels)
            {
                // Достигли максимального уровня - предлагаем бесконечный режим
                // Проверяем, что панель еще не показана, чтобы избежать повторных вызовов
                if (infiniteModePanel == null || !infiniteModePanel.activeInHierarchy)
                {
                    ShowInfiniteModePanel();
                }
            }
            else
            {
                // Переходим на следующий уровень
                // Проверяем, что панель еще не показана, чтобы избежать повторных вызовов
                if (levelUpPanel == null || !levelUpPanel.activeInHierarchy)
                {
                    LevelUp();
                }
            }
        }
    }

    void LevelUp()
    {
        currentLevel++;
        scoreAtLevelStart = ScoreManager.Instance.GetScore();

        // Сохраняем данные
        PlayerPrefs.SetInt("CurrentLevel", currentLevel);
        PlayerPrefs.SetInt("ScoreAtLevelStart", scoreAtLevelStart);
        PlayerPrefs.Save();

        ShowLevelUpPanel();
    }

    void ShowLevelUpPanel()
    {
        if (levelUpPanel != null && levelUpText != null)
        {
            levelUpPanel.SetActive(true);
            Time.timeScale = 0f; // Паузим игру

            // Автоматический переход через 4 секунды
            StartCoroutine(AutoLevelTransition());
        }
    }

    private System.Collections.IEnumerator AutoLevelTransition()
    {
        float timeLeft = 4f;
        string baseText = $"Поздравляем!\nУровень {currentLevel}\n\nДракон стал более хаотичным!\nЩиты восстановлены!";

        while (timeLeft > 0)
        {
            if (levelUpText != null)
            {
                levelUpText.text = baseText + $"\n\nПереход через: {Mathf.Ceil(timeLeft)}";
            }

            yield return new WaitForSecondsRealtime(0.1f); // Обновляем каждые 0.1 секунды
            timeLeft -= 0.1f;
        }

        // Автоматически переходим на следующий уровень
        OnContinueButtonClicked();
    }

    void ShowInfiniteModePanel()
    {
        if (infiniteModePanel != null)
        {
            infiniteModePanel.SetActive(true);
            Time.timeScale = 0f; // Паузим игру
            Cursor.visible = true; // Показываем курсор для взаимодействия с меню
        }
    }

    public void OnContinueButtonClicked()
    {
        if (levelUpPanel != null) levelUpPanel.SetActive(false);
        Time.timeScale = 1f; // Возобновляем игру

        // Перезагружаем сцену для применения изменений
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnInfiniteModeButtonClicked()
    {
        // Устанавливаем режим бесконечной игры
        PlayerPrefs.SetInt("InfiniteMode", 1);
        
        // Устанавливаем фиксированный уровень сложности (например, 70% от максимума)
        int infiniteLevel = Mathf.RoundToInt(dragonPicker.maxLevels * 0.7f);
        PlayerPrefs.SetInt("CurrentLevel", infiniteLevel);
        
        // Сохраняем текущие очки как начальные для бесконечного режима
        int currentScore = ScoreManager.Instance.GetScore();
        PlayerPrefs.SetInt("ScoreAtLevelStart", currentScore);
        
        PlayerPrefs.Save();

        if (infiniteModePanel != null) infiniteModePanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.visible = false; // Скрываем курсор для игры

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnMainMenuButtonClicked()
    {
        Time.timeScale = 1f;
        Cursor.visible = true; // Показываем курсор в меню
        
        // ПРИНУДИТЕЛЬНО сбрасываем очки перед выходом в меню
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ResetScore();
        }
        
        // Сбрасываем все уровневые данные
        PlayerPrefs.DeleteKey("CurrentLevel");
        PlayerPrefs.DeleteKey("ScoreAtLevelStart");
        PlayerPrefs.DeleteKey("InfiniteMode");
        PlayerPrefs.Save();
        
        Debug.Log("Все данные сброшены при выходе в главное меню");
        
        SceneManager.LoadScene("_0Scene");
    }

    void UpdateUI()
    {
        if (levelText != null)
        {
            bool isInfiniteMode = PlayerPrefs.GetInt("InfiniteMode", 0) == 1;
            if (isInfiniteMode)
            {
                levelText.text = "Уровень: ∞";
            }
            else
            {
                levelText.text = $"Уровень: {currentLevel}/{dragonPicker?.maxLevels ?? 10}";
            }
        }
    }

    public void ResetLevelData()
    {
        // Этот метод сбрасывает ТОЛЬКО уровневые данные
        // Очки сбрасываются отдельно в ScoreManager
        PlayerPrefs.DeleteKey("CurrentLevel");
        PlayerPrefs.DeleteKey("ScoreAtLevelStart");
        PlayerPrefs.DeleteKey("InfiniteMode");
        PlayerPrefs.Save();
    }

    public int GetCurrentLevel()
    {
        return currentLevel;
    }

    public int GetPointsToNextLevel()
    {
        int currentScore = ScoreManager.Instance.GetScore();
        int pointsNeeded = scoreAtLevelStart + dragonPicker.pointsPerLevel;
        return Mathf.Max(0, pointsNeeded - currentScore);
    }

    void OnDestroy()
    {
        // Гарантированно восстанавливаем время при уничтожении объекта
        Time.timeScale = 1f;
    }
}
