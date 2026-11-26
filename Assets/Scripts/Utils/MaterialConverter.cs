using UnityEngine;

/// <summary>
/// Converts Built-in materials to URP materials by reassigning shaders and properties
/// </summary>
public static class MaterialConverter
{
    /// <summary>
    /// Converts all materials on a renderer from Built-in to URP
    /// </summary>
    public static void ConvertRendererMaterials(Renderer renderer)
    {
        if (renderer == null) return;

        Material[] materials = renderer.sharedMaterials;
        for (int i = 0; i < materials.Length; i++)
        {
            materials[i] = ConvertMaterial(materials[i]);
        }
        renderer.sharedMaterials = materials;
    }

    /// <summary>
    /// Converts a single material from Built-in Standard to URP Lit shader
    /// </summary>
    public static Material ConvertMaterial(Material builtInMaterial)
    {
        if (builtInMaterial == null) return null;

        // Check if already using URP shader
        string currentShaderName = builtInMaterial.shader.name;
        if (currentShaderName.Contains("Universal") || currentShaderName.Contains("URP"))
        {
            Debug.Log($"[MaterialConverter] Material '{builtInMaterial.name}' already uses URP shader: {currentShaderName}");
            return builtInMaterial;
        }

        // Create new material with URP Lit shader
        Shader urpLitShader = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLitShader == null)
        {
            Debug.LogWarning($"[MaterialConverter] Could not find URP Lit shader for material '{builtInMaterial.name}'. Trying SimpleLit...");
            urpLitShader = Shader.Find("Universal Render Pipeline/Simple Lit");
        }

        if (urpLitShader == null)
        {
            Debug.LogError($"[MaterialConverter] Could not find any URP shader! Material '{builtInMaterial.name}' may render incorrectly.");
            return builtInMaterial;
        }

        Material urpMaterial = new Material(urpLitShader)
        {
            name = builtInMaterial.name
        };

        // Copy common properties from Built-in Standard to URP Lit
        try
        {
            // Albedo / Base Color
            if (builtInMaterial.HasProperty("_Color"))
            {
                urpMaterial.SetColor("_BaseColor", builtInMaterial.GetColor("_Color"));
            }

            // Main Texture / Base Map
            if (builtInMaterial.HasProperty("_MainTex"))
            {
                Texture mainTex = builtInMaterial.GetTexture("_MainTex");
                if (mainTex != null)
                {
                    urpMaterial.SetTexture("_BaseMap", mainTex);
                    // Also set the scale/offset
                    urpMaterial.SetTextureScale("_BaseMap", builtInMaterial.GetTextureScale("_MainTex"));
                    urpMaterial.SetTextureOffset("_BaseMap", builtInMaterial.GetTextureOffset("_MainTex"));
                }
            }

            // Normal Map
            if (builtInMaterial.HasProperty("_BumpMap"))
            {
                Texture normalMap = builtInMaterial.GetTexture("_BumpMap");
                if (normalMap != null)
                {
                    urpMaterial.SetTexture("_BumpMap", normalMap);
                }
            }

            // Metallic
            if (builtInMaterial.HasProperty("_Metallic"))
            {
                urpMaterial.SetFloat("_Metallic", builtInMaterial.GetFloat("_Metallic"));
            }

            // Smoothness / Glossiness
            if (builtInMaterial.HasProperty("_Glossiness"))
            {
                urpMaterial.SetFloat("_Smoothness", builtInMaterial.GetFloat("_Glossiness"));
            }

            // Emission
            if (builtInMaterial.HasProperty("_EmissionColor"))
            {
                Color emissionColor = builtInMaterial.GetColor("_EmissionColor");
                urpMaterial.SetColor("_EmissionColor", emissionColor);

                if (emissionColor != Color.black)
                {
                    // Enable emission if color is not black
                    urpMaterial.EnableKeyword("_EMISSION");
                }
            }

            // Cutoff for transparent materials
            if (builtInMaterial.HasProperty("_Cutoff"))
            {
                urpMaterial.SetFloat("_Cutoff", builtInMaterial.GetFloat("_Cutoff"));
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"[MaterialConverter] Error copying properties for '{builtInMaterial.name}': {ex.Message}");
        }

        Debug.Log($"[MaterialConverter] Converted '{builtInMaterial.name}' from '{currentShaderName}' to URP Lit");
        return urpMaterial;
    }

    /// <summary>
    /// Converts all materials on a GameObject and its children
    /// </summary>
    public static void ConvertAllMaterials(GameObject gameObject)
    {
        if (gameObject == null) return;

        Renderer[] renderers = gameObject.GetComponentsInChildren<Renderer>();
        Debug.Log($"[MaterialConverter] Converting {renderers.Length} renderers on {gameObject.name}");

        foreach (Renderer renderer in renderers)
        {
            ConvertRendererMaterials(renderer);
        }
    }
}
