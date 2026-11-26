using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI crystalText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI staminaText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject portalPanel;

    [SerializeField] private TextMeshProUGUI portalMessageText;

    [Header("Portal")]
    [SerializeField] private GameObject portalPrefab;


    [Header("Timer")]
    [SerializeField] private float timeLimit = 60f;

    [SerializeField] private GameObject winPanel;

    private int crystalsCollected = 0;
    private int crystalsTotal = 0;
    private float timeRemaining;
    private bool gameActive = true;
    private bool isWon = false;

    public int CrystalCount => crystalsCollected;
    public bool IsGameActive => gameActive;
    public bool IsWon => isWon;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        EnsurePlayerExists();

        SetupCameraForPlayer();

        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<EventSystem>();
            eventSystemObj.AddComponent<InputSystemUIInputModule>();
            Debug.Log("[GameManager] EventSystem created");
        }

        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas != null)
        {
            EndGameMenuUI endGameUI = canvas.GetComponent<EndGameMenuUI>();
            if (endGameUI == null)
            {
                endGameUI = canvas.gameObject.AddComponent<EndGameMenuUI>();
                Debug.Log("[GameManager] EndGameMenuUI added to Canvas");
            }
        }

        DifficultySettings diffSettings = FindObjectOfType<DifficultySettings>();
        if (diffSettings == null)
        {
            Debug.LogError("[GameManager] DifficultySettings not found! Using default time limit of 60 seconds.");
            timeLimit = 60f;
        }
        else
        {
            DifficultySettings.DifficultyConfig currentDifficulty = diffSettings.GetDifficultyConfig();
            timeLimit = currentDifficulty.timeLimit;
        }

        timeRemaining = timeLimit;
        UpdateCrystalUI();
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        if (portalPanel != null)
            portalPanel.SetActive(false);

        if (gameOverPanel != null)
        {
            Button restartButton = gameOverPanel.transform.Find("RestartButton")?.GetComponent<Button>();
            if (restartButton != null)
            {
                restartButton.onClick.RemoveAllListeners();
                restartButton.onClick.AddListener(RestartGame);
                Debug.Log("[GameManager] Restart button auto-wired");
            }
        }
    }

    private void Update()
    {
        if (!gameActive || isWon) return;
        timeRemaining -= Time.deltaTime;
        timeRemaining = Mathf.Max(0, timeRemaining);
        UpdateTimerUI();
        UpdateStaminaUI();

        if (timeRemaining <= 0)
            GameOver();
    }

    public void SetTotalCrystals(int total)
    {
        crystalsTotal = total;
        UpdateCrystalUI();
    }

    public void AddCrystal()
    {
        crystalsCollected++;
        UpdateCrystalUI();

        if (crystalsCollected >= crystalsTotal)
            Win();
    }

    private void UpdateCrystalUI()
    {
        if (crystalText != null)
            crystalText.text = $"Crystals: {crystalsCollected} / {crystalsTotal}";
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int seconds = Mathf.CeilToInt(timeRemaining);
            timerText.text = $"Time: {seconds}s";

            timerText.color = seconds <= 10 ? Color.red : Color.white;
        }
    }

    private void GameOver()
    {
        gameActive = false;
        Time.timeScale = 0f;
        Debug.Log("[GameManager] GAME OVER!");

        PlayerPrefs.SetInt("GameResult", 0);
        PlayerPrefs.SetInt("LastScore", crystalsCollected);
        PlayerPrefs.Save();

        SceneManager.LoadScene("MenuScene");
    }

    public void PortalEntered()
    {
        gameActive = false;
        Time.timeScale = 0f;
        Debug.Log("[GameManager] WIN!");

        PlayerPrefs.SetInt("GameResult", 1);
        PlayerPrefs.SetInt("LastScore", crystalsCollected);
        PlayerPrefs.Save();

        SceneManager.LoadScene("MenuScene");
    }


    private void Win()
    {
        isWon = true;
        Debug.Log("[GameManager] WIN! Portal opened!");

        SpawnPortal();

        if (portalMessageText != null)
        {
            portalMessageText.gameObject.SetActive(true);
            portalMessageText.text = "Portal opened! Find it!";
            portalMessageText.color = Color.cyan;
        }
    }

    private void SpawnPortal()
    {
        if (portalPrefab == null)
        {
            Debug.LogWarning("[GameManager] Portal prefab not assigned!");
            return;
        }

        float x = Random.Range(-40f, 40f);
        float z = Random.Range(-40f, 40f);

        Vector3 spawnPos = new Vector3(x, 0f, z);
        Ray ray = new Ray(new Vector3(x, 500f, z), Vector3.down);
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
            spawnPos = new Vector3(x, hit.point.y + 0.5f, z);

        GameObject portalObj = Instantiate(portalPrefab, spawnPos, Quaternion.identity);
        Portal portalScript = portalObj.GetComponent<Portal>();
        if (portalScript != null)
            portalScript.SetPortalActive(true);

        Debug.Log($"[GameManager] Portal spawned at {spawnPos}");
    }

    private void UpdateStaminaUI()
    {
        if (staminaText != null)
        {
            PlayerMovement playerMovement = FindObjectOfType<PlayerMovement>();
            if (playerMovement != null)
            {
                float staminaPercent = playerMovement.GetStaminaPercentage() * 100f;
                staminaText.text = $"Stamina: {staminaPercent:F0}%";

                if (staminaPercent > 50f)
                    staminaText.color = Color.green;
                else if (staminaPercent > 20f)
                    staminaText.color = Color.yellow;
                else
                    staminaText.color = Color.red;
            }
        }
    }

    public void RestartGame()
    {
        Debug.Log("[GameManager] Restarting game...");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void EnsurePlayerExists()
    {
        GameObject existingPlayer = GameObject.Find("Player");
        if (existingPlayer != null)
        {
            Debug.Log("[GameManager] Player already exists in scene");
            return;
        }

        Debug.Log("[GameManager] Player not found in scene! Creating at runtime...");

        GameObject astronautPrefab = Resources.Load<GameObject>("Stylized_Astronaut/Stylized Astronaut");

        if (astronautPrefab == null)
        {
            Debug.LogWarning("[GameManager] Astronaut prefab not found in Resources! Trying AssetDatabase...");
#if UNITY_EDITOR
            astronautPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Stylized_Astronaut/Stylized Astronaut.prefab");
#endif
        }

        GameObject player;
        if (astronautPrefab != null)
        {
            player = Instantiate(astronautPrefab);
            player.name = "Player";
            player.transform.position = new Vector3(0, 50, 0);
            Debug.Log("[GameManager] Stylized Astronaut instantiated");
        }
        else
        {
            Debug.LogWarning("[GameManager] Astronaut prefab not found! Using Capsule fallback");
            player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.transform.position = new Vector3(0, 50, 0);

            Collider col = player.GetComponent<Collider>();
            if (col != null) DestroyImmediate(col);
        }

        try
        {
            player.tag = "Player";
        }
        catch
        {
            Debug.LogWarning("[GameManager] Tag 'Player' does not exist");
        }

        Camera[] cameras = player.GetComponentsInChildren<Camera>(true);
        foreach (Camera cam in cameras)
        {
            DestroyImmediate(cam.gameObject);
            Debug.Log("[GameManager] Removed camera from Player");
        }

        Renderer[] renderers = player.GetComponentsInChildren<Renderer>();
        foreach (Renderer renderer in renderers)
        {
            renderer.enabled = true;
            Debug.Log($"[GameManager] Enabled Renderer on: {renderer.gameObject.name}");
        }

        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb == null) rb = player.AddComponent<Rigidbody>();

        rb.mass = 1;
        rb.linearDamping = 5;
        rb.angularDamping = 0.05f;
        rb.useGravity = true;
        rb.isKinematic = false;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        Collider[] colliders = player.GetComponents<Collider>();
        foreach (Collider c in colliders)
        {
            DestroyImmediate(c);
        }

        CapsuleCollider capsule = player.AddComponent<CapsuleCollider>();
        capsule.center = new Vector3(0, 1, 0);
        capsule.radius = 0.4f;
        capsule.height = 2f;
        capsule.isTrigger = false;

        if (player.GetComponent<PlayerInput>() == null)
        {
            player.AddComponent<PlayerInput>();
            Debug.Log("[GameManager] PlayerInput component added");
        }

        if (player.GetComponent<PlayerMovement>() == null)
        {
            player.AddComponent<PlayerMovement>();
            Debug.Log("[GameManager] PlayerMovement component added");
        }

        MonoBehaviour[] scripts = player.GetComponentsInChildren<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            string scriptName = script.GetType().Name;
            if (scriptName == "AstronautPlayer" || scriptName == "AstronautThirdPersonCamera")
            {
                script.enabled = false;
                Debug.Log($"[GameManager] Disabled legacy script: {scriptName}");
            }
        }

        Animator animator = player.GetComponent<Animator>();
        if (animator != null)
        {
            animator.enabled = true;
            Debug.Log("[GameManager] Animator enabled");
        }

        try
        {
            System.Type converterType = System.Type.GetType("MaterialConverter");
            if (converterType != null)
            {
                System.Reflection.MethodInfo method = converterType.GetMethod("ConvertAllMaterials",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                if (method != null)
                {
                    method.Invoke(null, new object[] { player });
                    Debug.Log("[GameManager] Material conversion attempted");
                }
            }
        }
        catch
        {
            Debug.Log("[GameManager] Material converter not available (expected in runtime)");
        }

        int playerLayer = LayerMask.NameToLayer("Player");
        if (playerLayer != -1)
        {
            player.layer = playerLayer;
        }

        Debug.Log("[GameManager] ✓ Player successfully created at runtime!");
    }

    private void SetupCameraForPlayer()
    {
        GameObject player = GameObject.Find("Player");
        if (player == null)
        {
            Debug.LogError("[GameManager] Player not found, cannot setup camera!");
            return;
        }

        Debug.Log($"[GameManager] Found Player at position: {player.transform.position}");

        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogWarning("[GameManager] Main Camera not found!");
            return;
        }

        Debug.Log($"[GameManager] Found Main Camera at position: {mainCamera.transform.position}");

        CameraFollow cameraFollow = mainCamera.GetComponent<CameraFollow>();
        if (cameraFollow == null)
        {
            cameraFollow = mainCamera.gameObject.AddComponent<CameraFollow>();
            Debug.Log("[GameManager] CameraFollow component added to camera");
        }

        cameraFollow.target = player.transform;
        cameraFollow.distance = 5f;
        cameraFollow.height = 2f;
        cameraFollow.smoothSpeed = 5f;

        Debug.Log($"[GameManager] ✓ Camera target set to Player (distance={cameraFollow.distance}, height={cameraFollow.height})");
        Debug.Log($"[GameManager] ✓ Camera now focusing on: {player.name}");
    }
}
