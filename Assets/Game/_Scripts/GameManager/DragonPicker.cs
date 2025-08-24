using YG;
using YG.Utils.LB;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Collections;


public class DragonPicker : MonoBehaviour
{

    public GameObject energyShieldPrefab;

    public int maxNumEnergyShields = 3;

    public float energyShieldBottomY = -6f;

    public float energyShieldRadius = 1.5f;

    public List<GameObject> shieldList;

    public AudioSource audioSource;

    [Header("Система уровней")]
    public int maxLevels = 10;
    public int pointsPerLevel = 20;

    private int _serverHighScore = -1;


    void Start()
    {        
        for (int i = 1; i <= maxNumEnergyShields; i++)
        {
            GameObject tShieldGo = Instantiate<GameObject>(energyShieldPrefab);
            tShieldGo.transform.position = new Vector3(0, energyShieldBottomY, 0);
            
            // Возвращаем стандартное масштабирование без увеличения по уровням
            tShieldGo.transform.localScale = new Vector3(1 * i, 1 * i, 1 * i);

            shieldList.Add(tShieldGo);
        }
    }


    public void DragonEggDestroyed()
    {
        GameObject[] tDragonEggArray = GameObject.FindGameObjectsWithTag("Dragon Egg");
        foreach (GameObject tGO in tDragonEggArray)
        {
            Destroy(tGO);
        }

        int shieldIndex = shieldList.Count - 1;
        GameObject tShieldGO = shieldList[shieldIndex];
        shieldList.RemoveAt(shieldIndex);
        Destroy(tShieldGO);
        audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.Play();
        }

        if (shieldList.Count == 0)
        {
            Cursor.visible = true;

            StartCoroutine(CheckAndSubmitScoreRoutine());
        }
    }


    private IEnumerator CheckAndSubmitScoreRoutine()
    {
        // Можно показать игроку какой-нибудь UI элемент "Сохранение счета..."
        
        // Сбрасываем предыдущее значение
        _serverHighScore = -1;

        // 1. Подписываемся на событие получения данных с лидерборда
        YG2.onGetLeaderboard += OnLeaderboardGet;

        // 2. Отправляем запрос на получение данных.
        // Мы запрашиваем данные только для одного игрока - текущего.
        YG2.GetLeaderboard("leaderboard");

        // 3. Ждем, пока наш обработчик OnLeaderboardGet не получит данные
        // и не изменит значение _serverHighScore.
        yield return new WaitUntil(() => _serverHighScore != -1);

        // 4. После получения ответа, отписываемся от события, чтобы избежать утечек памяти
        YG2.onGetLeaderboard -= OnLeaderboardGet;

        // 5. Теперь у нас есть и текущий счет, и рекорд с сервера. Сравниваем.
        int currentScore = ScoreManager.Instance.GetScore();
        
        Debug.Log($"Статус авторизации: {YG2.player.auth}");
        Debug.Log($"Имя игрока: {YG2.player.name}");
        Debug.Log($"ID игрока: {YG2.player.id}");

        if (currentScore > _serverHighScore)
        {
            Debug.Log($"Новый серверный рекорд: {currentScore}! Предыдущий был: {_serverHighScore}");
            // Отправляем новый рекорд
            YG2.SetLeaderboard("leaderboard", currentScore);
        }
        else
        {
            Debug.Log($"Рекорд не побит. Текущий счет: {currentScore}, серверный рекорд: {_serverHighScore}");
        }

        // 6. Определяем куда переходить после проигрыша
        bool isFromMainMenu = !PlayerPrefs.HasKey("CurrentLevel") && !PlayerPrefs.HasKey("InfiniteMode");
        
        if (isFromMainMenu)
        {
            // Пришли из главного меню - обычное поведение (сбрасываем и идем в меню)
            ScoreManager.Instance.ResetScore();
            PlayerPrefs.DeleteKey("CurrentLevel");
            PlayerPrefs.DeleteKey("ScoreAtLevelStart");  
            PlayerPrefs.DeleteKey("InfiniteMode");
            PlayerPrefs.Save();
            SceneManager.LoadScene("_0Scene");
        }
        else
        {
            // Проиграли в процессе прохождения уровней - перезагружаем игру
            // Очки НЕ сбрасываем, они сохранятся в ScoreManager
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }


    private void OnLeaderboardGet(LBData lb)
    {
        // Проверяем, что это ответ для нужного нам лидерборда
        if (lb.technoName == "leaderboard")
        {
            // Ищем запись текущего игрока в полученных данных
            var userEntry = lb.currentPlayer;

            if (userEntry != null)
            {
                // Если запись найдена, берем его счет
                _serverHighScore = userEntry.score;
            }
            else
            {
                // Если записи нет, значит игрок еще не попадал в таблицу.
                // Его рекорд равен 0.
                _serverHighScore = 0;
            }
        }
    }

    
    private void OnDestroy()
    {
        YG2.onGetLeaderboard -= OnLeaderboardGet;
    }

}
