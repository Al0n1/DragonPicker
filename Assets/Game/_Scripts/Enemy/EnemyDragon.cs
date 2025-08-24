using UnityEngine;

public class EnemyDragon : MonoBehaviour
{

    public GameObject dragonEggPrefab;

    public float speed = 1f;
    public float baseMinSpeed = 2f;
    public float baseMaxSpeed = 3f;
    public float maxMinSpeed = 4f;
    public float maxMaxSpeed = 7f;
    
    // Текущие значения скорости (рассчитываются автоматически)
    private float minSpeed;
    private float maxSpeed;

    [Header("Настройки времени сброса яиц")]
    public float baseTimeBetweenEggDrops = 2f;
    public float minTimeBetweenEggDrops = 1f;
    public float timeBetweenEggDropsVariation = 0.5f; // +-50% вариация
    
    [Header("Бесконечный режим")]
    public int pointsPerDifficultyIncrease = 10; // Каждые 10 очков увеличиваем сложность
    
    private float currentTimeBetweenEggDrops;
    private int lastScoreCheck = 0; // Для отслеживания изменения очков
    private bool isInfiniteMode = false;

    public float leftRightDistance = 10f;

    [Header("Базовые значения случайности (уровень 1)")]
    public float baseChanceDirection = 0.02f;
    public float baseChanceSpeedChange = 0.01f;
    public float basePauseChance = 0.005f;
    
    [Header("Максимальные значения случайности (высокий уровень)")]
    public float maxChanceDirection = 0.4f;
    public float maxChanceSpeedChange = 0.2f;
    public float maxPauseChance = 0.1f;
    
    [Header("Настройки уровня")]
    public int currentLevel = 1;
    private int maxLevel = 10; // Будет установлено из DragonPicker
    
    public float pauseDuration = 1f;

    // Текущие значения случайности (рассчитываются автоматически)
    private float chanceDirection;
    private float chanceSpeedChange;
    private float pauseChance;
    
    private bool isPaused = false;
    private float pauseTimer = 0f;


    void Start()
    {
        // Получаем максимальное количество уровней из DragonPicker
        DragonPicker dragonPicker = FindObjectOfType<DragonPicker>();
        if (dragonPicker != null)
        {
            maxLevel = dragonPicker.maxLevels;
        }
        
        // Проверяем, находимся ли мы в бесконечном режиме
        isInfiniteMode = PlayerPrefs.GetInt("InfiniteMode", 0) == 1;
        
        CalculateRandomnessForLevel();
        
        // Инициализируем время сброса яиц
        currentTimeBetweenEggDrops = baseTimeBetweenEggDrops;
        
        Invoke("DropEgg", 2f);
    }

   
    /// Рассчитывает значения случайности на основе текущего уровня
    void CalculateRandomnessForLevel()
    {
        // Нормализуем уровень от 0 до 1
        float levelProgress = Mathf.Clamp01((float)(currentLevel - 1) / (maxLevel - 1));
        
        // Используем экспоненциальную прогрессию для более заметных изменений
        float exponentialProgress = levelProgress * levelProgress;
        
        // Интерполируем между базовыми и максимальными значениями
        chanceDirection = Mathf.Lerp(baseChanceDirection, maxChanceDirection, exponentialProgress);
        chanceSpeedChange = Mathf.Lerp(baseChanceSpeedChange, maxChanceSpeedChange, exponentialProgress);
        pauseChance = Mathf.Lerp(basePauseChance, maxPauseChance, exponentialProgress);
        
        // Рассчитываем диапазон скоростей для текущего уровня
        minSpeed = Mathf.Lerp(baseMinSpeed, maxMinSpeed, exponentialProgress);
        maxSpeed = Mathf.Lerp(baseMaxSpeed, maxMaxSpeed, exponentialProgress);
        
        // Проверяем валидность значений скорости
        if (float.IsNaN(minSpeed) || float.IsInfinity(minSpeed) || minSpeed <= 0)
        {
            Debug.LogWarning($"minSpeed is invalid ({minSpeed}), resetting to default");
            minSpeed = 2f;
        }
        
        if (float.IsNaN(maxSpeed) || float.IsInfinity(maxSpeed) || maxSpeed <= minSpeed)
        {
            Debug.LogWarning($"maxSpeed is invalid ({maxSpeed}), resetting to default");
            maxSpeed = minSpeed + 1f;
        }
        
        // Устанавливаем начальную скорость в пределах диапазона
        speed = Random.Range(minSpeed, maxSpeed) * (Random.value > 0.5f ? 1f : -1f);
        
        // Рассчитываем время между сбросами яиц в зависимости от уровня
        currentTimeBetweenEggDrops = Mathf.Lerp(baseTimeBetweenEggDrops, minTimeBetweenEggDrops, exponentialProgress);
        
        // Логируем для отладки
        Debug.Log($"Dragon Level {currentLevel}: Direction={chanceDirection:F3}, Speed={chanceSpeedChange:F3}, Pause={pauseChance:F3}, SpeedRange=[{minSpeed:F1}-{maxSpeed:F1}], EggDrop={currentTimeBetweenEggDrops:F1}s");
    }

    // Устанавливает новый уровень и пересчитывает случайность
    public void SetLevel(int newLevel)
    {
        currentLevel = Mathf.Clamp(newLevel, 1, maxLevel);
        CalculateRandomnessForLevel();
    }

