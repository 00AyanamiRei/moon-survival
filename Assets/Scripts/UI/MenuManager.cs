using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// A manager for all the game’s menus, in the style of Star Wars
/// </summary>
public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject settingsMenuPanel;
    [SerializeField] private GameObject difficultyMenuPanel;
    [SerializeField] private GameObject gameOverMenuPanel;
    [SerializeField] private GameObject winMenuPanel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Debug.Log("[MenuManager] Instance initialized!");
    }

    private void Start()
    {
        ConnectButtons();

        if (PlayerPrefs.HasKey("GameResult"))
        {
            int result = PlayerPrefs.GetInt("GameResult");
            int score = PlayerPrefs.GetInt("LastScore", 0);
            PlayerPrefs.DeleteKey("GameResult");
            PlayerPrefs.DeleteKey("LastScore");

            if (result == 1)
                ShowWinMenu();
            else
                ShowGameOverMenu();
        }
        else
        {
            ShowMainMenu();
        }
    }

    private void ConnectButton(string buttonName, UnityEngine.Events.UnityAction action)
    {
        GameObject btnObj = GameObject.Find(buttonName);
        if (btnObj != null)
        {
            Button btn = btnObj.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(action);
                Debug.Log($"[MenuManager] Connected button: {buttonName}");
            }
        }
        else
        {
            Debug.LogWarning($"[MenuManager] Button not found: {buttonName}");
        }
    }

    private void ConnectButtons()
    {
        ConnectButton("PlayButton", OnPlayButtonClicked);
        ConnectButton("SettingsButton", OnSettingsButtonClicked);
        ConnectButton("QuitButton", OnQuitButtonClicked);

        ConnectButtonInPanel(difficultyMenuPanel, "Easy", () => OnDifficultySelected(0));
        ConnectButtonInPanel(difficultyMenuPanel, "Normal", () => OnDifficultySelected(1));
        ConnectButtonInPanel(difficultyMenuPanel, "Hard", () => OnDifficultySelected(2));
        ConnectButtonInPanel(difficultyMenuPanel, "Nightmare", () => OnDifficultySelected(3));
        ConnectButtonInPanel(difficultyMenuPanel, "BackButton", OnSettingsBackButtonClicked);

        ConnectButtonInPanel(settingsMenuPanel, "BackButton", OnSettingsBackButtonClicked);

        ConnectButtonInPanel(gameOverMenuPanel, "PlayAgainButton", OnPlayAgainButtonClicked);
        ConnectButtonInPanel(gameOverMenuPanel, "MainMenuButton", OnMainMenuButtonClicked);
        ConnectButtonInPanel(winMenuPanel, "PlayAgainButton", OnPlayAgainButtonClicked);
        ConnectButtonInPanel(winMenuPanel, "MainMenuButton", OnMainMenuButtonClicked);
    }

    private void ConnectButtonInPanel(GameObject panel, string buttonName, UnityEngine.Events.UnityAction action)
    {
        if (panel == null) return;

        Button btn = panel.transform.Find(buttonName)?.GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(action);
            Debug.Log($"[MenuManager] Connected button: {buttonName} in {panel.name}");
        }
        else
        {
            Debug.LogWarning($"[MenuManager] Button '{buttonName}' not found in {panel.name}");
        }
    }

    public void ShowMainMenu()
    {
        Debug.Log("[MenuManager] ShowMainMenu() called");
        HideAllMenus();
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
        Time.timeScale = 1f;
    }

    public void OnPlayButtonClicked()
    {
        Debug.Log("[MenuManager] OnPlayButtonClicked()");
        ShowDifficultyMenu();
    }

    public void OnSettingsButtonClicked()
    {
        Debug.Log("[MenuManager] OnSettingsButtonClicked()");
        ShowSettingsMenu();
    }

    public void OnQuitButtonClicked()
    {
        Debug.Log("[MenuManager] OnQuitButtonClicked()");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ============ SETTINGS MENU ============
    public void ShowSettingsMenu()
    {
        Debug.Log("[MenuManager] ShowSettingsMenu()");
        HideAllMenus();
        if (settingsMenuPanel != null)
            settingsMenuPanel.SetActive(true);
    }

    public void OnSettingsBackButtonClicked()
    {
        Debug.Log("[MenuManager] OnSettingsBackButtonClicked()");
        ShowMainMenu();
    }

    // ============ DIFFICULTY MENU ============
    public void ShowDifficultyMenu()
    {
        Debug.Log("[MenuManager] ShowDifficultyMenu()");
        HideAllMenus();
        if (difficultyMenuPanel != null)
            difficultyMenuPanel.SetActive(true);
    }

    public void OnDifficultySelected(int difficultyIndex)
    {
        Debug.Log($"[MenuManager] OnDifficultySelected({difficultyIndex})");

        DifficultySettings difficultySettings = FindObjectOfType<DifficultySettings>();

        if (difficultySettings == null)
        {
            Debug.LogError("[MenuManager] DifficultySettings not found in scene!");
            return;
        }

        difficultySettings.SetDifficulty((GameDifficulty)difficultyIndex);
        Debug.Log($"[MenuManager] Difficulty set to: {(GameDifficulty)difficultyIndex}");
        StartGame();
    }

    // ============ GAME OVER / WIN MENU ============
    public void ShowGameOverMenu()
    {
        Debug.Log("[MenuManager] ShowGameOverMenu()");
        HideAllMenus();
        if (gameOverMenuPanel != null)
            gameOverMenuPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ShowWinMenu()
    {
        Debug.Log("[MenuManager] ShowWinMenu()");
        HideAllMenus();
        if (winMenuPanel != null)
            winMenuPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void OnPlayAgainButtonClicked()
    {
        Debug.Log("[MenuManager] OnPlayAgainButtonClicked()");
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainScene", LoadSceneMode.Single);
    }

    public void OnMainMenuButtonClicked()
    {
        Debug.Log("[MenuManager] OnMainMenuButtonClicked()");
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuScene", LoadSceneMode.Single);
    }

    // ============ HELPERS ============
    private void StartGame()
    {
        Debug.Log("[MenuManager] StartGame()");
        SceneManager.LoadScene("MainScene", LoadSceneMode.Single);
    }

    private void HideAllMenus()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);
        if (settingsMenuPanel != null)
            settingsMenuPanel.SetActive(false);
        if (difficultyMenuPanel != null)
            difficultyMenuPanel.SetActive(false);
        if (gameOverMenuPanel != null)
            gameOverMenuPanel.SetActive(false);
        if (winMenuPanel != null)
            winMenuPanel.SetActive(false);
    }
}
