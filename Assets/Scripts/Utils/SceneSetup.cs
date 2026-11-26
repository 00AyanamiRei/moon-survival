using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// Editor script for automatic scene setup.
/// Menu: Tools → Scene Setup
/// </summary>
public class SceneSetup
{
    [MenuItem("Tools/Scene Setup/Create Portal Prefab from Thundercloud")]
    public static void CreatePortalPrefab()
    {
        // Find the Thundercloud1 prefab
        string thundercloudPath = "Assets/FlexUnit/Thundercloud/Prefabs/Thundercloud1.prefab";
        GameObject thundercloudPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(thundercloudPath);

        if (thundercloudPrefab == null)
        {
            EditorUtility.DisplayDialog("Error", $"Thundercloud1 prefab not found at: {thundercloudPath}", "OK");
            return;
        }

        // Create an empty GameObject for the portal
        GameObject portalParent = new GameObject("PortalPrefab");
        portalParent.tag = "Portal";

        // Instance Thundercloud1 as a child object
        GameObject thundercloud = PrefabUtility.InstantiatePrefab(thundercloudPrefab, portalParent.transform) as GameObject;
        if (thundercloud != null)
        {
            thundercloud.name = "Thundercloud1";
            thundercloud.transform.localPosition = Vector3.zero;
            thundercloud.transform.localScale = Vector3.one;
        }

        // Add the Portal script to the parent (PorktalPrefab)
        Portal portalScript = portalParent.AddComponent<Portal>();

        // Added a SphereCollider for the trigger
        SphereCollider sphereCollider = portalParent.GetComponent<SphereCollider>();
        if (sphereCollider == null)
        {
            sphereCollider = portalParent.AddComponent<SphereCollider>();
            sphereCollider.radius = 2f;
            sphereCollider.isTrigger = true;
        }

        // Create a ‘Prefabs’ folder if it does not exist
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            AssetDatabase.CreateFolder("Assets", "Prefabs");

        // Save as a prefab
        string prefabPath = "Assets/Prefabs/PortalPrefab.prefab";
        PrefabUtility.SaveAsPrefabAsset(portalParent, prefabPath);

        // Remove from the hierarchy
        Object.DestroyImmediate(portalParent);

        Debug.Log($"[Scene Setup] PortalPrefab created and saved to: {prefabPath}");
        EditorUtility.DisplayDialog("Success", $"PortalPrefab created at: {prefabPath}\n\nNow assign it to GameManager → Portal field!", "OK");
        AssetDatabase.Refresh();
    }

    [MenuItem("Tools/Scene Setup/Create Basic Scene")]
    public static void CreateBasicScene()
    {
        // Cannot run during play mode
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Error", "Cannot create scene during Play Mode! Stop the game first.", "OK");
            return;
        }

        // Import TextMeshPro resources if missing
        ImportTextMeshProResources();

        // Load Lunar Landscape scene
        string lunarScenePath = "Assets/Lunar Landscape 3D/Scenes/LunarLandscape3D.unity";
        Scene lunarScene = EditorSceneManager.OpenScene(lunarScenePath, OpenSceneMode.Single);

        // Clean up demo cameras FIRST (before they interfere)
        CleanupAssetCameras();

        // Add Player
        CreatePlayer();

        // Add Camera with follow
        CreateFollowCamera();

        // Add Crystal Spawner
        CreateCrystalSpawner();

        // Setup Skybox
        SetupSkybox();

        // Create Directional Lighting
        CreateDirectionalLight();

        // Create UI Canvas with game texts
        CreateUICanvas();

        // Spawn Alien
        CreateAlien();

        // Create GameManager
        CreateGameManager();

        // Save scene
        EditorSceneManager.SaveScene(lunarScene, "Assets/Scenes/MainScene.unity");