    // Принудительно сбрасывает состояние дракона в случае ошибок
    public void ResetDragonState()
    {
        Debug.Log("Resetting dragon state due to invalid values");
        
        // Сбрасываем позицию в центр
        transform.position = new Vector3(0f, transform.position.y, transform.position.z);
        
        // Устанавливаем безопасные значения скорости
        minSpeed = 2f;
        maxSpeed = 4f;
        speed = 2f * (Random.value > 0.5f ? 1f : -1f);
        
        // Сбрасываем паузу
        isPaused = false;
        pauseTimer = 0f;
        
        // Пересчитываем параметры для текущего уровня
        CalculateRandomnessForLevel();
    }

    /// <summary>
    /// Проверяет необходимость увеличения сложности в бесконечном режиме
    /// </summary>
    void CheckInfiniteModeDifficulty()
    {
        int currentScore = ScoreManager.Instance.GetScore();
        
        // Проверяем, нужно ли увеличить сложность (каждые 10 очков)
        if (currentScore >= lastScoreCheck + pointsPerDifficultyIncrease)
        {
            lastScoreCheck = (currentScore / pointsPerDifficultyIncrease) * pointsPerDifficultyIncrease;
            
            // Вычисляем виртуальный уровень сложности на основе очков
            int baseDifficultyLevel = PlayerPrefs.GetInt("CurrentLevel", 1); // Стартовый уровень бесконечного режима
            int additionalLevels = currentScore / pointsPerDifficultyIncrease;
            int totalDifficultyLevel = baseDifficultyLevel + additionalLevels;
            
            // Ограничиваем максимальный уровень сложности
            totalDifficultyLevel = Mathf.Min(totalDifficultyLevel, maxLevel + 5); // +5 уровней сверх максимума
            
            // Временно меняем уровень для расчета сложности
            int originalLevel = currentLevel;
            currentLevel = totalDifficultyLevel;
            CalculateRandomnessForLevel();
            currentLevel = originalLevel; // Возвращаем для корректного отображения в UI
            
            Debug.Log($"Бесконечный режим: сложность уровня {totalDifficultyLevel} при {currentScore} очках (база: {baseDifficultyLevel})");
        }
    }


    void Update()
    {
        // В бесконечном режиме проверяем необходимость увеличения сложности
        if (isInfiniteMode && ScoreManager.Instance != null)
        {
            CheckInfiniteModeDifficulty();
        }
        
        // Обработка паузы
        if (isPaused)
        {
            pauseTimer -= Time.deltaTime;
            if (pauseTimer <= 0f)
            {
                isPaused = false;
                // После паузы выбираем случайную скорость и направление
                speed = Random.Range(minSpeed, maxSpeed) * (Random.value > 0.5f ? 1f : -1f);
            }
            return; // Не двигаемся во время паузы
        }

        Vector3 position = transform.position;
        
        // Проверяем валидность скорости и времени
        if (float.IsNaN(speed) || float.IsInfinity(speed))
        {
            Debug.LogWarning("Speed is NaN or Infinity, resetting to default value");
            speed = 2f;
        }
        
        if (float.IsNaN(Time.deltaTime) || float.IsInfinity(Time.deltaTime))
        {
            Debug.LogWarning("Time.deltaTime is invalid, skipping frame");
            return;
        }
        
        position.x += speed * Time.deltaTime;
        
        // Проверяем валидность позиции перед присвоением
        if (float.IsNaN(position.x) || float.IsInfinity(position.x))
        {
            Debug.LogError("Position.x is NaN or Infinity, resetting to center");
            position.x = 0f;
            speed = Random.Range(2f, 4f) * (Random.value > 0.5f ? 1f : -1f);
        }
        
        transform.position = position;

        // Отскок от границ с небольшой случайностью в скорости
        if (position.x < -leftRightDistance)
        {
            float newSpeed = Random.Range(minSpeed, maxSpeed);
            speed = float.IsNaN(newSpeed) || float.IsInfinity(newSpeed) ? 2f : newSpeed;
        }
        else if (position.x > leftRightDistance)
        {
            float newSpeed = -Random.Range(minSpeed, maxSpeed);
            speed = float.IsNaN(newSpeed) || float.IsInfinity(newSpeed) ? -2f : newSpeed;
        }
    }


    private void FixedUpdate()
    {
        if (isPaused) return;

        // Проверяем валидность скорости перед операциями
        if (float.IsNaN(speed) || float.IsInfinity(speed))
        {
            speed = Random.Range(2f, 4f) * (Random.value > 0.5f ? 1f : -1f);
            return;
        }

        // Случайное изменение направления
        if (Random.value < chanceDirection * Time.fixedDeltaTime)
        {
            speed *= -1;
        }

        // Случайное изменение скорости
        if (Random.value < chanceSpeedChange * Time.fixedDeltaTime)
        {
            float newSpeed = Random.Range(minSpeed, maxSpeed);
            // Проверяем валидность новой скорости
            if (!float.IsNaN(newSpeed) && !float.IsInfinity(newSpeed))
            {
                speed = speed > 0 ? newSpeed : -newSpeed;
            }
        }

        // Случайная пауза
        if (Random.value < pauseChance * Time.fixedDeltaTime)
        {
            isPaused = true;
            pauseTimer = Random.Range(0.5f, pauseDuration);
        }
    }


    private void DropEgg()
    {
        Vector3 myVector = new Vector3(0.0f, 5.0f, 0.0f);
        GameObject egg = Instantiate<GameObject>(dragonEggPrefab);
        egg.transform.position = transform.position + myVector;
        
        // Используем текущее время между сбросами яиц с вариацией
        float nextDropTime = currentTimeBetweenEggDrops + Random.Range(-timeBetweenEggDropsVariation, timeBetweenEggDropsVariation);
        nextDropTime = Mathf.Max(nextDropTime, 0.1f); // Минимум 0.1 секунды
        
        Invoke("DropEgg", nextDropTime);
    }

}
