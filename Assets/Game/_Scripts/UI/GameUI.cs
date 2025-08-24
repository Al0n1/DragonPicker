using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameUI : MonoBehaviour
{
    [Header("Панели")]
    public GameObject levelUpPanel;
    public GameObject infiniteModePanel;
    
    [Header("Тексты")]
    public TextMeshProUGUI levelUpText;
    public TextMeshProUGUI levelText;
    
    [Header("Кнопки")]
    public Button continueButton;
    public Button infiniteModeButton;
    public Button mainMenuButton;

    void Start()
    {
        SetupButtons();
        
        // Скрываем панели при старте
        if (levelUpPanel != null) levelUpPanel.SetActive(false);
        if (infiniteModePanel != null) infiniteModePanel.SetActive(false);
    }

    void SetupButtons()
    {
        if (continueButton != null)
        {
            continueButton.onClick.AddListener(() => {
                if (LevelManager.Instance != null)
                    LevelManager.Instance.OnContinueButtonClicked();
            });
        }

        if (infiniteModeButton != null)
        {
            infiniteModeButton.onClick.AddListener(() => {
                if (LevelManager.Instance != null)
                    LevelManager.Instance.OnInfiniteModeButtonClicked();
            });
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(() => {
                if (LevelManager.Instance != null)
                    LevelManager.Instance.OnMainMenuButtonClicked();
            });
        }
    }
}
