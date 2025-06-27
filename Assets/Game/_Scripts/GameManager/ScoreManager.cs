using TMPro;
using UnityEngine;


public class ScoreManager : MonoBehaviour
{
    // Синглтон: статическая ссылка на единственный экземпляр этого класса
    public static ScoreManager Instance;

    public static int score;

    private TextMeshProUGUI scoreText;


    void Start()
    {
        scoreText = GameObject.FindWithTag("Scores").GetComponent<TextMeshProUGUI>();
    }


    void Awake()
    {
        // Реализация синглтона
        if (Instance == null)
        {
            Instance = this;
            //Делаем этот объект постоянным между сценами
            DontDestroyOnLoad(gameObject);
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


    void Update()
    {
        scoreText.text = $"Score: {ScoreManager.score}";
    }

}