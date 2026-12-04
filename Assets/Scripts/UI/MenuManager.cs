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
        ConfigureMenuVisuals();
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

    private void ConfigureMenuVisuals()
    {
        TMP_FontAsset menuFont = FindMenuFont();

        ConfigureMenuPanel(mainMenuPanel, menuFont);
        ConfigureMenuPanel(settingsMenuPanel, menuFont);
        ConfigureMenuPanel(difficultyMenuPanel, menuFont);
        ConfigureMenuPanel(gameOverMenuPanel, menuFont);
        ConfigureMenuPanel(winMenuPanel, menuFont);

        ConfigureEndGameTitle(gameOverMenuPanel, "DefeatLabel", "DEFEAT", Color.red, menuFont);
        ConfigureEndGameTitle(winMenuPanel, "VictoryLabel", "VICTORY", new Color(1f, 0.84f, 0f), menuFont);
    }

    private TMP_FontAsset FindMenuFont()
    {
        GameObject[] panels =
        {
            mainMenuPanel,
            settingsMenuPanel,
            difficultyMenuPanel,
            gameOverMenuPanel,
            winMenuPanel
        };

        foreach (GameObject panel in panels)
        {
            if (panel == null)
                continue;

            TextMeshProUGUI[] texts = panel.GetComponentsInChildren<TextMeshProUGUI>(true);
            foreach (TextMeshProUGUI text in texts)
            {
                if (text.font != null)
                    return text.font;
            }
        }

        return TMP_Settings.defaultFontAsset;
    }

    private void ConfigureMenuPanel(GameObject panel, TMP_FontAsset menuFont)
    {
        if (panel == null)
            return;

        Image panelImage = panel.GetComponent<Image>();
        if (panelImage != null)
        {
            panelImage.sprite = null;
            panelImage.color = new Color(0.025f, 0.045f, 0.09f, 1f);
            panelImage.raycastTarget = false;
        }

        TextMeshProUGUI[] texts = panel.GetComponentsInChildren<TextMeshProUGUI>(true);
        foreach (TextMeshProUGUI text in texts)
        {
            Color textColor = text.color;
            if (textColor.r > 0.9f && textColor.g > 0.9f && textColor.b > 0.9f)
                text.color = new Color(0.82f, 0.9f, 1f, 1f);
        }

        Button[] buttons = panel.GetComponentsInChildren<Button>(true);
        foreach (Button button in buttons)
        {
            string label = GetButtonLabel(button.name);
            if (label == null)
                continue;

            ConfigureButton(button, label, menuFont);
        }
    }

    private string GetButtonLabel(string buttonName)
    {
        switch (buttonName)
        {
            case "PlayButton": return "PLAY";
            case "SettingsButton": return "SETTINGS";
            case "QuitButton": return "QUIT";
            case "BackButton": return "BACK";
            case "Easy": return "EASY";
            case "Normal": return "NORMAL";
            case "Hard": return "HARD";
            case "Nightmare": return "NIGHTMARE";
            case "PlayAgainButton": return "PLAY AGAIN";
            case "MainMenuButton": return "MAIN MENU";
            default: return null;
        }
    }

    private void ConfigureButton(Button button, string labelText, TMP_FontAsset menuFont)
    {
        GameObject buttonObject = button.gameObject;
        Image buttonImage = button.GetComponent<Image>();
        if (buttonImage != null)
        {
            buttonImage.sprite = null;
            if (button.name != "Easy" && button.name != "Normal" && button.name != "Hard" && button.name != "Nightmare")
                buttonImage.color = new Color(0.08f, 0.24f, 0.38f, 1f);
        }

        RectTransform buttonRect = button.GetComponent<RectTransform>();
        if (buttonRect != null)
        {
            if (button.name == "PlayButton" || button.name == "SettingsButton" || button.name == "QuitButton")
            {
                float y = button.name == "PlayButton" ? 80f : button.name == "SettingsButton" ? 0f : -80f;
                buttonRect.sizeDelta = new Vector2(320f, 70f);
                buttonRect.anchoredPosition = new Vector2(0f, y);
            }
            else if (button.name == "BackButton")
            {
                buttonRect.sizeDelta = new Vector2(240f, 65f);
                buttonRect.anchoredPosition = new Vector2(0f, -300f);
            }
            else if (button.name == "PlayAgainButton" || button.name == "MainMenuButton")
            {
                buttonRect.sizeDelta = new Vector2(320f, 70f);
            }
        }

        TextMeshProUGUI label = buttonObject.GetComponentInChildren<TextMeshProUGUI>(true);
        if (label == null)
        {
            GameObject labelObject = new GameObject("ButtonLabel", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(buttonObject.transform, false);
            label = labelObject.GetComponent<TextMeshProUGUI>();
        }

        ConfigureText(label, labelText, menuFont, Color.white, 32f, TextAlignmentOptions.Center);
    }

    private void ConfigureEndGameTitle(GameObject panel, string objectName, string title, Color color, TMP_FontAsset menuFont)
    {
        if (panel == null)
            return;

        Transform titleObject = panel.transform.Find(objectName);
        if (titleObject == null)
        {
            GameObject newTitle = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI));
            newTitle.transform.SetParent(panel.transform, false);
            TextMeshProUGUI newText = newTitle.GetComponent<TextMeshProUGUI>();
            ConfigureText(newText, title, menuFont, color, 72f, TextAlignmentOptions.Center);
            return;
        }

        Image titleImage = titleObject.GetComponent<Image>();
        if (titleImage != null)
        {
            titleImage.sprite = null;
            titleImage.color = new Color(1f, 1f, 1f, 0f);
            titleImage.raycastTarget = false;
        }

        RectTransform titleRect = titleObject.GetComponent<RectTransform>();
        if (titleRect != null)
        {
            titleRect.sizeDelta = new Vector2(800f, 150f);
            titleRect.anchoredPosition = new Vector2(0f, 200f);
        }

        TextMeshProUGUI label = titleObject.GetComponentInChildren<TextMeshProUGUI>(true);
        if (label == null)
        {
            GameObject labelObject = new GameObject("TitleText", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(titleObject, false);
            label = labelObject.GetComponent<TextMeshProUGUI>();
        }

        ConfigureText(label, title, menuFont, color, 72f, TextAlignmentOptions.Center);
    }

    private void ConfigureText(TextMeshProUGUI text, string value, TMP_FontAsset font, Color color, float fontSize, TextAlignmentOptions alignment)
    {
        RectTransform rect = text.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        text.transform.SetAsLastSibling();

        text.text = value;
        if (font != null)
            text.font = font;
        text.fontSize = fontSize;
        text.fontSizeMin = 18f;
        text.fontSizeMax = fontSize;
        text.enableAutoSizing = true;
        text.fontStyle = FontStyles.Bold;
        text.alignment = alignment;
        text.color = color;
        text.raycastTarget = false;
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
