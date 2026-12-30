using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class LdoeNativeDroneAssetBuilder
{
    private const string ResRoot = "Assets/Resources/ArcDrones";
    private const string DroneDir = ResRoot + "/ArcDrone1";
    private const string CrabDir = ResRoot + "/ArcCrab1";
    private const string VfxDir = ResRoot + "/Vfx";

    private const string LdoeFireSheetPath = "Assets/Content/Models/SFX/Fire/Mats/fire4.png";
    private const string LdoeSmokeSheetPath = "Assets/Content/Models/SFX/Fire/Mats/smoke1.png";
    private const string LdoeSparkTexPath = "Assets/Content/Models/SFX/Fire/Mats/spark1.jpg";

    [MenuItem("LDOE/ARC Drones/Build High-Detail AI3D Visual Prefabs")]
    public static void BuildNativeDronePrefabs()
    {
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        if (!Directory.Exists(VfxDir)) Directory.CreateDirectory(VfxDir);

        Material charredMat = BuildSolidMat($"{ResRoot}/ArcDebris_CharredInterior.mat", new Color(0.06f, 0.055f, 0.052f, 1f), 0.35f, 0.14f);
        charredMat.SetFloat("_Cull", 0f);
        EditorUtility.SetDirty(charredMat);

        BuildDroneVisualPrefab(charredMat);
        BuildCrabVisualPrefab(charredMat);
        BuildWreckFireVfxPrefab();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        Debug.Log("[LdoeNativeDroneAssetBuilder] Built ArcDrone1/ArcCrab1 intact, charred fractured/wreck, and native-LDOE burning VFX prefabs.");
    }

    private static void BuildFracturedPrefab(
        string fbxPath,
        string prefabPath,
        Material debrisMat,
        Material wreckCharredMat,
        Material charredInteriorMat,
        string[] carcassPartNames)
    {
        if (!File.Exists(fbxPath)) return;
        ConfigureFbx(fbxPath);
        var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
        if (fbx == null) return;

        var inst = (GameObject)PrefabUtility.InstantiatePrefab(fbx);
        PrefabUtility.UnpackPrefabInstance(inst, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        inst.name = Path.GetFileNameWithoutExtension(prefabPath);

        foreach (var mr in inst.GetComponentsInChildren<MeshRenderer>(true))
        {
            bool isCarcass = false;
            if (carcassPartNames != null)
            {
                for (int k = 0; k < carcassPartNames.Length; k++)
                {
                    if (string.Equals(mr.gameObject.name, carcassPartNames[k], System.StringComparison.OrdinalIgnoreCase))
                    {
                        isCarcass = true;
                        break;
                    }
                }
            }

            var mf = mr.GetComponent<MeshFilter>();
            int subCount = (mf != null && mf.sharedMesh != null) ? mf.sharedMesh.subMeshCount : 1;
            var mats = new Material[Mathf.Max(1, subCount)];
            mats[0] = isCarcass ? wreckCharredMat : debrisMat;
            for (int i = 1; i < mats.Length; i++) mats[i] = charredInteriorMat;
            mr.sharedMaterials = mats;
            mr.shadowCastingMode = ShadowCastingMode.On;
            mr.receiveShadows = true;
        }
        foreach (var c in inst.GetComponentsInChildren<Collider>(true))
            UnityEngine.Object.DestroyImmediate(c);

        PrefabUtility.SaveAsPrefabAsset(inst, prefabPath);
        UnityEngine.Object.DestroyImmediate(inst);
    }

    private static void ConfigureTex(string path, TextureImporterType type, bool srgb, int maxSize, bool alphaIsTransparency = false)
    {
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp == null) return;
        imp.textureType = type;
        imp.sRGBTexture = srgb;
        imp.maxTextureSize = maxSize;
        imp.mipmapEnabled = true;
        imp.anisoLevel = 4;
        imp.alphaIsTransparency = alphaIsTransparency;
        var ios = imp.GetPlatformTextureSettings("iPhone");
        ios.overridden = true;
        ios.maxTextureSize = maxSize;
        ios.format = type == TextureImporterType.NormalMap ? TextureImporterFormat.ASTC_4x4 : TextureImporterFormat.ASTC_6x6;
        imp.SetPlatformTextureSettings(ios);
        imp.SaveAndReimport();
    }

    private static void ConfigureFbx(string path)
    {
        var imp = AssetImporter.GetAtPath(path) as ModelImporter;
        if (imp == null) return;
        imp.globalScale = 1.0f;
        imp.useFileScale = true;
        imp.importBlendShapes = false;
        imp.importCameras = false;
        imp.importLights = false;
        imp.importAnimation = false;
        imp.materialImportMode = ModelImporterMaterialImportMode.None;
        imp.meshCompression = ModelImporterMeshCompression.Medium;
        imp.SaveAndReimport();
    }

    private static Texture2D LoadReadablePng(string assetPath, bool linear = false)
    {
        if (string.IsNullOrEmpty(assetPath) || !File.Exists(assetPath)) return null;
        byte[] bytes = File.ReadAllBytes(assetPath);
        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false, linear);
        if (!tex.LoadImage(bytes, markNonReadable: false))
        {
            UnityEngine.Object.DestroyImmediate(tex);
            return null;
        }
        return tex;
    }

    private static float SmoothEdge(float edge0, float edge1, float x)
    {
        float t = Mathf.Clamp01((x - edge0) / Mathf.Max(1e-5f, edge1 - edge0));
        return t * t * (3f - 2f * t);
    }

    private static float FbmNoise(float x, float y, float seed)
    {
        float v = 0f;
        float amp = 0.52f;
        float freq = 1f;
        for (int o = 0; o < 4; o++)
        {
            v += Mathf.PerlinNoise(x * freq + seed * (o + 1) * 13.7f, y * freq + seed * (o + 2) * 7.3f) * amp;
            freq *= 2.15f;
            amp *= 0.48f;
        }
        return v;
    }

    /// <summary>
    /// Bakes organic blast-scorched / soot-blackened Albedo and roughened MetallicSmoothness PNGs
    /// directly from the intact 1K AI3D textures so damaged hulls and cut-off chunks visibly show
    /// real burnt-black patches alongside recognizable surviving weathered paint.
    /// </summary>
    private static void BakeCharredTextures(
        string srcAlbPath,
        string srcMsPath,
        string outAlbPath,
        string outMsPath,
        float charCoverage,
        float seed,
        bool extinguishCyan)
    {
        Texture2D readableAlb = LoadReadablePng(srcAlbPath, linear: false);
        if (readableAlb == null) return;
        int w = readableAlb.width;
        int h = readableAlb.height;
        Color32[] albPx = readableAlb.GetPixels32();

        Texture2D readableMs = !string.IsNullOrEmpty(srcMsPath) ? LoadReadablePng(srcMsPath, linear: true) : null;
        Color32[] msPx = readableMs != null ? readableMs.GetPixels32() : null;

        // Sharp, high-contrast organic burn patches: unburnt surviving paint stays crisp weathered LDOE olive-white,
        // while ~50% (wreck) / ~30% (debris) is painted unmistakable jet-black charred soot with singed brown rims!
        float threshold = Mathf.Lerp(0.58f, 0.44f, Mathf.Clamp01(charCoverage));

        for (int y = 0; y < h; y++)
        {
            float v = (float)y / h;
            for (int x = 0; x < w; x++)
            {
                float u = (float)x / w;
                int idx = y * w + x;
                Color32 c = albPx[idx];
                float r = c.r / 255f;
                float g = c.g / 255f;
                float b = c.b / 255f;

                // Extinguish bright glowing cyan power-cell areas on wrecked crab
                if (extinguishCyan && b > r * 1.25f && g > r * 1.15f && (b + g) > 0.60f)
                {
                    r = 0.04f;
                    g = 0.045f;
                    b = 0.05f;
                }

                // Multi-scale organic blast-scorch patches (domain-warped fBm for jagged realistic soot blotches)
                float wx = (Mathf.PerlinNoise(u * 5.5f + seed * 3.1f, v * 5.5f + seed * 1.7f) - 0.5f) * 0.24f;
                float wy = (Mathf.PerlinNoise(u * 5.5f + seed * 7.9f, v * 5.5f + seed * 4.3f) - 0.5f) * 0.24f;
                float nBig = FbmNoise((u + wx) * 4.8f, (v + wy) * 4.8f, seed);
                float nMed = FbmNoise(u * 13.0f, v * 13.0f, seed + 5.1f);
                float nFine = Mathf.PerlinNoise(u * 38f + seed * 3.3f, v * 38f + seed * 2.1f);
                float mask = nBig * 0.72f + nMed * 0.20f + nFine * 0.08f;

                // Crisp jet-black scorched patches + narrow warm singed rim, leaving unburnt areas clean & readable!
                float blackMask = SmoothEdge(threshold, threshold + 0.06f, mask);
                float singeMask = SmoothEdge(threshold - 0.07f, threshold + 0.015f, mask) * (1f - blackMask);

                // Warm burnt-umber singe halo at the border of each black patch
                r = Mathf.Lerp(r, r * 0.30f + 0.03f, singeMask);
                g = Mathf.Lerp(g, g * 0.20f + 0.015f, singeMask);
                b = Mathf.Lerp(b, b * 0.14f + 0.008f, singeMask);

                // Bold jet-black charred soot paint (#070606..#110F0E)
                float sootGrain = 0.022f + nFine * 0.028f;
                r = Mathf.Lerp(r, sootGrain, blackMask);
                g = Mathf.Lerp(g, sootGrain * 0.95f, blackMask);
                b = Mathf.Lerp(b, sootGrain * 0.90f, blackMask);

                albPx[idx] = new Color32(
                    (byte)Mathf.Clamp(Mathf.RoundToInt(r * 255f), 0, 255),
                    (byte)Mathf.Clamp(Mathf.RoundToInt(g * 255f), 0, 255),
                    (byte)Mathf.Clamp(Mathf.RoundToInt(b * 255f), 0, 255),
                    255);

                if (msPx != null && idx < msPx.Length)
                {
                    Color32 m = msPx[idx];
                    float matteMul = 1f - blackMask * 0.92f - singeMask * 0.50f;
                    m.r = (byte)Mathf.Clamp(Mathf.RoundToInt(m.r * (1f - blackMask * 0.80f)), 0, 255);
                    m.a = (byte)Mathf.Clamp(Mathf.RoundToInt(m.a * Mathf.Max(0.06f, matteMul)), 0, 255);
                    msPx[idx] = m;
                }
            }
        }

        Texture2D outAlb = new Texture2D(w, h, TextureFormat.RGBA32, false, false);
        outAlb.SetPixels32(albPx);
        outAlb.Apply();
        File.WriteAllBytes(outAlbPath, outAlb.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(outAlb);
        UnityEngine.Object.DestroyImmediate(readableAlb);

        if (msPx != null && !string.IsNullOrEmpty(outMsPath))
        {
            Texture2D outMs = new Texture2D(w, h, TextureFormat.RGBA32, false, true);
            outMs.SetPixels32(msPx);
            outMs.Apply();
            File.WriteAllBytes(outMsPath, outMs.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(outMs);
        }
        if (readableMs != null) UnityEngine.Object.DestroyImmediate(readableMs);

        AssetDatabase.ImportAsset(outAlbPath, ImportAssetOptions.ForceSynchronousImport);
        ConfigureTex(outAlbPath, TextureImporterType.Default, true, 1024);
        if (!string.IsNullOrEmpty(outMsPath) && File.Exists(outMsPath))
        {
            AssetDatabase.ImportAsset(outMsPath, ImportAssetOptions.ForceSynchronousImport);
            ConfigureTex(outMsPath, TextureImporterType.Default, false, 1024);
        }
    }

    private static Material BuildLdoeWeatheredPbrMat(
        string matPath,
        string albP,
        string nrmP,
        string msP,
        string aoP,
        bool doubleSided = false,
        float scorchMul = 1.0f,
        float smoothness = 0.34f)
    {
        ConfigureTex(albP, TextureImporterType.Default, true, 1024);
        ConfigureTex(nrmP, TextureImporterType.NormalMap, false, 1024);
        ConfigureTex(msP, TextureImporterType.Default, false, 1024);
        ConfigureTex(aoP, TextureImporterType.Default, false, 1024);

        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        Material m = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, matPath); }
        else m.shader = sh;

        var alb = AssetDatabase.LoadAssetAtPath<Texture2D>(albP);
        if (alb != null) m.SetTexture("_BaseMap", alb);
        var nrm = AssetDatabase.LoadAssetAtPath<Texture2D>(nrmP);
        if (nrm != null) { m.SetTexture("_BumpMap", nrm); m.EnableKeyword("_NORMALMAP"); }
        var ms = AssetDatabase.LoadAssetAtPath<Texture2D>(msP);
        if (ms != null) { m.SetTexture("_MetallicGlossMap", ms); m.EnableKeyword("_METALLICSPECGLOSSMAP"); }
        var ao = AssetDatabase.LoadAssetAtPath<Texture2D>(aoP);
        if (ao != null) { m.SetTexture("_OcclusionMap", ao); m.EnableKeyword("_OCCLUSIONMAP"); }

        // Weathered LDOE military olive-khaki tone (grounded, matte, zero sterile glare!)
        m.SetColor("_BaseColor", new Color(0.72f * scorchMul, 0.74f * scorchMul, 0.65f * scorchMul, 1f));
        m.SetFloat("_BumpScale", 0.58f);
        m.SetFloat("_Metallic", 1.0f);
        m.SetFloat("_Smoothness", smoothness);
        m.SetFloat("_OcclusionStrength", 0.75f);
        m.SetFloat("_WorkflowMode", 1.0f);
        m.SetFloat("_Cull", doubleSided ? 0f : 2f);
        if (doubleSided) m.doubleSidedGI = true;
        m.enableInstancing = true;
        EditorUtility.SetDirty(m);
        return m;
    }

    private static Material BuildSolidMat(string matPath, Color baseCol, float metallic, float smooth)
    {
        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        Material m = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, matPath); }
        else m.shader = sh;
        m.SetColor("_BaseColor", baseCol);
        m.SetFloat("_Metallic", metallic);
        m.SetFloat("_Smoothness", smooth);
        m.enableInstancing = true;
        EditorUtility.SetDirty(m);
        return m;
    }

    private static Material BuildRotorBlurMat(string matPath)
    {
        Shader sh = Shader.Find("Universal Render Pipeline/Unlit");
        Material m = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, matPath); }
        else m.shader = sh;
        m.SetFloat("_Surface", 1f);
        m.SetFloat("_Blend", 0f);
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_ZWrite", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = 3000;
        m.SetColor("_BaseColor", new Color(0.14f, 0.16f, 0.15f, 0.38f));
        EditorUtility.SetDirty(m);
        return m;
    }

    private static void BuildDroneVisualPrefab(Material charredMat)
    {
        string fbxPath = $"{DroneDir}/ArcDrone1_LOD0.fbx";
        if (!File.Exists(fbxPath)) return;
        ConfigureFbx(fbxPath);

        string texDir = $"{DroneDir}/Textures_1K";
        string srcAlb = $"{texDir}/ArcDrone1_Albedo_1K.png";
        string srcNrm = $"{texDir}/ArcDrone1_Normal_1K.png";
        string srcMs = $"{texDir}/ArcDrone1_MetallicSmoothness_1K.png";
        string srcAo = $"{texDir}/ArcDrone1_AO_1K.png";

        string wreckAlb = $"{texDir}/ArcDrone1_WreckCharred_Albedo_1K.png";
        string wreckMs = $"{texDir}/ArcDrone1_WreckCharred_MS_1K.png";
        string debrisAlb = $"{texDir}/ArcDrone1_DebrisCharred_Albedo_1K.png";

        BakeCharredTextures(srcAlb, srcMs, wreckAlb, wreckMs, charCoverage: 0.78f, seed: 1.7f, extinguishCyan: false);
        BakeCharredTextures(srcAlb, srcMs, debrisAlb, null, charCoverage: 0.42f, seed: 4.3f, extinguishCyan: false);

        Material hullMat = BuildLdoeWeatheredPbrMat($"{DroneDir}/ArcDrone1_LdoePBR.mat", srcAlb, srcNrm, srcMs, srcAo, doubleSided: false, scorchMul: 1.0f, smoothness: 0.34f);
        Material debrisMat = BuildLdoeWeatheredPbrMat($"{DroneDir}/ArcDrone1_DebrisPBR.mat", debrisAlb, srcNrm, srcMs, srcAo, doubleSided: true, scorchMul: 1.0f, smoothness: 0.28f);
        Material wreckMat = BuildLdoeWeatheredPbrMat($"{DroneDir}/ArcDrone1_WreckCharredPBR.mat", wreckAlb, srcNrm, wreckMs, srcAo, doubleSided: true, scorchMul: 1.0f, smoothness: 0.22f);
        Material rotorMat = BuildRotorBlurMat($"{DroneDir}/ArcDrone1_RotorBlur.mat");

        // CoreChassis + RotorTail form the gutted burning carcass; TopCeramicShell, NoseSensor, RotorLeft, RotorRight are cut off!
        BuildFracturedPrefab(
            $"{DroneDir}/ArcDrone1_Fractured.fbx",
            $"{ResRoot}/ArcDrone1_Fractured.prefab",
            debrisMat,
            wreckMat,
            charredMat,
            new[] { "Part_CoreChassis", "Part_RotorTail" });

        GameObject root = new GameObject("ArcDrone1_Visual");
        GameObject hullPivot = new GameObject("HullPivot");
        hullPivot.transform.SetParent(root.transform, false);
        hullPivot.transform.localPosition = new Vector3(0f, 1.75f, 0f);

        var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
        var meshInst = (GameObject)PrefabUtility.InstantiatePrefab(fbx);
        meshInst.name = "HullMesh";
        meshInst.transform.SetParent(hullPivot.transform, false);
        ApplyMatRecursive(meshInst, hullMat);

        // Exact 0.0mm aligned tri-rotor centers inside ArcDrone1 shrouded ducts
        Vector3[] rotorOffsets = {
            new Vector3( 0.573f, 0.121f,  0.231f),
            new Vector3(-0.562f, 0.116f,  0.235f),
            new Vector3(-0.004f, 0.133f, -0.568f)
        };
        for (int i = 0; i < 3; i++)
        {
            var disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            disc.name = "RotorDisc_" + i;
            UnityEngine.Object.DestroyImmediate(disc.GetComponent<Collider>());
            disc.transform.SetParent(hullPivot.transform, false);
            disc.transform.localPosition = rotorOffsets[i];
            disc.transform.localScale = new Vector3(0.36f, 0.008f, 0.36f);
            var mr = disc.GetComponent<MeshRenderer>();
            mr.sharedMaterial = rotorMat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
        }

        var eye = new GameObject("EyeGimbal");
        eye.transform.SetParent(hullPivot.transform, false);
        eye.transform.localPosition = new Vector3(0f, -0.05f, 0.65f);

        PrefabUtility.SaveAsPrefabAsset(root, $"{ResRoot}/ArcDrone1_Visual.prefab");
        UnityEngine.Object.DestroyImmediate(root);
    }

    private static void BuildCrabVisualPrefab(Material charredMat)
    {
        string fbxPath = $"{CrabDir}/ArcCrab1_LOD0.fbx";
        if (!File.Exists(fbxPath)) return;
        ConfigureFbx(fbxPath);
        ConfigureFbx($"{CrabDir}/CrabLeg_Coxa.fbx");
        ConfigureFbx($"{CrabDir}/CrabLeg_Femur.fbx");
        ConfigureFbx($"{CrabDir}/CrabLeg_Tibia.fbx");

        string texDir = $"{CrabDir}/Textures_1K";
        string srcAlb = $"{texDir}/ArcCrab1_Albedo_1K.png";
        string srcNrm = $"{texDir}/ArcCrab1_Normal_1K.png";
        string srcMs = $"{texDir}/ArcCrab1_MetallicSmoothness_1K.png";
        string srcAo = $"{texDir}/ArcCrab1_AO_1K.png";

        string wreckAlb = $"{texDir}/ArcCrab1_WreckCharred_Albedo_1K.png";
        string wreckMs = $"{texDir}/ArcCrab1_WreckCharred_MS_1K.png";
        string debrisAlb = $"{texDir}/ArcCrab1_DebrisCharred_Albedo_1K.png";

        BakeCharredTextures(srcAlb, srcMs, wreckAlb, wreckMs, charCoverage: 0.78f, seed: 2.9f, extinguishCyan: true);
        BakeCharredTextures(srcAlb, srcMs, debrisAlb, null, charCoverage: 0.44f, seed: 6.1f, extinguishCyan: true);

        Material chassisMat = BuildLdoeWeatheredPbrMat($"{CrabDir}/ArcCrab1_LdoePBR.mat", srcAlb, srcNrm, srcMs, srcAo, doubleSided: false, scorchMul: 1.0f, smoothness: 0.34f);
        Material crabDebrisMat = BuildLdoeWeatheredPbrMat($"{CrabDir}/ArcCrab1_DebrisPBR.mat", debrisAlb, srcNrm, srcMs, srcAo, doubleSided: true, scorchMul: 1.0f, smoothness: 0.28f);
        Material crabWreckMat = BuildLdoeWeatheredPbrMat($"{CrabDir}/ArcCrab1_WreckCharredPBR.mat", wreckAlb, srcNrm, wreckMs, srcAo, doubleSided: true, scorchMul: 1.0f, smoothness: 0.22f);

        // CoreFrame + NoseVisor stay as the gutted burning crab hull; TopArmor + CyanCore are cut off & blown away!
        BuildFracturedPrefab(
            $"{CrabDir}/ArcCrab1_Fractured.fbx",
            $"{ResRoot}/ArcCrab1_Fractured.prefab",
            crabDebrisMat,
            crabWreckMat,
            charredMat,
            new[] { "CrabPart_CoreFrame", "CrabPart_NoseVisor" });

        Material legSteelMat = BuildSolidMat($"{CrabDir}/ArcCrab1_LegSteel.mat", new Color(0.22f, 0.24f, 0.23f, 1f), 0.62f, 0.36f);
        Material legArmorMat = BuildSolidMat($"{CrabDir}/ArcCrab1_LegOliveArmor.mat", new Color(0.52f, 0.54f, 0.46f, 1f), 0.18f, 0.34f);
        BuildSolidMat($"{ResRoot}/ArcCrab1_LegCharred.mat", new Color(0.08f, 0.075f, 0.07f, 1f), 0.30f, 0.14f);

        GameObject root = new GameObject("ArcCrab1_Visual");
        GameObject chassisPivot = new GameObject("ChassisPivot");
        chassisPivot.transform.SetParent(root.transform, false);
        chassisPivot.transform.localPosition = new Vector3(0f, 0.56f, 0f);

        var fbxCarapace = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
        var carapaceInst = (GameObject)PrefabUtility.InstantiatePrefab(fbxCarapace);
        carapaceInst.name = "CarapaceMesh";
        carapaceInst.transform.SetParent(chassisPivot.transform, false);
        ApplyMatRecursive(carapaceInst, chassisMat);

        var fbxCoxa = AssetDatabase.LoadAssetAtPath<GameObject>($"{CrabDir}/CrabLeg_Coxa.fbx");
        var fbxFemur = AssetDatabase.LoadAssetAtPath<GameObject>($"{CrabDir}/CrabLeg_Femur.fbx");
        var fbxTibia = AssetDatabase.LoadAssetAtPath<GameObject>($"{CrabDir}/CrabLeg_Tibia.fbx");

        (string name, Vector3 hip)[] legSpecs = {
            ("Leg_FL", new Vector3(-0.34f, -0.04f,  0.28f)),
            ("Leg_FR", new Vector3( 0.34f, -0.04f,  0.28f)),
            ("Leg_RL", new Vector3(-0.34f, -0.04f, -0.28f)),
            ("Leg_RR", new Vector3( 0.34f, -0.04f, -0.28f)),
        };

        for (int i = 0; i < 4; i++)
        {
            var spec = legSpecs[i];
            var hip = new GameObject(spec.name + "_Hip");
            hip.transform.SetParent(chassisPivot.transform, false);
            hip.transform.localPosition = spec.hip;

            var coxaPivot = new GameObject(spec.name + "_CoxaPivot");
            coxaPivot.transform.SetParent(hip.transform, false);
            var coxaVis = (GameObject)PrefabUtility.InstantiatePrefab(fbxCoxa);
            coxaVis.name = "Mesh";
            coxaVis.transform.SetParent(coxaPivot.transform, false);
            ApplyMatRecursive(coxaVis, legSteelMat);

            var femurPivot = new GameObject(spec.name + "_FemurPivot");
            femurPivot.transform.SetParent(coxaPivot.transform, false);
            var femurVis = (GameObject)PrefabUtility.InstantiatePrefab(fbxFemur);
            femurVis.name = "Mesh";
            femurVis.transform.SetParent(femurPivot.transform, false);
            femurVis.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            ApplyMatRecursive(femurVis, legArmorMat);

            var tibiaPivot = new GameObject(spec.name + "_TibiaPivot");
            tibiaPivot.transform.SetParent(femurPivot.transform, false);
            tibiaPivot.transform.localPosition = new Vector3(0f, 0f, 0.55f);
            var tibiaVis = (GameObject)PrefabUtility.InstantiatePrefab(fbxTibia);
            tibiaVis.name = "Mesh";
            tibiaVis.transform.SetParent(tibiaPivot.transform, false);
            tibiaVis.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            ApplyMatRecursive(tibiaVis, legSteelMat);
        }

        PrefabUtility.SaveAsPrefabAsset(root, $"{ResRoot}/ArcCrab1_Visual.prefab");
        UnityEngine.Object.DestroyImmediate(root);
    }

    private static void BuildWreckFireVfxPrefab()
    {
        // 1. Bake alpha-channeled dark oil smoke sheet from native LDOE smoke1.png (3x2 flipbook)
        string darkSmokePath = $"{VfxDir}/ArcWreck_DarkSmokeSheet.png";
        Texture2D src = LoadReadablePng(LdoeSmokeSheetPath, linear: false);
        if (src != null)
        {
            int w = src.width, h = src.height;
            Color32[] px = src.GetPixels32();
            for (int i = 0; i < px.Length; i++)
            {
                float lum = (px[i].r * 0.30f + px[i].g * 0.59f + px[i].b * 0.11f) / 255f;
                float a = Mathf.Clamp01(Mathf.Pow(lum, 0.85f) * 1.18f);
                byte c = (byte)Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(26f, 52f, lum)), 0, 255);
                px[i] = new Color32(c, (byte)(c * 0.96f), (byte)(c * 0.92f), (byte)Mathf.RoundToInt(a * 255f));
            }
            Texture2D dst = new Texture2D(w, h, TextureFormat.RGBA32, false, false);
            dst.SetPixels32(px);
            dst.Apply();
            File.WriteAllBytes(darkSmokePath, dst.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(dst);
            UnityEngine.Object.DestroyImmediate(src);
            AssetDatabase.ImportAsset(darkSmokePath, ImportAssetOptions.ForceSynchronousImport);
            ConfigureTex(darkSmokePath, TextureImporterType.Default, true, 512, alphaIsTransparency: true);
        }

        // 2. Bake organic soot ground scorch decal (128x128)
        string scorchPath = $"{VfxDir}/ArcWreck_ScorchDecal.png";
        {
            const int s = 128;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false, false);
            Color32[] px = new Color32[s * s];
            for (int y = 0; y < s; y++)
            {
                float ny = (y / (float)(s - 1)) * 2f - 1f;
                for (int x = 0; x < s; x++)
                {
                    float nx = (x / (float)(s - 1)) * 2f - 1f;
                    float dist = Mathf.Sqrt(nx * nx + ny * ny);
                    float n = FbmNoise(nx * 2.4f + 4.1f, ny * 2.4f + 7.3f, 2.2f);
                    float edge = dist + (n - 0.5f) * 0.36f;
                    float a = Mathf.Clamp01(1f - SmoothEdge(0.18f, 0.92f, edge)) * 0.82f;
                    px[y * s + x] = new Color32(14, 12, 11, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            File.WriteAllBytes(scorchPath, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(scorchPath, ImportAssetOptions.ForceSynchronousImport);
            ConfigureTex(scorchPath, TextureImporterType.Default, true, 256, alphaIsTransparency: true);
        }

        // 3. Build URP Particles/Unlit materials using LDOE's authentic fire4, dark smoke & spark1
        Material fireMat = BuildParticleMat($"{VfxDir}/ArcWreck_FireMat.mat", LdoeFireSheetPath, additive: true, new Color(1.0f, 0.92f, 0.78f, 1f), 3001);
        Material smokeMat = BuildParticleMat($"{VfxDir}/ArcWreck_SmokeMat.mat", darkSmokePath, additive: false, new Color(0.20f, 0.19f, 0.18f, 0.88f), 3000);
        Material emberMat = BuildParticleMat($"{VfxDir}/ArcWreck_EmberMat.mat", LdoeSparkTexPath, additive: true, new Color(1.0f, 0.72f, 0.25f, 1f), 3002);
        Material scorchMat = BuildAlphaQuadMat($"{VfxDir}/ArcWreck_ScorchDecal.mat", scorchPath);

        // 4. Assemble ArcWreck_FireVfx.prefab (Layer 0 Default)
        GameObject root = new GameObject("ArcWreck_FireVfx");
        root.layer = 0;

        // 4a. Flames (4x4 animated LDOE fire4 flipbook pouring out of the gutted chassis cavity)
        var flamesGo = new GameObject("Flames");
        flamesGo.layer = 0;
        flamesGo.transform.SetParent(root.transform, false);
        flamesGo.transform.localPosition = new Vector3(0f, 0.10f, 0f);
        var psFire = flamesGo.AddComponent<ParticleSystem>();
        var mainF = psFire.main;
        mainF.loop = true;
        mainF.prewarm = true;
        mainF.duration = 2.0f;
        mainF.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.75f);
        mainF.startSpeed = new ParticleSystem.MinMaxCurve(0.35f, 0.72f);
        mainF.startSize = new ParticleSystem.MinMaxCurve(0.46f, 0.74f);
        mainF.startRotation = new ParticleSystem.MinMaxCurve(-0.35f, 0.35f);
        mainF.startColor = new ParticleSystem.MinMaxGradient(new Color(1.0f, 0.88f, 0.65f, 0.95f), new Color(1.0f, 0.56f, 0.16f, 0.95f));
        mainF.simulationSpace = ParticleSystemSimulationSpace.World;
        mainF.maxParticles = 40;
        var emF = psFire.emission;
        emF.rateOverTime = 16f;
        var shF = psFire.shape;
        shF.shapeType = ParticleSystemShapeType.Circle;
        shF.radius = 0.22f;
        shF.rotation = new Vector3(-90f, 0f, 0f);
        var colF = psFire.colorOverLifetime;
        colF.enabled = true;
        Gradient gF = new Gradient();
        gF.SetKeys(
            new[] { new GradientColorKey(new Color(1f, 0.95f, 0.72f), 0f), new GradientColorKey(new Color(1f, 0.52f, 0.12f), 0.45f), new GradientColorKey(new Color(0.75f, 0.16f, 0.03f), 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.14f), new GradientAlphaKey(0.85f, 0.65f), new GradientAlphaKey(0f, 1f) });
        colF.color = new ParticleSystem.MinMaxGradient(gF);
        var sizeF = psFire.sizeOverLifetime;
        sizeF.enabled = true;
        sizeF.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.75f, 1f, 0.25f));
        var sheetF = psFire.textureSheetAnimation;
        sheetF.enabled = true;
        sheetF.numTilesX = 4;
        sheetF.numTilesY = 4;
        sheetF.animation = ParticleSystemAnimationType.WholeSheet;
        sheetF.frameOverTime = new ParticleSystem.MinMaxCurve(0f, 1f);
        var renF = flamesGo.GetComponent<ParticleSystemRenderer>();
        renF.sharedMaterial = fireMat;
        renF.renderMode = ParticleSystemRenderMode.Billboard;

        // 4b. Dark Charcoal Oil Smoke Plume (3x2 animated LDOE smoke1 flipbook)
        var smokeGo = new GameObject("BlackSmoke");
        smokeGo.layer = 0;
        smokeGo.transform.SetParent(root.transform, false);
        smokeGo.transform.localPosition = new Vector3(0f, 0.24f, 0f);
        var psSmoke = smokeGo.AddComponent<ParticleSystem>();
        var mainS = psSmoke.main;
        mainS.loop = true;
        mainS.prewarm = true;
        mainS.duration = 3.0f;
        mainS.startLifetime = new ParticleSystem.MinMaxCurve(1.6f, 2.3f);
        mainS.startSpeed = new ParticleSystem.MinMaxCurve(0.55f, 0.92f);
        mainS.startSize = new ParticleSystem.MinMaxCurve(0.45f, 0.68f);
        mainS.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        mainS.startColor = new Color(0.14f, 0.13f, 0.12f, 0.85f);
        mainS.simulationSpace = ParticleSystemSimulationSpace.World;
        mainS.maxParticles = 32;
        var emS = psSmoke.emission;
        emS.rateOverTime = 8f;
        var shS = psSmoke.shape;
        shS.shapeType = ParticleSystemShapeType.Circle;
        shS.radius = 0.20f;
        shS.rotation = new Vector3(-90f, 0f, 0f);
        var velS = psSmoke.velocityOverLifetime;
        velS.enabled = true;
        velS.space = ParticleSystemSimulationSpace.World;
        velS.x = 0.28f;
        velS.z = 0.18f;
        var rotS = psSmoke.rotationOverLifetime;
        rotS.enabled = true;
        rotS.z = new ParticleSystem.MinMaxCurve(-0.45f, 0.45f);
        var colS = psSmoke.colorOverLifetime;
        colS.enabled = true;
        Gradient gS = new Gradient();
        gS.SetKeys(
            new[] { new GradientColorKey(new Color(0.12f, 0.11f, 0.10f), 0f), new GradientColorKey(new Color(0.22f, 0.21f, 0.20f), 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.76f, 0.18f), new GradientAlphaKey(0.52f, 0.65f), new GradientAlphaKey(0f, 1f) });
        colS.color = new ParticleSystem.MinMaxGradient(gS);
        var sizeS = psSmoke.sizeOverLifetime;
        sizeS.enabled = true;
        sizeS.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.7f, 1f, 2.35f));
        var sheetS = psSmoke.textureSheetAnimation;
        sheetS.enabled = true;
        sheetS.numTilesX = 3;
        sheetS.numTilesY = 2;
        sheetS.animation = ParticleSystemAnimationType.WholeSheet;
        sheetS.frameOverTime = new ParticleSystem.MinMaxCurve(0f, 1f);
        var renS = smokeGo.GetComponent<ParticleSystemRenderer>();
        renS.sharedMaterial = smokeMat;
        renS.renderMode = ParticleSystemRenderMode.Billboard;

        // 4c. Hot Rising Embers (native LDOE spark1)
        var embersGo = new GameObject("HotEmbers");
        embersGo.layer = 0;
        embersGo.transform.SetParent(root.transform, false);
        embersGo.transform.localPosition = new Vector3(0f, 0.14f, 0f);
        var psEmber = embersGo.AddComponent<ParticleSystem>();
        var mainE = psEmber.main;
        mainE.loop = true;
        mainE.prewarm = true;
        mainE.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.4f);
        mainE.startSpeed = new ParticleSystem.MinMaxCurve(0.75f, 1.45f);
        mainE.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.10f);
        mainE.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.85f, 0.35f, 1f), new Color(1f, 0.45f, 0.08f, 1f));
        mainE.simulationSpace = ParticleSystemSimulationSpace.World;
        mainE.maxParticles = 24;
        var emE = psEmber.emission;
        emE.rateOverTime = 9f;
        var shE = psEmber.shape;
        shE.shapeType = ParticleSystemShapeType.Cone;
        shE.angle = 24f;
        shE.radius = 0.18f;
        shE.rotation = new Vector3(-90f, 0f, 0f);
        var noiseE = psEmber.noise;
        noiseE.enabled = true;
        noiseE.strength = 0.35f;
        noiseE.frequency = 1.6f;
        var colE = psEmber.colorOverLifetime;
        colE.enabled = true;
        Gradient gE = new Gradient();
        gE.SetKeys(
            new[] { new GradientColorKey(new Color(1f, 0.9f, 0.45f), 0f), new GradientColorKey(new Color(1f, 0.35f, 0.05f), 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.9f, 0.65f), new GradientAlphaKey(0f, 1f) });
        colE.color = new ParticleSystem.MinMaxGradient(gE);
        var renE = embersGo.GetComponent<ParticleSystemRenderer>();
        renE.sharedMaterial = emberMat;
        renE.renderMode = ParticleSystemRenderMode.Billboard;

        // 4d. Subtle Flickering Warm Fire Light (no shadow cost)
        var lightGo = new GameObject("FireLight");
        lightGo.layer = 0;
        lightGo.transform.SetParent(root.transform, false);
        lightGo.transform.localPosition = new Vector3(0f, 0.45f, 0f);
        var pl = lightGo.AddComponent<Light>();
        pl.type = LightType.Point;
        pl.color = new Color(1.0f, 0.46f, 0.12f, 1f);
        pl.range = 3.2f;
        pl.intensity = 1.8f;
        pl.shadows = LightShadows.None;

        // 4e. Ground Soot Scorch Mark Quad
        var scorchGo = GameObject.CreatePrimitive(PrimitiveType.Quad);
        scorchGo.name = "ScorchGroundQuad";
        scorchGo.layer = 0;
        UnityEngine.Object.DestroyImmediate(scorchGo.GetComponent<Collider>());
        scorchGo.transform.SetParent(root.transform, false);
        scorchGo.transform.localPosition = new Vector3(0f, 0.025f, 0f);
        scorchGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        scorchGo.transform.localScale = new Vector3(1.85f, 1.85f, 1f);
        var smr = scorchGo.GetComponent<MeshRenderer>();
        smr.sharedMaterial = scorchMat;
        smr.shadowCastingMode = ShadowCastingMode.Off;
        smr.receiveShadows = true;

        PrefabUtility.SaveAsPrefabAsset(root, $"{ResRoot}/ArcWreck_FireVfx.prefab");
        UnityEngine.Object.DestroyImmediate(root);
    }

    private static Material BuildParticleMat(string matPath, string texPath, bool additive, Color tint, int queue)
    {
        Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Universal Render Pipeline/Unlit");
        Material m = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, matPath); }
        else m.shader = sh;

        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
        if (tex != null)
        {
            m.SetTexture("_BaseMap", tex);
            m.SetTexture("_MainTex", tex);
        }
        m.SetColor("_BaseColor", tint);
        m.SetColor("_Color", tint);
        m.SetFloat("_Surface", 1f);
        m.SetFloat("_Blend", additive ? 2f : 0f);
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_ZWrite", 0f);
        m.SetFloat("_Cull", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        if (additive) m.EnableKeyword("_ALPHAPREMULTIPLY_ON");
        else m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        m.renderQueue = queue;
        EditorUtility.SetDirty(m);
        return m;
    }

    private static Material BuildAlphaQuadMat(string matPath, string texPath)
    {
        Shader sh = Shader.Find("Universal Render Pipeline/Unlit");
        Material m = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, matPath); }
        else m.shader = sh;
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
        if (tex != null)
        {
            m.SetTexture("_BaseMap", tex);
            m.SetTexture("_MainTex", tex);
        }
        m.SetColor("_BaseColor", Color.white);
        m.SetFloat("_Surface", 1f);
        m.SetFloat("_Blend", 0f);
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_ZWrite", 0f);
        m.SetFloat("_Cull", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = 2990;
        EditorUtility.SetDirty(m);
        return m;
    }

    private static void ApplyMatRecursive(GameObject go, Material mat)
    {
        foreach (var r in go.GetComponentsInChildren<MeshRenderer>(true))
        {
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.On;
            r.receiveShadows = true;
        }
        foreach (var c in go.GetComponentsInChildren<Collider>(true))
            UnityEngine.Object.DestroyImmediate(c);
    }
}