        Debug.Log("[Scene Setup] SUCCESS - Lunar Landscape loaded with Player & Camera and saved to MainScene.unity");
    }

    private static void ImportTextMeshProResources()
    {
        // Check if TMP resources are already imported by looking for essential files
        string tmpResourcePath = "Assets/TextMesh Pro/Resources";

        if (!AssetDatabase.IsValidFolder(tmpResourcePath))
        {
            Debug.Log("[Scene Setup] TextMeshPro resources not found. Importing essential resources...");

            // Try to import TMP resources via the TMP class
            try
            {
                // Use reflection to call the import method
                System.Type tmpPackageType = System.Type.GetType("TMPro.TMP_PackageResourceImporter, Unity.TextMeshPro");
                if (tmpPackageType != null)
                {
                    System.Reflection.MethodInfo importMethod = tmpPackageType.GetMethod("ImportResourcesImmediate",
                        System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public);

                    if (importMethod != null)
                    {
                        importMethod.Invoke(null, null);
                        Debug.Log("[Scene Setup] TextMeshPro Essential Resources imported successfully!");
                        AssetDatabase.Refresh();
                    }
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[Scene Setup] Could not auto-import TextMeshPro resources: {ex.Message}");
                Debug.LogWarning("[Scene Setup] Please manually import via: Window > TextMesh Pro > Import TMP Essential Resources");
            }
        }
        else
        {
            Debug.Log("[Scene Setup] TextMeshPro resources already imported");
        }
    }

    [MenuItem("Tools/Scene Setup/Load Lunar Landscape (View Only)")]
    public static void LoadLunarLandscapeOnly()
    {
        // Cannot run during play mode
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Error", "Cannot open scene during Play Mode! Stop the game first.", "OK");
            return;
        }

        string lunarScenePath = "Assets/Lunar Landscape 3D/Scenes/LunarLandscape3D.unity";
        EditorSceneManager.OpenScene(lunarScenePath, OpenSceneMode.Single);
        Debug.Log("[Scene Setup] Loaded: Lunar Landscape 3D (original scene for preview)");
    }

    [MenuItem("Tools/Scene Setup/Add Boundary Walls")]
    public static void CreateBoundaryWalls()
    {
        // Cannot run during play mode
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Error", "Cannot create walls during Play Mode! Stop the game first.", "OK");
            return;
        }

        // Create invisible boundary walls around the ground
        CreateWall("Wall_North", new Vector3(0, 1, 50), new Vector3(100, 3, 1));
        CreateWall("Wall_South", new Vector3(0, 1, -50), new Vector3(100, 3, 1));
        CreateWall("Wall_East", new Vector3(50, 1, 0), new Vector3(1, 3, 100));
        CreateWall("Wall_West", new Vector3(-50, 1, 0), new Vector3(1, 3, 100));

        Debug.Log("[Scene Setup] Boundary walls created (invisible)");
    }

    private static void CreateWall(string name, Vector3 position, Vector3 scale)
    {
        // Create cube
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.position = position;
        wall.transform.localScale = scale;

        // Disable Mesh Renderer (invisible, but collider stays)
        MeshRenderer renderer = wall.GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            renderer.enabled = false;
        }

        // Remove default mesh collider from primitive
        Collider oldCollider = wall.GetComponent<Collider>();
        if (oldCollider != null && !(oldCollider is BoxCollider))
        {
            Object.DestroyImmediate(oldCollider);
        }

        // Ensure BoxCollider exists and is active
        BoxCollider boxCollider = wall.GetComponent<BoxCollider>();
        if (boxCollider == null)
        {
            boxCollider = wall.AddComponent<BoxCollider>();
        }
        boxCollider.isTrigger = false;

        // Add static Rigidbody (doesn't move)
        Rigidbody rb = wall.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = wall.AddComponent<Rigidbody>();
        }
        rb.isKinematic = true;
        rb.useGravity = false;

        Debug.Log($"[Scene Setup] Wall '{name}' created at {position} with scale {scale} (invisible)");
    }

    private static void CleanupAssetCameras()
    {
        // Find and completely disable demo camera objects by name
        string[] demoCameraNames = { "DemoCamera", "ShowcaseCamera", "CinematicCamera", "PreviewCamera", "CameraRig" };
        foreach (string cameraName in demoCameraNames)
        {
            GameObject demoCamera = GameObject.Find(cameraName);
            if (demoCamera != null)
            {
                demoCamera.SetActive(false);
                Debug.Log($"[Scene Setup] Disabled demo camera object: {cameraName}");
            }
        }

        // Find all cameras in the scene
        Camera[] allCameras = Object.FindObjectsOfType<Camera>();
        Debug.Log($"[Scene Setup] Found {allCameras.Length} cameras in scene");

        foreach (Camera cam in allCameras)
        {
            string camName = cam.gameObject.name;

            // Keep only the MainCamera (our player camera)
            if (cam.gameObject.CompareTag("MainCamera"))
            {
                // Make sure it's the active one
                cam.enabled = true;
                cam.depth = 0;
                Debug.Log($"[Scene Setup] Keeping and enabling MainCamera: {camName}");
                continue;
            }

            // Disable all other cameras completely
            cam.gameObject.SetActive(false);
            Debug.Log($"[Scene Setup] Disabled camera object: {camName}");

            // Also disable animator if present (demo camera animations)
            Animator animator = cam.GetComponent<Animator>();
            if (animator != null)
            {
                animator.enabled = false;
                Debug.Log($"[Scene Setup] Disabled Animator on: {camName}");
            }

            // Disable any camera control scripts
            MonoBehaviour[] scripts = cam.GetComponents<MonoBehaviour>();
            foreach (MonoBehaviour script in scripts)
            {
                if (script == null) continue;
                string scriptName = script.GetType().Name;
                if (scriptName.Contains("Camera") || scriptName.Contains("Fly") || scriptName.Contains("Orbit") || scriptName.Contains("Follow"))
                {
                    script.enabled = false;
                    Debug.Log($"[Scene Setup] Disabled script '{scriptName}' on: {camName}");
                }
            }
        }

        // Also disable Cinemachine cameras if present
        var cinematicComponents = Object.FindObjectsOfType<MonoBehaviour>();
        foreach (var obj in cinematicComponents)
        {
            if (obj == null) continue;
            string typeName = obj.GetType().Name;
            if (typeName.Contains("Cinemachine") || typeName.Contains("Timeline"))
            {
                obj.enabled = false;
                Debug.Log($"[Scene Setup] Disabled Cinemachine/Timeline component: {typeName} on {obj.gameObject.name}");
            }
        }

        Debug.Log("[Scene Setup] Asset cameras cleanup complete - MainCamera is now the only active camera");
    }

    private static void SetupSkybox()
    {
        // Use specific Starfield Space skybox material
        string skyboxPath = "Assets/StarfieldSpace/Material/StarfieldSpaceMaterial.mat";
        Material skyboxMaterial = AssetDatabase.LoadAssetAtPath<Material>(skyboxPath);

        if (skyboxMaterial != null)
        {
            RenderSettings.skybox = skyboxMaterial;
            Debug.Log($"[Scene Setup] Skybox applied: {skyboxPath}");
        }
        else
        {
            Debug.LogWarning($"[Scene Setup] Skybox not found at: {skyboxPath}");
            Debug.LogWarning("[Scene Setup] Make sure the Starfield Space package is imported!");
        }
    }

    private static void CreateDirectionalLight()
    {
        // Remove the old lighting, if there is any
        Light[] existingLights = Object.FindObjectsOfType<Light>();
        foreach (Light light in existingLights)
        {
            if (light.gameObject.name == "Directional Light" || light.gameObject.name == "AmbientLight")
                Object.DestroyImmediate(light.gameObject);
        }

        // Direct sunlight
        GameObject sunObj = new GameObject("Directional Light");
        Light sunLight = sunObj.AddComponent<Light>();
        sunLight.type = LightType.Directional;
        sunLight.intensity = 1.8f;
        sunLight.color = Color.white;

        // Sun angle (morning/afternoon)
        sunObj.transform.rotation = Quaternion.Euler(50, 135, 0);

        Debug.Log("[Scene Setup] Directional Light created - Day lighting");

        // Additional soft light from a different angle (Fill Light)
        GameObject fillObj = new GameObject("Fill Light");
        Light fillLight = fillObj.AddComponent<Light>();
        fillLight.type = LightType.Directional;
        fillLight.intensity = 0.6f;
        fillLight.color = new Color(0.8f, 0.9f, 1.0f); // Cool blue

        // On the other side
        fillObj.transform.rotation = Quaternion.Euler(30, -45, 0);

        Debug.Log("[Scene Setup] Fill Light created - Secondary lighting");

        // Stage set-up - set design and lighting
        RenderSettings.ambientLight = new Color(0.4f, 0.4f, 0.5f);
        RenderSettings.ambientIntensity = 0.8f;
        RenderSettings.defaultReflectionMode = UnityEngine.Rendering.DefaultReflectionMode.Skybox;

        Debug.Log("[Scene Setup] Lighting setup complete - Day time scene");
    }

    private static void CreateGround()
    {
        // Create Plane (flat ground)
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(10, 1, 10); // 100x100 units

        // Remove default collider
        Collider oldCollider = ground.GetComponent<Collider>();
        if (oldCollider != null)
            Object.DestroyImmediate(oldCollider);

        // Add BoxCollider for physics
        BoxCollider boxCollider = ground.AddComponent<BoxCollider>();
        boxCollider.center = new Vector3(0, -0.5f, 0);
        boxCollider.size = new Vector3(100, 1, 100); // Large collision area to match visual
        boxCollider.isTrigger = false;

        // Add Rigidbody (static)
        Rigidbody rb = ground.AddComponent<Rigidbody>();
        rb.mass = 100;
        rb.linearDamping = 0;
        rb.angularDamping = 0;
        rb.useGravity = true;
        rb.isKinematic = true;
        rb.collisionDetectionMode = CollisionDetectionMode.Discrete;

        // Apply material
        CreateGroundMaterial(ground);

        // Set layer if exists
        int groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer != -1)
        {
            ground.layer = groundLayer;
        }
        else
        {
            ground.layer = 0;
        }

        Debug.Log("[Scene Setup] Ground (Plane) created - 100x100 units, BoxCollider");
    }

    private static void CreatePlayer()
    {
        // Load Stylized Astronaut prefab
        string astronautPrefabPath = "Assets/Stylized_Astronaut/Stylized Astronaut.prefab";
        GameObject astronautPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(astronautPrefabPath);

        GameObject player;
        if (astronautPrefab != null)
        {
            // Instantiate the prefab
            player = Object.Instantiate(astronautPrefab);
            player.name = "Player";
            player.transform.position = new Vector3(0, 50, 0); // Spawn high to fall onto lunar landscape terrain
            Debug.Log("[Scene Setup] Stylized Astronaut model loaded and instantiated");
        }
        else
        {
            // Fallback to Capsule if prefab not found
            Debug.LogWarning($"[Scene Setup] Astronaut prefab not found at: {astronautPrefabPath}. Using Capsule fallback.");
            player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.transform.position = new Vector3(0, 50, 0);
        }

        // Try to add Player tag
        try
        {
            player.tag = "Player";
        }
        catch
        {
            Debug.LogWarning("[Scene Setup] Tag 'Player' does not exist.");
        }

        Camera[] playerCameras = player.GetComponentsInChildren<Camera>(true);
        foreach (Camera cam in playerCameras)
        {
            Debug.Log($"[Scene Setup] Removed camera object: {cam.gameObject.name}");
            Object.DestroyImmediate(cam.gameObject);
        }

        Renderer[] allRenderers = player.GetComponentsInChildren<Renderer>();
        foreach (Renderer renderer in allRenderers)
        {
            renderer.enabled = true;
            Debug.Log($"[Scene Setup] Enabled Renderer on: {renderer.gameObject.name}");
        }

        Collider[] existingColliders = player.GetComponents<Collider>();
        foreach (Collider col in existingColliders)
        {
            Object.DestroyImmediate(col);
        }

        // Add CapsuleCollider for physics
        CapsuleCollider capsule = player.AddComponent<CapsuleCollider>();
        capsule.center = new Vector3(0, 1, 0);
        capsule.radius = 0.4f;
        capsule.height = 2f;
        capsule.isTrigger = false;

        // Add Rigidbody
        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = player.AddComponent<Rigidbody>();
        }

        rb.mass = 1;
        rb.linearDamping = 5;
        rb.angularDamping = 0.05f;
        rb.useGravity = true;
        rb.isKinematic = false;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        // Add PlayerInput component
        if (player.GetComponent<PlayerInput>() == null)
        {
            player.AddComponent<PlayerInput>();
            Debug.Log("[Scene Setup] PlayerInput added");
        }

        // Add PlayerMovement script
        if (player.GetComponent<PlayerMovement>() == null)
        {
            player.AddComponent<PlayerMovement>();
            Debug.Log("[Scene Setup] PlayerMovement added");
        }

        // Disable old Astronaut scripts that use legacy Input API
        MonoBehaviour[] allScripts = player.GetComponentsInChildren<MonoBehaviour>();
        foreach (MonoBehaviour script in allScripts)
        {
            string scriptName = script.GetType().Name;
            if (scriptName == "AstronautPlayer" || scriptName == "AstronautThirdPersonCamera")
            {
                script.enabled = false;
                Debug.Log($"[Scene Setup] Disabled legacy script: {scriptName} (uses old Input API)");
            }
        }

        // Ensure Animator is enabled for animations
        Animator animator = player.GetComponent<Animator>();
        if (animator != null)
        {
            animator.enabled = true;
            Debug.Log("[Scene Setup] Animator enabled for Astronaut model");
        }

        // Convert materials from Built-in to URP (fix rendering issue)
        Debug.Log("[Scene Setup] Converting Astronaut materials from Built-in to URP...");
        MaterialConverter.ConvertAllMaterials(player);

        // Verify materials are loaded and visible
        Renderer[] renderers = player.GetComponentsInChildren<Renderer>();
        Debug.Log($"[Scene Setup] Found {renderers.Length} renderers. Materials loaded: {(renderers.Length > 0 ? "YES" : "NO")}");
        foreach (Renderer renderer in renderers)
        {
            if (renderer.sharedMaterial != null)
            {
                Debug.Log($"[Scene Setup]   - Renderer: {renderer.gameObject.name}, Material: {renderer.sharedMaterial.name}, Shader: {renderer.sharedMaterial.shader.name}");
            }
        }

        // Set Player layer
        int playerLayer = LayerMask.NameToLayer("Player");
        if (playerLayer != -1)
        {
            player.layer = playerLayer;
        }

        Debug.Log("[Scene Setup] Player (Stylized Astronaut) created with physics configured");
    }

    private static void CreateFollowCamera()
    {
        // Find or create Main Camera
        GameObject cameraObj = GameObject.FindGameObjectWithTag("MainCamera");

        if (cameraObj == null)
        {
            cameraObj = new GameObject("Main Camera");
            cameraObj.tag = "MainCamera";
            Debug.Log("[Scene Setup] Main Camera created");
        }

        // Set camera position (third-person)
        cameraObj.transform.position = new Vector3(0, 2, -5);
        cameraObj.transform.rotation = Quaternion.identity;

        // Add Camera component
        Camera camera = cameraObj.GetComponent<Camera>();
        if (camera == null)
        {
            camera = cameraObj.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.Skybox; // Use Skybox instead of Solid Color
            camera.fieldOfView = 60f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 1000f;
        }

        // Add AudioListener
        if (cameraObj.GetComponent<AudioListener>() == null)
        {
            cameraObj.AddComponent<AudioListener>();
        }

        // Add CameraFollower script
        CameraFollower follower = cameraObj.GetComponent<CameraFollower>();
        if (follower == null)
        {
            follower = cameraObj.AddComponent<CameraFollower>();
        }

        // Find Player and set as target using public method
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            follower.SetTarget(player.transform);
            Debug.Log("[Scene Setup] Camera Follow configured - Player set as target");
        }
        else
        {
            Debug.LogWarning("[Scene Setup] Player not found! Camera target not set.");
        }
    }

    private static void CreateCrystalSpawner()
    {
        // Find or create CrystalSpawner object
        GameObject spawnerObj = GameObject.Find("CrystalSpawner");

        if (spawnerObj == null)
        {
            spawnerObj = new GameObject("CrystalSpawner");
            Debug.Log("[Scene Setup] CrystalSpawner GameObject created");
        }

        // Add CrystalSpawner component
        CrystalSpawner spawner = spawnerObj.GetComponent<CrystalSpawner>();
        if (spawner == null)
        {
            spawner = spawnerObj.AddComponent<CrystalSpawner>();
            Debug.Log("[Scene Setup] CrystalSpawner component added");
        }

        // Load and assign crystal prefab
        string crystalPath = "Assets/Models/crystal.fbx";
        GameObject crystalModel = AssetDatabase.LoadAssetAtPath<GameObject>(crystalPath);

        if (crystalModel != null)
        {
            // Create a prefab instance to prepare it
            GameObject crystalInstance = Object.Instantiate(crystalModel);
            crystalInstance.name = "Crystal";

            // Add Box Collider (trigger) for collection detection
            BoxCollider boxCollider = crystalInstance.GetComponent<BoxCollider>();
            if (boxCollider == null)
            {
                boxCollider = crystalInstance.AddComponent<BoxCollider>();
            }
            boxCollider.isTrigger = true;  // Make it a trigger for touch detection
            boxCollider.size = new Vector3(0.5f, 0.5f, 0.5f);

            // Add CollectCrystal script for collection logic
            if (crystalInstance.GetComponent<CollectCrystal>() == null)
            {
                crystalInstance.AddComponent<CollectCrystal>();
            }

            // Apply the ruby material to all renderers
            Renderer[] renderers = crystalInstance.GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in renderers)
            {
                Material rubyMaterial = MaterialSetup.CreateCrystalMaterial();
                renderer.material = rubyMaterial;
            }
            Debug.Log($"[Scene Setup] Ruby material applied to {renderers.Length} renderers");

            // Save as prefab for reuse
            string prefabPath = "Assets/Prefabs/Crystal.prefab";
            GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(crystalInstance, prefabPath);

            Object.DestroyImmediate(crystalInstance);

            // Assign the prefab to CrystalSpawner
            System.Reflection.FieldInfo field = typeof(CrystalSpawner).GetField("crystalPrefab",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            if (field != null)
            {
                field.SetValue(spawner, savedPrefab);
                Debug.Log("[Scene Setup] Crystal prefab created with ruby material and assigned to CrystalSpawner");
            }
        }
        else
        {
            Debug.LogWarning($"[Scene Setup] Crystal model not found at: {crystalPath}");
        }

        Debug.Log("[Scene Setup] CrystalSpawner configured");
    }

    private static void CreateGroundMaterial(GameObject ground)
    {
        // Create material with texture
        Material groundMaterial = new Material(Shader.Find("Standard"));
        groundMaterial.name = "Ground_Material";

        // Load asteroid texture
        string texturePath = "Assets/Materials/TCom_Rock_Asteroid_header.png";
        Texture2D groundTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);

        if (groundTexture != null)
        {
            // Apply texture to material
            groundMaterial.SetTexture("_MainTex", groundTexture);
            Debug.Log($"[Scene Setup] Ground texture applied: {texturePath}");
        }
        else
        {
            Debug.LogWarning($"[Scene Setup] Ground texture not found at: {texturePath}");
            // Fallback to green color if texture not found
            groundMaterial.color = new Color(0.2f, 0.6f, 0.2f);
        }

        // Material settings
        groundMaterial.SetFloat("_Glossiness", 0.4f); // Slightly glossy rocky texture
        groundMaterial.SetFloat("_Metallic", 0.1f); // Minimal metallic

        // Apply material to renderer
        foreach (Renderer renderer in ground.GetComponentsInChildren<Renderer>())
        {
            renderer.material = groundMaterial;
        }

        Debug.Log("[Scene Setup] Ground material applied");
    }

    private static void CreateUICanvas()
    {
        // Find or create Canvas
        Canvas existingCanvas = Object.FindObjectOfType<Canvas>();
        GameObject canvasObj;

        if (existingCanvas != null)
        {
            canvasObj = existingCanvas.gameObject;
            Debug.Log("[Scene Setup] Canvas already exists");
        }
        else
        {
            canvasObj = new GameObject("Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<GraphicRaycaster>();

            RectTransform canvasRt = canvasObj.GetComponent<RectTransform>();
            canvasRt.anchorMin = Vector2.zero;
            canvasRt.anchorMax = Vector2.one;
            canvasRt.offsetMin = Vector2.zero;
            canvasRt.offsetMax = Vector2.zero;

            Debug.Log("[Scene Setup] Canvas created");
        }

        // Create or find CrystalText (top-left)
        Transform crystalTextTransform = canvasObj.transform.Find("CrystalText");
        GameObject crystalTextObj;
        if (crystalTextTransform == null)
        {
            crystalTextObj = new GameObject("CrystalText");
            crystalTextObj.transform.SetParent(canvasObj.transform, false);

            TextMeshProUGUI crystalText = crystalTextObj.AddComponent<TextMeshProUGUI>();
            crystalText.text = "Crystals: 0";
            crystalText.fontSize = 36;

            RectTransform crystalRt = crystalTextObj.GetComponent<RectTransform>();
            crystalRt.anchorMin = new Vector2(0, 1);
            crystalRt.anchorMax = new Vector2(0, 1);
            crystalRt.pivot = new Vector2(0, 1);
            crystalRt.anchoredPosition = new Vector2(20, -20);
            crystalRt.sizeDelta = new Vector2(300, 100);

            Debug.Log("[Scene Setup] CrystalText created");
        }
        else
        {
            crystalTextObj = crystalTextTransform.gameObject;
        }

        // Create or find TimerText (top-right)
        Transform timerTextTransform = canvasObj.transform.Find("TimerText");
        GameObject timerTextObj;
        if (timerTextTransform == null)
        {
            timerTextObj = new GameObject("TimerText");
            timerTextObj.transform.SetParent(canvasObj.transform, false);

            TextMeshProUGUI timerText = timerTextObj.AddComponent<TextMeshProUGUI>();
            timerText.text = "Time: 60s";
            timerText.fontSize = 36;
            timerText.alignment = TextAlignmentOptions.TopRight;

            RectTransform timerRt = timerTextObj.GetComponent<RectTransform>();
            timerRt.anchorMin = new Vector2(1, 1);
            timerRt.anchorMax = new Vector2(1, 1);
            timerRt.pivot = new Vector2(1, 1);
            timerRt.anchoredPosition = new Vector2(-20, -20);
            timerRt.sizeDelta = new Vector2(300, 100);

            Debug.Log("[Scene Setup] TimerText created");
        }
        else
        {
            timerTextObj = timerTextTransform.gameObject;
        }

        // Create or find GameOverPanel
        Transform panelTransform = canvasObj.transform.Find("GameOverPanel");
        GameObject panelObj;
        if (panelTransform == null)
        {
            panelObj = new GameObject("GameOverPanel");
            panelObj.transform.SetParent(canvasObj.transform, false);

            Image panelImage = panelObj.AddComponent<Image>();
            panelImage.color = new Color(0, 0, 0, 0.8f);

            RectTransform panelRt = panelObj.GetComponent<RectTransform>();
            panelRt.anchorMin = Vector2.zero;
            panelRt.anchorMax = Vector2.one;
            panelRt.offsetMin = Vector2.zero;
            panelRt.offsetMax = Vector2.zero;

            // === TITLE TEXT ===
            GameObject titleTextObj = new GameObject("TitleText");
            titleTextObj.transform.SetParent(panelObj.transform, false);

            TextMeshProUGUI titleText = titleTextObj.AddComponent<TextMeshProUGUI>();
            titleText.text = "ПОРАЗКА!";
            titleText.fontSize = 120;
            titleText.alignment = TextAlignmentOptions.Center;
            titleText.color = Color.red;

            RectTransform titleRt = titleTextObj.GetComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0.5f, 0.5f);
            titleRt.anchorMax = new Vector2(0.5f, 0.5f);
            titleRt.pivot = new Vector2(0.5f, 0.5f);
            titleRt.anchoredPosition = new Vector2(0, 150);
            titleRt.sizeDelta = new Vector2(1000, 200);

            // === DIFFICULTY TEXT ===
            GameObject difficultyTextObj = new GameObject("DifficultyText");
            difficultyTextObj.transform.SetParent(panelObj.transform, false);

            TextMeshProUGUI difficultyText = difficultyTextObj.AddComponent<TextMeshProUGUI>();
            difficultyText.text = "СКЛАДНІСТЬ: НОРМАЛЬНО";
            difficultyText.fontSize = 60;
            difficultyText.alignment = TextAlignmentOptions.Center;
            difficultyText.color = new Color(1, 1, 0.8f);

            RectTransform difficultyRt = difficultyTextObj.GetComponent<RectTransform>();
            difficultyRt.anchorMin = new Vector2(0.5f, 0.5f);
            difficultyRt.anchorMax = new Vector2(0.5f, 0.5f);
            difficultyRt.pivot = new Vector2(0.5f, 0.5f);
            difficultyRt.anchoredPosition = new Vector2(0, 30);
            difficultyRt.sizeDelta = new Vector2(800, 100);

            // === BUTTONS CONTAINER ===
            GameObject buttonsContainer = new GameObject("ButtonsContainer");
            buttonsContainer.transform.SetParent(panelObj.transform, false);

            RectTransform containerRt = buttonsContainer.GetComponent<RectTransform>();
            if (containerRt == null)
                containerRt = buttonsContainer.AddComponent<RectTransform>();

            containerRt.anchorMin = new Vector2(0.5f, 0.5f);
            containerRt.anchorMax = new Vector2(0.5f, 0.5f);
            containerRt.pivot = new Vector2(0.5f, 0.5f);
            containerRt.anchoredPosition = new Vector2(0, -120);
            containerRt.sizeDelta = new Vector2(500, 120);

            // === RESTART BUTTON ===
            GameObject restartButtonObj = new GameObject("RestartButton");
            restartButtonObj.transform.SetParent(buttonsContainer.transform, false);

            Image restartImage = restartButtonObj.AddComponent<Image>();
            restartImage.color = new Color(0.2f, 0.5f, 0.6f, 0.9f);

            Button restartButton = restartButtonObj.AddComponent<Button>();
            restartButton.interactable = true;

            RectTransform restartRt = restartButtonObj.GetComponent<RectTransform>();
            restartRt.anchorMin = new Vector2(0, 0.5f);
            restartRt.anchorMax = new Vector2(0, 0.5f);
            restartRt.pivot = new Vector2(0, 0.5f);
            restartRt.anchoredPosition = new Vector2(20, 0);
            restartRt.sizeDelta = new Vector2(200, 80);

            // Add Restart button text
            GameObject restartTextObj = new GameObject("Text");
            restartTextObj.transform.SetParent(restartButtonObj.transform, false);

            TextMeshProUGUI restartText = restartTextObj.AddComponent<TextMeshProUGUI>();
            restartText.text = "RESTART";
            restartText.fontSize = 40;
            restartText.alignment = TextAlignmentOptions.Center;
            restartText.color = Color.white;

            RectTransform restartTextRt = restartTextObj.GetComponent<RectTransform>();
            restartTextRt.anchorMin = Vector2.zero;
            restartTextRt.anchorMax = Vector2.one;
            restartTextRt.offsetMin = Vector2.zero;
            restartTextRt.offsetMax = Vector2.zero;

            // === LOBBY BUTTON ===
            GameObject lobbyButtonObj = new GameObject("LobbyButton");
            lobbyButtonObj.transform.SetParent(buttonsContainer.transform, false);

            Image lobbyImage = lobbyButtonObj.AddComponent<Image>();
            lobbyImage.color = new Color(0.2f, 0.5f, 0.6f, 0.9f);

            Button lobbyButton = lobbyButtonObj.AddComponent<Button>();
            lobbyButton.interactable = true;

            RectTransform lobbyRt = lobbyButtonObj.GetComponent<RectTransform>();
            lobbyRt.anchorMin = new Vector2(1, 0.5f);
            lobbyRt.anchorMax = new Vector2(1, 0.5f);
            lobbyRt.pivot = new Vector2(1, 0.5f);
            lobbyRt.anchoredPosition = new Vector2(-20, 0);
            lobbyRt.sizeDelta = new Vector2(200, 80);

            // Add Lobby button text
            GameObject lobbyTextObj = new GameObject("Text");
            lobbyTextObj.transform.SetParent(lobbyButtonObj.transform, false);

            TextMeshProUGUI lobbyText = lobbyTextObj.AddComponent<TextMeshProUGUI>();
            lobbyText.text = "LOBBY";
            lobbyText.fontSize = 40;
            lobbyText.alignment = TextAlignmentOptions.Center;
            lobbyText.color = Color.white;

            RectTransform lobbyTextRt = lobbyTextObj.GetComponent<RectTransform>();
            lobbyTextRt.anchorMin = Vector2.zero;
            lobbyTextRt.anchorMax = Vector2.one;
            lobbyTextRt.offsetMin = Vector2.zero;
            lobbyTextRt.offsetMax = Vector2.zero;

            panelObj.SetActive(false);
            Debug.Log("[Scene Setup] GameOverPanel created with new structure");
        }
        else
        {
            panelObj = panelTransform.gameObject;
        }

        // Create or find PortalPanel (win condition)
        Transform portalTransform = canvasObj.transform.Find("PortalPanel");
        GameObject portalPanelObj;
        if (portalTransform == null)
        {
            portalPanelObj = new GameObject("PortalPanel");
            portalPanelObj.transform.SetParent(canvasObj.transform, false);

            Image portalImage = portalPanelObj.AddComponent<Image>();
            portalImage.color = new Color(0, 0, 0, 0.8f);

            RectTransform portalRt = portalPanelObj.GetComponent<RectTransform>();
            portalRt.anchorMin = Vector2.zero;
            portalRt.anchorMax = Vector2.one;
            portalRt.offsetMin = Vector2.zero;
            portalRt.offsetMax = Vector2.zero;

            // === VICTORY TITLE TEXT ===
            GameObject victoryTitleObj = new GameObject("TitleText");
            victoryTitleObj.transform.SetParent(portalPanelObj.transform, false);

            TextMeshProUGUI victoryTitle = victoryTitleObj.AddComponent<TextMeshProUGUI>();
            victoryTitle.text = "ПЕРЕМОГА!";
            victoryTitle.fontSize = 120;
            victoryTitle.alignment = TextAlignmentOptions.Center;
            victoryTitle.color = new Color(1, 0.843f, 0);

            RectTransform victoryTitleRt = victoryTitleObj.GetComponent<RectTransform>();
            victoryTitleRt.anchorMin = new Vector2(0.5f, 0.5f);
            victoryTitleRt.anchorMax = new Vector2(0.5f, 0.5f);
            victoryTitleRt.pivot = new Vector2(0.5f, 0.5f);
            victoryTitleRt.anchoredPosition = new Vector2(0, 150);
            victoryTitleRt.sizeDelta = new Vector2(1000, 200);

            // === VICTORY MESSAGE TEXT ===
            GameObject messageObj = new GameObject("MessageText");
            messageObj.transform.SetParent(portalPanelObj.transform, false);

            TextMeshProUGUI messageText = messageObj.AddComponent<TextMeshProUGUI>();
            messageText.text = "Портал відкрито! Знайдіте його!";
            messageText.fontSize = 50;
            messageText.alignment = TextAlignmentOptions.Center;
            messageText.color = new Color(0, 1, 1); // Cyan

            RectTransform messageRt = messageObj.GetComponent<RectTransform>();
            messageRt.anchorMin = new Vector2(0.5f, 0.5f);
            messageRt.anchorMax = new Vector2(0.5f, 0.5f);
            messageRt.pivot = new Vector2(0.5f, 0.5f);
            messageRt.anchoredPosition = new Vector2(0, 80);
            messageRt.sizeDelta = new Vector2(800, 80);

            // === DIFFICULTY TEXT ===
            GameObject victoryDifficultyObj = new GameObject("DifficultyText");
            victoryDifficultyObj.transform.SetParent(portalPanelObj.transform, false);

            TextMeshProUGUI victoryDifficulty = victoryDifficultyObj.AddComponent<TextMeshProUGUI>();
            victoryDifficulty.text = "СКЛАДНІСТЬ: НОРМАЛЬНО";
            victoryDifficulty.fontSize = 60;
            victoryDifficulty.alignment = TextAlignmentOptions.Center;
            victoryDifficulty.color = new Color(1, 1, 0.8f);

            RectTransform victoryDifficultyRt = victoryDifficultyObj.GetComponent<RectTransform>();
            victoryDifficultyRt.anchorMin = new Vector2(0.5f, 0.5f);
            victoryDifficultyRt.anchorMax = new Vector2(0.5f, 0.5f);
            victoryDifficultyRt.pivot = new Vector2(0.5f, 0.5f);
            victoryDifficultyRt.anchoredPosition = new Vector2(0, -20);
            victoryDifficultyRt.sizeDelta = new Vector2(800, 100);

            // === VICTORY BUTTONS CONTAINER ===
            GameObject victoryButtonsContainer = new GameObject("ButtonsContainer");
            victoryButtonsContainer.transform.SetParent(portalPanelObj.transform, false);

            RectTransform victoryContainerRt = victoryButtonsContainer.GetComponent<RectTransform>();
            if (victoryContainerRt == null)
                victoryContainerRt = victoryButtonsContainer.AddComponent<RectTransform>();

            victoryContainerRt.anchorMin = new Vector2(0.5f, 0.5f);
            victoryContainerRt.anchorMax = new Vector2(0.5f, 0.5f);
            victoryContainerRt.pivot = new Vector2(0.5f, 0.5f);
            victoryContainerRt.anchoredPosition = new Vector2(0, -140);
            victoryContainerRt.sizeDelta = new Vector2(500, 120);

            // === RESTART BUTTON (Victory) ===
            GameObject victoryRestartButtonObj = new GameObject("RestartButton");
            victoryRestartButtonObj.transform.SetParent(victoryButtonsContainer.transform, false);

            Image victoryRestartImage = victoryRestartButtonObj.AddComponent<Image>();
            victoryRestartImage.color = new Color(0.2f, 0.5f, 0.6f, 0.9f);

            Button victoryRestartButton = victoryRestartButtonObj.AddComponent<Button>();
            victoryRestartButton.interactable = true;

            RectTransform victoryRestartRt = victoryRestartButtonObj.GetComponent<RectTransform>();
            victoryRestartRt.anchorMin = new Vector2(0, 0.5f);
            victoryRestartRt.anchorMax = new Vector2(0, 0.5f);
            victoryRestartRt.pivot = new Vector2(0, 0.5f);
            victoryRestartRt.anchoredPosition = new Vector2(20, 0);
            victoryRestartRt.sizeDelta = new Vector2(200, 80);

            // Add Restart button text (Victory)
            GameObject victoryRestartTextObj = new GameObject("Text");
            victoryRestartTextObj.transform.SetParent(victoryRestartButtonObj.transform, false);

            TextMeshProUGUI victoryRestartText = victoryRestartTextObj.AddComponent<TextMeshProUGUI>();
            victoryRestartText.text = "RESTART";
            victoryRestartText.fontSize = 40;
            victoryRestartText.alignment = TextAlignmentOptions.Center;
            victoryRestartText.color = Color.white;

            RectTransform victoryRestartTextRt = victoryRestartTextObj.GetComponent<RectTransform>();
            victoryRestartTextRt.anchorMin = Vector2.zero;
            victoryRestartTextRt.anchorMax = Vector2.one;
            victoryRestartTextRt.offsetMin = Vector2.zero;
            victoryRestartTextRt.offsetMax = Vector2.zero;

            // === LOBBY BUTTON (Victory) ===
            GameObject victoryLobbyButtonObj = new GameObject("LobbyButton");
            victoryLobbyButtonObj.transform.SetParent(victoryButtonsContainer.transform, false);

            Image victoryLobbyImage = victoryLobbyButtonObj.AddComponent<Image>();
            victoryLobbyImage.color = new Color(0.2f, 0.5f, 0.6f, 0.9f);

            Button victoryLobbyButton = victoryLobbyButtonObj.AddComponent<Button>();
            victoryLobbyButton.interactable = true;

            RectTransform victoryLobbyRt = victoryLobbyButtonObj.GetComponent<RectTransform>();
            victoryLobbyRt.anchorMin = new Vector2(1, 0.5f);
            victoryLobbyRt.anchorMax = new Vector2(1, 0.5f);
            victoryLobbyRt.pivot = new Vector2(1, 0.5f);
            victoryLobbyRt.anchoredPosition = new Vector2(-20, 0);
            victoryLobbyRt.sizeDelta = new Vector2(200, 80);

            // Add Lobby button text (Victory)
            GameObject victoryLobbyTextObj = new GameObject("Text");
            victoryLobbyTextObj.transform.SetParent(victoryLobbyButtonObj.transform, false);

            TextMeshProUGUI victoryLobbyText = victoryLobbyTextObj.AddComponent<TextMeshProUGUI>();
            victoryLobbyText.text = "LOBBY";
            victoryLobbyText.fontSize = 40;
            victoryLobbyText.alignment = TextAlignmentOptions.Center;
            victoryLobbyText.color = Color.white;

            RectTransform victoryLobbyTextRt = victoryLobbyTextObj.GetComponent<RectTransform>();
            victoryLobbyTextRt.anchorMin = Vector2.zero;
            victoryLobbyTextRt.anchorMax = Vector2.one;
            victoryLobbyTextRt.offsetMin = Vector2.zero;
            victoryLobbyTextRt.offsetMax = Vector2.zero;

            portalPanelObj.SetActive(false);
            Debug.Log("[Scene Setup] PortalPanel created with new structure");
        }
        else
        {
            portalPanelObj = portalTransform.gameObject;
        }

        // Create or find PortalMessageText (center of screen)
        Transform portalMessageTransform = canvasObj.transform.Find("PortalMessageText");
        GameObject portalMessageObj;
        if (portalMessageTransform == null)
        {
            portalMessageObj = new GameObject("PortalMessageText");
            portalMessageObj.transform.SetParent(canvasObj.transform, false);

            TextMeshProUGUI portalMessageText = portalMessageObj.AddComponent<TextMeshProUGUI>();
            portalMessageText.text = "Portal Opened! Exit to win!";
            portalMessageText.fontSize = 50;
            portalMessageText.alignment = TextAlignmentOptions.Center;
            portalMessageText.color = Color.cyan;

            RectTransform portalMessageRt = portalMessageObj.GetComponent<RectTransform>();
            portalMessageRt.anchorMin = new Vector2(0.5f, 0.5f);
            portalMessageRt.anchorMax = new Vector2(0.5f, 0.5f);
            portalMessageRt.pivot = new Vector2(0.5f, 0.5f);
            portalMessageRt.anchoredPosition = Vector2.zero;
            portalMessageRt.sizeDelta = new Vector2(800, 200);

            portalMessageObj.SetActive(false);
            Debug.Log("[Scene Setup] PortalMessageText created");
        }
        else
        {
            portalMessageObj = portalMessageTransform.gameObject;
        }

        // Create or find StaminaText (bottom-left)
        Transform staminaTextTransform = canvasObj.transform.Find("StaminaText");
        GameObject staminaTextObj;
        if (staminaTextTransform == null)
        {
            staminaTextObj = new GameObject("StaminaText");
            staminaTextObj.transform.SetParent(canvasObj.transform, false);

            TextMeshProUGUI staminaText = staminaTextObj.AddComponent<TextMeshProUGUI>();
            staminaText.text = "Stamina: 100%";
            staminaText.fontSize = 32;

            RectTransform staminaRt = staminaTextObj.GetComponent<RectTransform>();
            staminaRt.anchorMin = new Vector2(0, 0);
            staminaRt.anchorMax = new Vector2(0, 0);
            staminaRt.pivot = new Vector2(0, 0);
            staminaRt.anchoredPosition = new Vector2(20, 20);
            staminaRt.sizeDelta = new Vector2(300, 100);

            Debug.Log("[Scene Setup] StaminaText created");
        }
        else
        {
            staminaTextObj = staminaTextTransform.gameObject;
        }

        // Create or find WinPanel (victory screen)
        Transform winTransform = canvasObj.transform.Find("WinPanel");
        GameObject winPanelObj;
        if (winTransform == null)
        {
            winPanelObj = new GameObject("WinPanel");
            winPanelObj.transform.SetParent(canvasObj.transform, false);

            Image winImage = winPanelObj.AddComponent<Image>();
            winImage.color = new Color(0, 0, 0, 0.8f);

            RectTransform winRt = winPanelObj.GetComponent<RectTransform>();
            winRt.anchorMin = Vector2.zero;
            winRt.anchorMax = Vector2.one;
            winRt.offsetMin = Vector2.zero;
            winRt.offsetMax = Vector2.zero;

            GameObject winTextObj = new GameObject("WinText");
            winTextObj.transform.SetParent(winPanelObj.transform, false);

            TextMeshProUGUI winText = winTextObj.AddComponent<TextMeshProUGUI>();
            winText.text = "ПЕРЕМОГА!";
            winText.fontSize = 80;
            winText.alignment = TextAlignmentOptions.Center;
            winText.color = Color.green;

            RectTransform winTextRt = winTextObj.GetComponent<RectTransform>();
            winTextRt.anchorMin = Vector2.zero;
            winTextRt.anchorMax = Vector2.one;
            winTextRt.offsetMin = Vector2.zero;
            winTextRt.offsetMax = Vector2.zero;

            winPanelObj.SetActive(false);
            Debug.Log("[Scene Setup] WinPanel created");
        }
        else
        {
            winPanelObj = winTransform.gameObject;
        }

        Debug.Log("[Scene Setup] UI Canvas fully configured");
    }

    private static void CreateGameManager()
    {
        // Find or create GameManager object
        GameObject managerObj = GameObject.Find("GameManager");
        if (managerObj == null)
        {
            managerObj = new GameObject("GameManager");
            Debug.Log("[Scene Setup] GameManager GameObject created");
        }

        // Add GameManager component
        GameManager gameManager = managerObj.GetComponent<GameManager>();
        if (gameManager == null)
        {
            gameManager = managerObj.AddComponent<GameManager>();
            Debug.Log("[Scene Setup] GameManager component added");
        }

        // Find and assign UI references
        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (canvas != null)
        {
            TextMeshProUGUI crystalText = canvas.transform.Find("CrystalText")?.GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI timerText = canvas.transform.Find("TimerText")?.GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI staminaText = canvas.transform.Find("StaminaText")?.GetComponent<TextMeshProUGUI>();
            GameObject gameOverPanel = canvas.transform.Find("GameOverPanel")?.gameObject;
            GameObject portalPanel = canvas.transform.Find("PortalPanel")?.gameObject;
            TextMeshProUGUI portalMessageText = canvas.transform.Find("PortalMessageText")?.GetComponent<TextMeshProUGUI>();

            // Use reflection to assign private fields
            System.Reflection.FieldInfo[] fields = typeof(GameManager).GetFields(
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            foreach (var field in fields)
            {
                if (field.Name == "crystalText" && crystalText != null)
                {
                    field.SetValue(gameManager, crystalText);
                    Debug.Log("[Scene Setup] CrystalText assigned to GameManager");
                }
                else if (field.Name == "timerText" && timerText != null)
                {
                    field.SetValue(gameManager, timerText);
                    Debug.Log("[Scene Setup] TimerText assigned to GameManager");
                }
                else if (field.Name == "staminaText" && staminaText != null)
                {
                    field.SetValue(gameManager, staminaText);
                    Debug.Log("[Scene Setup] StaminaText assigned to GameManager");
                }
                else if (field.Name == "gameOverPanel" && gameOverPanel != null)
                {
                    field.SetValue(gameManager, gameOverPanel);
                    Debug.Log("[Scene Setup] GameOverPanel assigned to GameManager");
                }
                else if (field.Name == "portalPanel" && portalPanel != null)
                {
                    field.SetValue(gameManager, portalPanel);
                    Debug.Log("[Scene Setup] PortalPanel assigned to GameManager");
                }
                else if (field.Name == "portalMessageText" && portalMessageText != null)
                {
                    field.SetValue(gameManager, portalMessageText);
                    Debug.Log("[Scene Setup] PortalMessageText assigned to GameManager");
                }
                else if (field.Name == "portalPrefab")
                {
                    GameObject portalPrefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PortalPrefab.prefab");
                    if (portalPrefabAsset != null)
                    {
                        field.SetValue(gameManager, portalPrefabAsset);
                        Debug.Log("[Scene Setup] PortalPrefab assigned to GameManager");
                    }
                    else
                    {
                        Debug.LogWarning("[Scene Setup] PortalPrefab not found at Assets/Prefabs/PortalPrefab.prefab");
                    }
                }
                else if (field.Name == "winPanel")
                {
                    GameObject winPanelRef = canvas.transform.Find("WinPanel")?.gameObject;
                    if (winPanelRef != null)
                    {
                        field.SetValue(gameManager, winPanelRef);
                        Debug.Log("[Scene Setup] WinPanel assigned to GameManager");
                    }
                }
            }

            Transform panelTransform = canvas.transform.Find("GameOverPanel");
            if (panelTransform != null)
            {
                Button restartButton = panelTransform.Find("RestartButton")?.GetComponent<Button>();
                if (restartButton != null)
                {
                    restartButton.onClick.RemoveAllListeners();

                    restartButton.onClick.AddListener(gameManager.RestartGame);
                    Debug.Log("[Scene Setup] Restart button wired to GameManager.RestartGame()");
                }
                else
                {
                    Debug.LogWarning("[Scene Setup] RestartButton not found in GameOverPanel!");
                }
            }
            else
            {
                Debug.LogWarning("[Scene Setup] GameOverPanel not found!");
            }
        }
        else
        {
            Debug.LogWarning("[Scene Setup] Canvas not found! UI references not assigned.");
        }

        Debug.Log("[Scene Setup] GameManager fully configured");
    }

    private static void CreateAlien()
    {
        string alienPrefabPath = "Assets/Stocklancer/ArachnidAlienHead_Lite/Prefabs/SKM_ArachnidAlienHead_Lite.prefab";
        GameObject alienPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(alienPrefabPath);

        if (alienPrefab == null)
        {
            Debug.LogWarning("[Scene Setup] Alien prefab not found at: " + alienPrefabPath);
            return;
        }

        Vector3[] spawnPositions = {
        new Vector3(20f, 5f, 20f),
        new Vector3(-20f, 5f, 15f),
        new Vector3(10f, 5f, -25f)
    };

        foreach (Vector3 pos in spawnPositions)
        {
            GameObject alien = PrefabUtility.InstantiatePrefab(alienPrefab) as GameObject;
            if (alien == null) continue;

            alien.transform.position = pos;
            alien.transform.localScale = Vector3.one * 0.8f;

            Rigidbody rb = alien.GetComponent<Rigidbody>();
            if (rb == null) rb = alien.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            Collider col = alien.GetComponentInChildren<Collider>();

            if (col == null)
            {
                SphereCollider sphere = alien.AddComponent<SphereCollider>();
                sphere.radius = 0.8f;
                sphere.isTrigger = false;
            }

            AlienPatrol patrol = alien.GetComponent<AlienPatrol>();
            if (patrol == null)
                alien.AddComponent<AlienPatrol>();

            Debug.Log($"[Scene Setup] Alien spawned at {pos}");
        }

        Debug.Log("[Scene Setup] 3 aliens created with patrol behavior");
    }
}
