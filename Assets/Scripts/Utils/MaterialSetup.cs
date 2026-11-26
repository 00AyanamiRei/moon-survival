using UnityEngine;

/// <summary>
/// Configuring game assets
/// Crystals, portals, characters - in beautiful colours from URP
/// </summary>
public class MaterialSetup
{
    /// <summary>
    /// Create a material for a crystal (bright and sparkling)
    /// </summary>
    public static Material CreateCrystalMaterial()
    {
        Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.name = "Crystal_Material";

        // Ruby colour (dark, deep red)
        material.color = new Color(0.85f, 0.05f, 0.25f, 1.0f); // Ruby Red

        // Glossy finish (glass)
        material.SetFloat("_Smoothness", 0.95f); // Very smooth
        material.SetFloat("_Metallic", 0.3f); // Slightly metallic (for the sheen)

        // Emission enhancement for self-luminescence (orange-red)
        material.SetColor("_EmissionColor", new Color(0.6f, 0.0f, 0.1f, 1.0f) * 0.6f);
        material.EnableKeyword("_EMISSION");

        Debug.Log("[MaterialSetup] Crystal material created - Ruby with glass effect");
        return material;
    }

    /// <summary>
    /// Create content for the portal (purple and blue)
    /// </summary>
    public static Material CreatePortalMaterial()
    {
        Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.name = "Portal_Material";

        material.color = new Color(0.5f, 0.0f, 1.0f, 0.7f); // Purple-Blue

        material.SetFloat("_Smoothness", 1.0f);
        material.SetFloat("_Metallic", 0.5f);

        material.SetColor("_EmissionColor", new Color(0.8f, 0.2f, 1.0f, 1.0f) * 1.2f);
        material.EnableKeyword("_EMISSION");

        Debug.Log("[MaterialSetup] Portal material created - Purple-Blue with glow");
        return material;
    }

    /// <summary>
    /// Create a background image (standard)
    /// </summary>
    public static Material CreateTerrainMaterial()
    {
        Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.name = "Ground_Material";

        // Brown, rocky ground
        material.color = new Color(0.6f, 0.5f, 0.4f, 1.0f); // Brown-gray

        // Matt finish (dot)
        material.SetFloat("_Smoothness", 0.3f);
        material.SetFloat("_Metallic", 0.0f);

        Debug.Log("[MaterialSetup] Terrain material created - Brown rocky");
        return material;
    }

    /// <summary>
    /// Apply the crystal material to the GameObject
    /// </summary>
    public static void ApplyCrystalMaterial(GameObject crystal)
    {
        if (crystal == null) return;

        Renderer renderer = crystal.GetComponent<Renderer>();
        if (renderer != null)
        {
            Material crystalMat = CreateCrystalMaterial();
            renderer.material = crystalMat;
        }
        else
        {
            Debug.LogWarning("[MaterialSetup] No Renderer found on crystal!");
        }
    }

    /// <summary>
    /// Apply the portal material to the GameObject
    /// </summary>
    public static void ApplyPortalMaterial(GameObject portal)
    {
        if (portal == null) return;

        Renderer renderer = portal.GetComponent<Renderer>();
        if (renderer != null)
        {
            Material portalMat = CreatePortalMaterial();
            renderer.material = portalMat;
        }
    }
}
