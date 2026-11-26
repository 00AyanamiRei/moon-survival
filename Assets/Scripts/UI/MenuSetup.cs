using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

/// <summary>
/// Setup script for creating the Menu scene with all UI elements
/// Menu: Tools → Menu Setup / Create Menu Scene
/// </summary>
public class MenuSetup : MonoBehaviour
{
#if UNITY_EDITOR

    // Шляхи до картинок через AssetDatabase (не Resources!)
    private const string BG_PATH = "Assets/Materials/images/background_menu.png";
    private const string BTN_PATH = "Assets/Materials/images/buttons/";
    private const string LABEL_PATH = "Assets/Materials/images/label/";

    [MenuItem("Tools/Menu Setup/Create Menu Scene")]
    public static void CreateMenuScene()
    {
        var newScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);

        GameObject cameraObj = new GameObject("Main Camera");
        cameraObj.tag = "MainCamera";
        Camera cam = cameraObj.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.05f, 0.02f, 0.1f);
        cameraObj.AddComponent<AudioListener>();

        // EventSystem
        GameObject eventSystemObj = new GameObject("EventSystem");
        eventSystemObj.AddComponent<EventSystem>();
        eventSystemObj.AddComponent<InputSystemUIInputModule>();

        // AudioManager
        GameObject audioManagerObj = new GameObject("AudioManager");
        audioManagerObj.AddComponent<AudioManager>();

        // DifficultySettings
        GameObject difficultySettingsObj = new GameObject("DifficultySettings");
        difficultySettingsObj.AddComponent<DifficultySettings>();

        // Canvas
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        RectTransform canvasRect = canvasObj.GetComponent<RectTransform>();
        canvasRect.anchorMin = Vector2.zero;
        canvasRect.anchorMax = Vector2.one;
        canvasRect.offsetMin = Vector2.zero;
        canvasRect.offsetMax = Vector2.zero;

        // Panels
        GameObject mainMenuPanel = CreatePanel("MainMenuPanel", canvasObj.transform);
        CreateMainMenuUI(mainMenuPanel);

        GameObject settingsPanel = CreatePanel("SettingsMenuPanel", canvasObj.transform);
        CreateSettingsMenuUI(settingsPanel);
        settingsPanel.SetActive(false);

        GameObject difficultyPanel = CreatePanel("DifficultyMenuPanel", canvasObj.transform);
        CreateDifficultyMenuUI(difficultyPanel);
        difficultyPanel.SetActive(false);

        GameObject gameOverPanel = CreatePanel("GameOverMenuPanel", canvasObj.transform);
        CreateGameOverMenuUI(gameOverPanel);
        gameOverPanel.SetActive(false);

        GameObject winPanel = CreatePanel("WinMenuPanel", canvasObj.transform);
        CreateWinMenuUI(winPanel);
        winPanel.SetActive(false);

        // MenuManager
        GameObject menuManagerObj = new GameObject("MenuManager");
        MenuManager menuManager = menuManagerObj.AddComponent<MenuManager>();

        SerializedObject so = new SerializedObject(menuManager);
        so.FindProperty("mainMenuPanel").objectReferenceValue = mainMenuPanel;
        so.FindProperty("settingsMenuPanel").objectReferenceValue = settingsPanel;
        so.FindProperty("difficultyMenuPanel").objectReferenceValue = difficultyPanel;
        so.FindProperty("gameOverMenuPanel").objectReferenceValue = gameOverPanel;
        so.FindProperty("winMenuPanel").objectReferenceValue = winPanel;
        so.ApplyModifiedProperties();

        EditorSceneManager.SaveScene(newScene, "Assets/Scenes/MenuScene.unity");
        Debug.Log("[MenuSetup] Menu scene created!");
    }

    // ─── HELPERS ────────────────────────────────────────────────────────────

    private static Sprite LoadSprite(string fullPath)
    {
        TextureImporter importer = AssetImporter.GetAtPath(fullPath) as TextureImporter;
        if (importer != null && importer.textureType != TextureImporterType.Sprite)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.SaveAndReimport();
        }

        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(fullPath);
        if (sprite == null)
            Debug.LogWarning($"[MenuSetup] Sprite not found: {fullPath}");
        return sprite;
    }

    private static GameObject CreatePanel(string name, Transform parent)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);

        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = panel.AddComponent<Image>();

        Sprite bg = LoadSprite(BG_PATH);
        if (bg != null)
        {
            image.sprite = bg;
            image.type = Image.Type.Simple;
            image.preserveAspect = false;
        }
        else
        {
            image.color = new Color(0.05f, 0.02f, 0.15f, 1f);
        }

        return panel;
    }

    private static Button CreateImageButton(string name, Transform parent, Vector2 position,
        string imageFile, Vector2 size, System.Action onClick)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);

        RectTransform rect = btnObj.AddComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image img = btnObj.AddComponent<Image>();
        Sprite sprite = LoadSprite(BTN_PATH + imageFile + ".png");
        if (sprite != null)
        {
            img.sprite = sprite;
            img.type = Image.Type.Simple;
            img.color = Color.white;

        }
        else
        {
            img.color = new Color(0.15f, 0.4f, 0.7f, 0.9f);
        }

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = img;

        ColorBlock colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f);
        colors.pressedColor = new Color(0.75f, 0.75f, 0.75f);
        colors.fadeDuration = 0.05f;
        btn.colors = colors;

        if (onClick != null)
            btn.onClick.AddListener(() => onClick());

        return btn;
    }

    private static TextMeshProUGUI CreateTitle(Transform parent, string text, Vector2 pos,
        float fontSize, Color color)
    {
        GameObject obj = new GameObject("Title");
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(900, 150);

        TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = color;
        tmp.fontStyle = FontStyles.Bold;
        return tmp;
    }

    // ─── MAIN MENU ───────────────────────────────────────────────────────────

    private static void CreateMainMenuUI(GameObject panel)
    {
        CreateTitle(panel.transform, "ENERGY COLLECTOR",
            new Vector2(0, 380), 90, new Color(1f, 0.85f, 0.1f));

        // Subtitle
        GameObject sub = new GameObject("Subtitle");
        sub.transform.SetParent(panel.transform, false);
        RectTransform subRect = sub.AddComponent<RectTransform>();
        subRect.anchoredPosition = new Vector2(0, 280);
        subRect.sizeDelta = new Vector2(800, 60);
        TextMeshProUGUI subText = sub.AddComponent<TextMeshProUGUI>();
        subText.text = "Collect all crystals and find the portal";
        subText.fontSize = 32;
        subText.alignment = TextAlignmentOptions.Center;
        subText.color = new Color(0.7f, 0.85f, 1f);

        // Buttons - wide, centered
        Vector2 btnSize = new Vector2(400, 250);
        CreateImageButton("PlayButton", panel.transform,
            new Vector2(0, 100), "button_play", btnSize,
            () => { FindObjectOfType<MenuManager>()?.OnPlayButtonClicked(); });

        CreateImageButton("SettingsButton", panel.transform,
            new Vector2(0, -50), "button_options", btnSize,
            () => { FindObjectOfType<MenuManager>()?.OnSettingsButtonClicked(); });

        CreateImageButton("QuitButton", panel.transform,
            new Vector2(0, -200), "button_quit", btnSize,
            () => { FindObjectOfType<MenuManager>()?.OnQuitButtonClicked(); });
    }

    // ─── SETTINGS MENU ───────────────────────────────────────────────────────

    private static void CreateSettingsMenuUI(GameObject panel)
    {
        CreateTitle(panel.transform, "SETTINGS",
            new Vector2(0, 400), 70, Color.cyan);

        CreateVolumeSlider("Master Volume", panel.transform, 200, "Master");
        CreateVolumeSlider("Music Volume",  panel.transform,  50, "Music");
        CreateVolumeSlider("SFX Volume",    panel.transform, -100, "SFX");

        CreateImageButton("BackButton", panel.transform,
            new Vector2(0, -300), "button_back", new Vector2(320, 200),
            () => { FindObjectOfType<MenuManager>()?.OnSettingsBackButtonClicked(); });

        panel.AddComponent<SettingsMenuUI>();
    }

    // ─── DIFFICULTY MENU ─────────────────────────────────────────────────────

    private static void CreateDifficultyMenuUI(GameObject panel)
    {
        CreateTitle(panel.transform, "SELECT DIFFICULTY",
            new Vector2(0, 400), 70, new Color(0.4f, 1f, 0.4f));

        Vector2 btnSize = new Vector2(340, 110);

        string[] names  = { "Easy", "Normal", "Hard", "Nightmare" };
        string[] labels = { "EASY", "NORMAL", "HARD", "NIGHTMARE" };
        Vector2[] positions = {
            new Vector2(-380, 150), new Vector2(380, 150),
            new Vector2(-380,  10), new Vector2(380,  10)
        };
        Color[] colors = {
            new Color(0.2f, 0.8f, 0.2f),
            new Color(0.2f, 0.5f, 1f),
            new Color(1f, 0.6f, 0.1f),
            new Color(0.9f, 0.1f, 0.1f),
        };

        for (int i = 0; i < 4; i++)
        {
            int idx = i;

            GameObject btnObj = new GameObject(names[i]);
            btnObj.transform.SetParent(panel.transform, false);
            RectTransform btnRect = btnObj.AddComponent<RectTransform>();
            btnRect.anchoredPosition = positions[i];
            btnRect.sizeDelta = btnSize;

            Image btnImg = btnObj.AddComponent<Image>();
            btnImg.color = colors[i] * new Color(1, 1, 1, 0.85f);

            Button btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = btnImg;
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.2f, 1.2f, 1.2f);
            cb.pressedColor = new Color(0.7f, 0.7f, 0.7f);
            btn.colors = cb;
            btn.onClick.AddListener(() => FindObjectOfType<MenuManager>()?.OnDifficultySelected(idx));

            GameObject textObj = new GameObject("Label");
            textObj.transform.SetParent(btnObj.transform, false);
            RectTransform tr = textObj.AddComponent<RectTransform>();
            tr.anchorMin = Vector2.zero;
            tr.anchorMax = Vector2.one;
            tr.offsetMin = Vector2.zero;
            tr.offsetMax = Vector2.zero;
            TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = labels[i];
            tmp.fontSize = 42;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
        }

        CreateImageButton("BackButton", panel.transform,
            new Vector2(0, -180), "button_back", new Vector2(320, 200),
            () => { FindObjectOfType<MenuManager>()?.OnSettingsBackButtonClicked(); });
    }

    // ─── GAME OVER MENU ──────────────────────────────────────────────────────

    private static void CreateGameOverMenuUI(GameObject panel)
    {
        GameObject labelObj = new GameObject("DefeatLabel");
        labelObj.transform.SetParent(panel.transform, false);
        RectTransform lr = labelObj.AddComponent<RectTransform>();
        lr.anchoredPosition = new Vector2(0, 200);
        lr.sizeDelta = new Vector2(800, 260);
        Image labelImg = labelObj.AddComponent<Image>();
        Sprite defeat = LoadSprite(LABEL_PATH + "label_defeate.png");
        if (defeat != null) { labelImg.sprite = defeat; labelImg.color = Color.white; }
        else
        {
            labelImg.color = Color.clear;

            TextMeshProUGUI fallback = labelObj.AddComponent<TextMeshProUGUI>();
            fallback.text = "DEFEAT!";
            fallback.fontSize = 90;
            fallback.fontStyle = FontStyles.Bold;
            fallback.alignment = TextAlignmentOptions.Center;
            fallback.color = new Color(0.9f, 0.1f, 0.1f);
        }

        Vector2 btnSize = new Vector2(360, 200);
        CreateImageButton("PlayAgainButton", panel.transform,
            new Vector2(-210, -120), "button_restart", btnSize,
            () => { FindObjectOfType<MenuManager>()?.OnPlayAgainButtonClicked(); });

        CreateImageButton("MainMenuButton", panel.transform,
            new Vector2(210, -120), "button_lobby", btnSize,
            () => { FindObjectOfType<MenuManager>()?.OnMainMenuButtonClicked(); });

        panel.AddComponent<EndGameMenuUI>();
    }

    // ─── WIN MENU ────────────────────────────────────────────────────────────

    private static void CreateWinMenuUI(GameObject panel)
    {
        GameObject labelObj = new GameObject("VictoryLabel");
        labelObj.transform.SetParent(panel.transform, false);
        RectTransform lr = labelObj.AddComponent<RectTransform>();
        lr.anchoredPosition = new Vector2(0, 200);
        lr.sizeDelta = new Vector2(800, 260);
        Image labelImg = labelObj.AddComponent<Image>();
        Sprite victory = LoadSprite(LABEL_PATH + "label_victory.png");
        if (victory != null) { labelImg.sprite = victory; labelImg.color = Color.white; }
        else
        {
            labelImg.color = Color.clear;
            TextMeshProUGUI fallback = labelObj.AddComponent<TextMeshProUGUI>();
            fallback.text = "VICTORY!";
            fallback.fontSize = 90;
            fallback.fontStyle = FontStyles.Bold;
            fallback.alignment = TextAlignmentOptions.Center;
            fallback.color = new Color(1f, 0.8f, 0.1f);
        }

        Vector2 btnSize = new Vector2(360, 200);
        CreateImageButton("PlayAgainButton", panel.transform,
            new Vector2(-210, -120), "button_restart", btnSize,
            () => { FindObjectOfType<MenuManager>()?.OnPlayAgainButtonClicked(); });

        CreateImageButton("MainMenuButton", panel.transform,
            new Vector2(210, -120), "button_lobby", btnSize,
            () => { FindObjectOfType<MenuManager>()?.OnMainMenuButtonClicked(); });

        panel.AddComponent<EndGameMenuUI>();
    }

    // ─── VOLUME SLIDER ───────────────────────────────────────────────────────

    private static void CreateVolumeSlider(string labelText, Transform parent,
        float yPos, string volumeType)
    {
        // Label
        GameObject labelObj = new GameObject($"{volumeType}Label");
        labelObj.transform.SetParent(parent, false);
        RectTransform labelRect = labelObj.AddComponent<RectTransform>();
        labelRect.anchoredPosition = new Vector2(-320, yPos);
        labelRect.sizeDelta = new Vector2(220, 50);
        TextMeshProUGUI label = labelObj.AddComponent<TextMeshProUGUI>();
        label.text = labelText;
        label.fontSize = 28;
        label.alignment = TextAlignmentOptions.Right;
        label.color = Color.white;

        // Slider background
        GameObject sliderObj = new GameObject($"{volumeType}Slider");
        sliderObj.transform.SetParent(parent, false);
        RectTransform sliderRect = sliderObj.AddComponent<RectTransform>();
        sliderRect.anchoredPosition = new Vector2(80, yPos);
        sliderRect.sizeDelta = new Vector2(420, 38);
        Image sliderBg = sliderObj.AddComponent<Image>();
        sliderBg.color = new Color(0.08f, 0.08f, 0.2f, 0.9f);

        Slider slider = sliderObj.AddComponent<Slider>();

        // Fill
        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(sliderObj.transform, false);
        RectTransform fillRect = fillObj.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = new Vector2(0.7f, 1f);
        fillRect.offsetMin = new Vector2(2, 2);
        fillRect.offsetMax = new Vector2(-2, -2);
        Image fillImage = fillObj.AddComponent<Image>();
        fillImage.color = new Color(0f, 0.85f, 0.9f);
        slider.fillRect = fillRect;
        slider.minValue = 0;
        slider.maxValue = 1;
        slider.value = 0.7f;

        // Percent text
        GameObject percentObj = new GameObject($"{volumeType}PercentText");
        percentObj.transform.SetParent(parent, false);
        RectTransform percentRect = percentObj.AddComponent<RectTransform>();
        percentRect.anchoredPosition = new Vector2(560, yPos);
        percentRect.sizeDelta = new Vector2(80, 50);
        TextMeshProUGUI percentText = percentObj.AddComponent<TextMeshProUGUI>();
        percentText.text = "70%";
        percentText.fontSize = 26;
        percentText.alignment = TextAlignmentOptions.Center;
        percentText.color = Color.cyan;
    }

#endif
}
