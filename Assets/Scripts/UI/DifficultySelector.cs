using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// User interface for selecting the game difficulty
/// Displays 4 buttons with a title and a description of the difficulty level
/// </summary>
public class DifficultySelector : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private Button[] difficultyButtons;
    [SerializeField] private TextMeshProUGUI[] difficultyNames;
    [SerializeField] private TextMeshProUGUI[] difficultyDescriptions;
    [SerializeField] private Button backButton;

    private void Start()
    {
        DifficultySettings diffSettings = FindObjectOfType<DifficultySettings>();
        MenuManager menuManager = FindObjectOfType<MenuManager>();

        if (diffSettings == null)
        {
            Debug.LogError("[DifficultySelector] DifficultySettings not found!");
            return;
        }

        if (menuManager == null)
        {
            Debug.LogError("[DifficultySelector] MenuManager not found!");
            return;
        }

        for (int i = 0; i < difficultyButtons.Length; i++)
        {
            int index = i;
            difficultyButtons[i].onClick.AddListener(() => SelectDifficulty(index));

            GameDifficulty difficulty = (GameDifficulty)i;
            difficultyNames[i].text = diffSettings.GetDifficultyName(difficulty);
            difficultyDescriptions[i].text = diffSettings.GetDifficultyDescription(difficulty);
        }

        if (backButton != null)
            backButton.onClick.AddListener(() => menuManager.OnSettingsBackButtonClicked());

        if (title != null)
            title.text = "SELECTING THE DIFFICULTY LEVEL";
    }

    private void SelectDifficulty(int difficultyIndex)
    {
        MenuManager menuManager = FindObjectOfType<MenuManager>();
        if (menuManager != null)
            menuManager.OnDifficultySelected(difficultyIndex);
        else
            Debug.LogError("[DifficultySelector] MenuManager not found!");
    }
}
