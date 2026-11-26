using UnityEngine;

/// <summary>
/// A game difficulty system with settings for each level
/// </summary>
public enum GameDifficulty
{
    Easy,      // Plenty of time, few enemies, more health
    Normal,    // Balanced
    Hard,      // Less time, more enemies, less health
    Nightmare  // Extremely difficult
}

public class DifficultySettings : MonoBehaviour
{
    public static DifficultySettings Instance { get; private set; }

    [System.Serializable]
    public struct DifficultyConfig
    {
        public GameDifficulty difficulty;
        public float timeLimit;
        public int alienCount;
        public float alienSpeed;
        public float damageMultiplier;
        public int crystalCount;
    }

    private GameDifficulty currentDifficulty = GameDifficulty.Normal;

    private DifficultyConfig[] difficultyConfigs = new DifficultyConfig[]
    {
        new DifficultyConfig
        {
            difficulty = GameDifficulty.Easy,
            timeLimit = 120f,
            alienCount = 2,
            alienSpeed = 0.5f,
            damageMultiplier = 0.5f,
            crystalCount = 4
        },
        new DifficultyConfig
        {
            difficulty = GameDifficulty.Normal,
            timeLimit = 60f,
            alienCount = 3,
            alienSpeed = 1.0f,
            damageMultiplier = 1.0f,
            crystalCount = 6
        },
        new DifficultyConfig
        {
            difficulty = GameDifficulty.Hard,
            timeLimit = 55f,      // increased from 40s
            alienCount = 3,       // reduced from 4
            alienSpeed = 1.2f,    // reduced from 1.5f
            damageMultiplier = 1.2f,  // reduced from 1.5f
            crystalCount = 7      // reduced from 8
        },
        new DifficultyConfig
        {
            difficulty = GameDifficulty.Nightmare,
            timeLimit = 45f,      // increased from 30s
            alienCount = 4,       // reduced from 5
            alienSpeed = 1.6f,    // reduced from 2.0f
            damageMultiplier = 1.5f,  // reduced from 2.0f
            crystalCount = 8      // reduced from 2.0f
        }
    };

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Load the selected difficulty level from PlayerPrefs
        int difficulty = PlayerPrefs.GetInt("SelectedDifficulty", (int)GameDifficulty.Normal);
        SetDifficulty((GameDifficulty)difficulty);
    }

    public void SetDifficulty(GameDifficulty difficulty)
    {
        currentDifficulty = difficulty;
        PlayerPrefs.SetInt("SelectedDifficulty", (int)difficulty);
        PlayerPrefs.Save();
        Debug.Log($"[DifficultySettings] Difficulty set to: {difficulty}");
    }

    public GameDifficulty GetCurrentDifficulty() => currentDifficulty;

    public DifficultyConfig GetDifficultyConfig()
    {
        return difficultyConfigs[(int)currentDifficulty];
    }

    public string GetDifficultyName()
    {
        return currentDifficulty switch
        {
            GameDifficulty.Easy => "ЛЕГКО",
            GameDifficulty.Normal => "НОРМАЛЬНО",
            GameDifficulty.Hard => "ВАЖКО",
            GameDifficulty.Nightmare => "АПОКАЛІПСИС",
            _ => "НЕВІДОМО"
        };
    }

    public string GetDifficultyDescription()
    {
        return currentDifficulty switch
        {
            GameDifficulty.Easy => "Багато часу, мало ворогів. Для новачків.",
            GameDifficulty.Normal => "Классичний рівень складності. Вичуспер.",
            GameDifficulty.Hard => "Випробування навичок. Тільки для героїв.",
            GameDifficulty.Nightmare => "Апокаліпсис. Сочуствую тебе з серцем.",
            _ => "Невідомо..."
        };
    }

    public string GetDifficultyName(GameDifficulty difficulty)
    {
        return difficulty switch
        {
            GameDifficulty.Easy => "ЛЕГКО",
            GameDifficulty.Normal => "НОРМАЛЬНО",
            GameDifficulty.Hard => "ВАЖКО",
            GameDifficulty.Nightmare => "АПОКАЛІПСИС",
            _ => "НЕВІДОМО"
        };
    }

    public string GetDifficultyDescription(GameDifficulty difficulty)
    {
        return difficulty switch
        {
            GameDifficulty.Easy => "Багато часу, мало ворогів. Для новачків.",
            GameDifficulty.Normal => "Класичний рівень складності.",
            GameDifficulty.Hard => "Випробування навичок. Тільки для героїв.",
            GameDifficulty.Nightmare => "Апокаліпсис. Тільки для сміливих.",
            _ => "Невідомо..."
        };
    }
}
