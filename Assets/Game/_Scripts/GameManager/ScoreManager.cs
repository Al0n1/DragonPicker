using TMPro;
using UnityEngine;


public class ScoreManager : MonoBehaviour
{
    // Синглтон: статическая ссылка на единственный экземпляр этого класса
    public static ScoreManager Instance;

    private int score;

    private TextMeshProUGUI scoreText;


    void Start()
    {
        scoreText = GameObject.FindWithTag("Scores").GetComponent<TextMeshProUGUI>();
        
        // Проверяем, если мы в главной сцене - сбрасываем счет
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "_0Scene")
        {
            score = 0;
            Debug.Log("ScoreManager: счет сброшен в главном меню");
        }
    }


    void Awake()
    {
        // Реализация синглтона БЕЗ DontDestroyOnLoad
        // Это означает, что ScoreManager будет уничтожаться при смене сцены
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            // Если экземпляр уже существует, уничтожаем этот дубликат
            Destroy(gameObject);
        }
    }


    public void AddPoint()
    {
        score += 1;
    }


    public void ResetScore()
    {
        score = 0;
    }


    public int GetScore()
    {
        return score;
    }


    void Update()
    {
        // Проверяем, находимся ли мы в бесконечном режиме
        bool isInfiniteMode = PlayerPrefs.GetInt("InfiniteMode", 0) == 1;
        
        if (isInfiniteMode)
        {
            // В бесконечном режиме показываем только очки
            scoreText.text = $"Очки: {score}";
        }
        else
        {
            // Обновляем текст счета с информацией о прогрессе уровня
            if (LevelManager.Instance != null)
            {
                int pointsToNext = LevelManager.Instance.GetPointsToNextLevel();
                if (pointsToNext > 0)
                {
                    scoreText.text = $"Очки: {score}\nДо следующего уровня: {pointsToNext}";
                }
                else
                {
                    scoreText.text = $"Очки: {score}";
                }
            }
            else
            {
                scoreText.text = $"Очки: {score}";
            }
        }
    }

}