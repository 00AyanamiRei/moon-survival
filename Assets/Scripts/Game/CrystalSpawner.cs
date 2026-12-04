using UnityEngine;

/// <summary>
/// Generates a random number of crystals when the game starts.
/// </summary>
public class CrystalSpawner : MonoBehaviour
{
    [Header("Crystal Prefab")]
    [SerializeField] private GameObject crystalPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private int minCrystals = 3;
    [SerializeField] private int maxCrystals = 8;
    [SerializeField] private float spawnAreaX = 45f;
    [SerializeField] private float spawnAreaZ = 45f;
    [SerializeField] private float spawnHeight = 1.5f;

    private void Start()
    {
        SpawnCrystals();
    }

    private void SpawnCrystals()
    {
        if (crystalPrefab == null)
        {
            Debug.LogError("[CrystalSpawner] Crystal prefab is not assigned; cannot spawn crystals.");
            return;
        }

        // Reading the number of crystals from DifficultySettings
        int count = minCrystals;
        DifficultySettings diffSettings = FindObjectOfType<DifficultySettings>();

        if (diffSettings != null)
        {
            DifficultySettings.DifficultyConfig difficulty = diffSettings.GetDifficultyConfig();
            count = difficulty.crystalCount;
            Debug.Log($"[CrystalSpawner] Using difficulty-based crystal count: {count}");
        }
        else
        {
            count = Random.Range(minCrystals, maxCrystals + 1);
            Debug.Log($"[CrystalSpawner] DifficultySettings not found, using random count: {count}");
        }

        Debug.Log($"[CrystalSpawner] Spawning {count} crystals");

        if (GameManager.Instance != null)
            GameManager.Instance.SetTotalCrystals(count);

        bool prefabHasMesh = HasMesh(crystalPrefab);
        if (!prefabHasMesh)
            Debug.LogWarning("[CrystalSpawner] Crystal prefab mesh is missing. Creating visible fallback crystals.");

        for (int i = 0; i < count; i++)
        {
            Vector3 randomPos = GetSpawnPosition();
            GameObject crystal = Instantiate(crystalPrefab, randomPos, Quaternion.identity, transform);
            if (!prefabHasMesh)
                AddFallbackVisual(crystal);

            // Apply the ruby material to all renderers
            Renderer[] renderers = crystal.GetComponentsInChildren<Renderer>();
            foreach (Renderer r in renderers)
            {
                Material rubyMaterial = MaterialSetup.CreateCrystalMaterial();
                r.material = rubyMaterial;
            }

            // Convert materials to URP where necessary (fallback solution)
            foreach (Renderer r in renderers)
            {
                foreach (Material mat in r.materials)
                {
                    if (mat.shader.name.Contains("Standard"))
                    {
                        mat.shader = Shader.Find("Universal Render Pipeline/Lit");
                    }
                }
            }

            // Remove all cameras from the crystal
            foreach (Camera cam in crystal.GetComponentsInChildren<Camera>(true))
            {
                Destroy(cam.gameObject);
            }
        }
    }

    private bool HasMesh(GameObject gameObject)
    {
        MeshFilter[] meshFilters = gameObject.GetComponentsInChildren<MeshFilter>(true);
        foreach (MeshFilter meshFilter in meshFilters)
        {
            if (meshFilter.sharedMesh != null)
                return true;
        }

        return false;
    }

    private void AddFallbackVisual(GameObject crystal)
    {
        GameObject fallback = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        fallback.name = "CrystalVisualFallback";
        fallback.transform.SetParent(crystal.transform, false);
        fallback.transform.localScale = new Vector3(0.55f, 0.85f, 0.55f);

        Collider fallbackCollider = fallback.GetComponent<Collider>();
        if (fallbackCollider != null)
            Destroy(fallbackCollider);
    }

    private Vector3 GetSpawnPosition()
    {
        float x = Random.Range(-spawnAreaX, spawnAreaX);
        float z = Random.Range(-spawnAreaZ, spawnAreaZ);

        // Top-down raycast — finding the terrain height
        Ray ray = new Ray(new Vector3(x, 500f, z), Vector3.down);
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
        {
            return new Vector3(x, hit.point.y + spawnHeight, z);
        }

        // Fallback if terrain is not found
        return new Vector3(x, spawnHeight, z);
    }
}
