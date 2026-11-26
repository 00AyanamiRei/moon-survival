using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

/// <summary>
/// UI for the victory/defeat menu on the MainScene
/// </summary>
public class EndGameMenuUI : MonoBehaviour
{
    [SerializeField] private Button playAgainButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button lobbyButton;

    private void Start()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<EventSystem>();
            eventSystemObj.AddComponent<InputSystemUIInputModule>();
            Debug.Log("[EndGameMenuUI] EventSystem created");
        }

        SetupButtonListeners();
    }

    public void ShowWinMenu(int scoreValue)
    {
        DifficultySettings diffSettings = FindObjectOfType<DifficultySettings>();
        if (diffSettings == null)
        {
            Debug.LogError("[EndGameMenuUI] DifficultySettings not found!");
            return;
        }

        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("[EndGameMenuUI] Canvas not found!");
            return;
        }

        canvas.gameObject.SetActive(true);

        Transform portalPanelTransform = canvas.transform.Find("PortalPanel");
        if (portalPanelTransform != null)
        {
            GameObject portalPanel = portalPanelTransform.gameObject;
            portalPanel.SetActive(true);

            Transform titleTransform = portalPanel.transform.Find("TitleText");
            if (titleTransform != null)
            {
                TextMeshProUGUI titleText = titleTransform.GetComponent<TextMeshProUGUI>();
                if (titleText != null)
                {
                    titleText.text = "ПЕРЕМОГА!";
                    titleText.color = new Color(1, 0.843f, 0);
                    Debug.Log("[EndGameMenuUI] Set victory title");
                }
            }

            Transform difficultyTransform = portalPanel.transform.Find("DifficultyText");
            if (difficultyTransform != null)
            {
                TextMeshProUGUI difficultyText = difficultyTransform.GetComponent<TextMeshProUGUI>();
                if (difficultyText != null)
                {
                    GameDifficulty currentDifficulty = diffSettings.GetCurrentDifficulty();
                    string difficultyName = diffSettings.GetDifficultyName(currentDifficulty);
                    difficultyText.text = $"СКЛАДНІСТЬ: {difficultyName}";
                    Debug.Log("[EndGameMenuUI] Set victory difficulty");
                }
            }

            Debug.Log("[EndGameMenuUI] Win menu displayed");
        }
        else
        {
            Debug.LogError("[EndGameMenuUI] PortalPanel not found in Canvas!");
        }
    }

    public void ShowGameOverMenu()
    {
        DifficultySettings diffSettings = FindObjectOfType<DifficultySettings>();
        if (diffSettings == null)
        {
            Debug.LogError("[EndGameMenuUI] DifficultySettings not found!");
            return;
        }

        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("[EndGameMenuUI] Canvas not found!");
            return;
        }

        canvas.gameObject.SetActive(true);

        Transform gameOverPanelTransform = canvas.transform.Find("GameOverPanel");
        if (gameOverPanelTransform != null)
        {
            GameObject gameOverPanel = gameOverPanelTransform.gameObject;
            gameOverPanel.SetActive(true);

            Transform titleTransform = gameOverPanel.transform.Find("TitleText");
            if (titleTransform != null)
            {
                TextMeshProUGUI titleText = titleTransform.GetComponent<TextMeshProUGUI>();
                if (titleText != null)
                {
                    titleText.text = "ПОРАЗКА!";
                    titleText.color = Color.red;
                    Debug.Log("[EndGameMenuUI] Set game over title");
                }
            }

            Transform difficultyTransform = gameOverPanel.transform.Find("DifficultyText");
            if (difficultyTransform != null)
            {
                TextMeshProUGUI difficultyText = difficultyTransform.GetComponent<TextMeshProUGUI>();
                if (difficultyText != null)
                {
                    GameDifficulty currentDifficulty = diffSettings.GetCurrentDifficulty();
                    string difficultyName = diffSettings.GetDifficultyName(currentDifficulty);
                    difficultyText.text = $"СКЛАДНІСТЬ: {difficultyName}";
                    Debug.Log("[EndGameMenuUI] Set game over difficulty");
                }
            }

            Debug.Log("[EndGameMenuUI] Game Over menu displayed");
        }
        else
        {
            Debug.LogError("[EndGameMenuUI] GameOverPanel not found in Canvas!");
        }
    }

    private void SetupButtonListeners()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;

        Transform portalPanelTransform = canvas.transform.Find("PortalPanel");
        if (portalPanelTransform != null)
        {
            Button[] portalButtons = portalPanelTransform.GetComponentsInChildren<Button>();
            foreach (Button btn in portalButtons)
            {
                if (btn.name.Contains("Restart") || btn.name.Contains("PlayAgain"))
                {
                    btn.onClick.RemoveAllListeners();
                    btn.onClick.AddListener(OnPlayAgainClicked);
                    Debug.Log($"[EndGameMenuUI] Wired {btn.name} in PortalPanel");
                }
                else if (btn.name.Contains("Lobby") || btn.name.Contains("Menu"))
                {
                    btn.onClick.RemoveAllListeners();
                    btn.onClick.AddListener(OnLobbyClicked);
                    Debug.Log($"[EndGameMenuUI] Wired {btn.name} in PortalPanel");
                }
            }
        }

        Transform gameOverPanelTransform = canvas.transform.Find("GameOverPanel");
        if (gameOverPanelTransform != null)
        {
            Button[] gameOverButtons = gameOverPanelTransform.GetComponentsInChildren<Button>();
            foreach (Button btn in gameOverButtons)
            {
                if (btn.name.Contains("Restart") || btn.name.Contains("PlayAgain"))
                {
                    btn.onClick.RemoveAllListeners();
                    btn.onClick.AddListener(OnPlayAgainClicked);
                    Debug.Log($"[EndGameMenuUI] Wired {btn.name} in GameOverPanel");
                }
                else if (btn.name.Contains("Lobby") || btn.name.Contains("Menu"))
                {
                    btn.onClick.RemoveAllListeners();
                    btn.onClick.AddListener(OnLobbyClicked);
                    Debug.Log($"[EndGameMenuUI] Wired {btn.name} in GameOverPanel");
                }
            }
        }

        if (playAgainButton != null)
        {
            playAgainButton.onClick.RemoveAllListeners();
            playAgainButton.onClick.AddListener(OnPlayAgainClicked);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.RemoveAllListeners();
            mainMenuButton.onClick.AddListener(OnLobbyClicked);
        }

        if (lobbyButton != null)
        {
            lobbyButton.onClick.RemoveAllListeners();
            lobbyButton.onClick.AddListener(OnLobbyClicked);
        }
    }

    public void OnPlayAgainClicked()
    {
        Debug.Log("[EndGameMenuUI] Play Again clicked");
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainScene");
    }

    public void OnLobbyClicked()
    {
        Debug.Log("[EndGameMenuUI] Lobby clicked");
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuScene");
    }

    public void OnMainMenuClicked()
    {
        Debug.Log("[EndGameMenuUI] Main Menu clicked");
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuScene");
    }
}
