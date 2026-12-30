using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

public static class LdoeNativeDroneAssetBuilder
{
    private const string ResRoot = "Assets/Resources/ArcDrones";
    private const string DroneDir = ResRoot + "/ArcDrone1";
    private const string CrabDir = ResRoot + "/ArcCrab1";
    private const string VfxDir = ResRoot + "/Vfx";
    private const string ArenaDir = ResRoot + "/Arena";
    private const string ModularKitDir = ResRoot + "/ModularKit";
    private const string ModularPrefabsDir = ModularKitDir + "/Prefabs";

    private const string LdoeFireSheetPath = "Assets/Content/Models/SFX/Fire/Mats/fire4.png";
    private const string LdoeSmokeSheetPath = "Assets/Content/Models/SFX/Fire/Mats/smoke1.png";
    private const string LdoeSparkTexPath = "Assets/Content/Models/SFX/Fire/Mats/spark1.jpg";
    private const string LdoeMuzzleFlashTexPath = "Assets/Content/Models/SFX/MuzzlFlash/Mats/MuzzleFlash1.png";
    private const string LdoeBulletTexPath = "Assets/Content/Models/SFX/MuzzlFlash/Mats/bullet.jpg";

    private const string LdoeAsphaltTexPath = "Assets/Texture2D/Factory_Asphalt_2_Diffuse.png";
    private const string LdoeConcreteFloorTexPath = "Assets/Texture2D/Factory_Concrete_Floor_Diffuse.png";
    private const string LdoeConcreteWallTexPath = "Assets/Content/Models/Cellars/InteriorDecor/mats/cellars_bunker_home_concrete_wall_tex.png";
    private const string LdoeAsphaltCrackTexPath = "Assets/Texture2D/Factory_Asphalt_Diffuse.png";

    [MenuItem("LDOE/ARC Drones/Build High-Detail AI3D Visual Prefabs")]
    public static void BuildNativeDronePrefabs()
    {
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        if (!Directory.Exists(VfxDir)) Directory.CreateDirectory(VfxDir);
        if (!Directory.Exists(ArenaDir)) Directory.CreateDirectory(ArenaDir);
        if (!Directory.Exists(ModularPrefabsDir)) Directory.CreateDirectory(ModularPrefabsDir);

        Material charredMat = BuildSolidMat($"{ResRoot}/ArcDebris_CharredInterior.mat", new Color(0.06f, 0.055f, 0.052f, 1f), 0.35f, 0.14f);
        charredMat.SetFloat("_Cull", 0f);
        EditorUtility.SetDirty(charredMat);

        BuildDroneVisualPrefab(charredMat);
        BuildCrabVisualPrefab(charredMat);
        BuildWreckFireVfxPrefab();
        BuildTurretFireVfxPrefabs();
        BuildIndustrialArenaPrefabs();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        Debug.Log("[LdoeNativeDroneAssetBuilder] Built ArcDrone1/ArcCrab1 intact, charred wreck, burning VFX, LDOE turret fire VFX, and industrial concrete arena prefabs.");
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

    private static void ConfigureTex(string path, TextureImporterType type, bool srgb, int maxSize, bool alphaIsTransparency = false, TextureWrapMode wrap = TextureWrapMode.Repeat)
    {
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp == null) return;
        imp.textureType = type;
        imp.sRGBTexture = srgb;
        imp.maxTextureSize = maxSize;
        imp.mipmapEnabled = true;
        imp.anisoLevel = 4;
        imp.alphaIsTransparency = alphaIsTransparency;
        imp.wrapMode = wrap;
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

    private static Color SampleBilinear(Color32[] px, int w, int h, float u, float v)
    {
        u = u - Mathf.Floor(u);
        v = v - Mathf.Floor(v);
        int x = Mathf.Clamp((int)(u * (w - 1)), 0, w - 1);
        int y = Mathf.Clamp((int)(v * (h - 1)), 0, h - 1);
        Color32 c = px[y * w + x];
        return new Color(c.r / 255f, c.g / 255f, c.b / 255f, c.a / 255f);
    }

    private static void SaveSobelNormalMap(Color32[] albedoPx, int w, int h, string outPath, float strength)
    {
        float[] lum = new float[w * h];
        for (int i = 0; i < lum.Length; i++)
            lum[i] = (albedoPx[i].r * 0.299f + albedoPx[i].g * 0.587f + albedoPx[i].b * 0.114f) / 255f;

        Color32[] nrm = new Color32[w * h];
        for (int y = 0; y < h; y++)
        {
            int ym = (y - 1 + h) % h;
            int yp = (y + 1) % h;
            for (int x = 0; x < w; x++)
            {
                int xm = (x - 1 + w) % w;
                int xp = (x + 1) % w;

                float tl = lum[yp * w + xm], t = lum[yp * w + x], tr = lum[yp * w + xp];
                float l = lum[y * w + xm], r = lum[y * w + xp];
                float bl = lum[ym * w + xm], b = lum[ym * w + x], br = lum[ym * w + xp];

                float dx = ((tr + 2f * r + br) - (tl + 2f * l + bl)) * strength;
                float dy = ((tl + 2f * t + tr) - (bl + 2f * b + br)) * strength;
                Vector3 n = new Vector3(-dx, -dy, 1f).normalized;

                nrm[y * w + x] = new Color32(
                    (byte)Mathf.Clamp(Mathf.RoundToInt((n.x * 0.5f + 0.5f) * 255f), 0, 255),
                    (byte)Mathf.Clamp(Mathf.RoundToInt((n.y * 0.5f + 0.5f) * 255f), 0, 255),
                    (byte)Mathf.Clamp(Mathf.RoundToInt((n.z * 0.5f + 0.5f) * 255f), 0, 255),
                    255);
            }
        }

        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false, true);
        tex.SetPixels32(nrm);
        tex.Apply();
        File.WriteAllBytes(outPath, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(outPath, ImportAssetOptions.ForceSynchronousImport);
        ConfigureTex(outPath, TextureImporterType.NormalMap, false, 1024);
    }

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

                if (extinguishCyan && b > r * 1.25f && g > r * 1.15f && (b + g) > 0.60f)
                {
                    r = 0.04f;
                    g = 0.045f;
                    b = 0.05f;
                }

                float wx = (Mathf.PerlinNoise(u * 5.5f + seed * 3.1f, v * 5.5f + seed * 1.7f) - 0.5f) * 0.24f;
                float wy = (Mathf.PerlinNoise(u * 5.5f + seed * 7.9f, v * 5.5f + seed * 4.3f) - 0.5f) * 0.24f;
                float nBig = FbmNoise((u + wx) * 4.8f, (v + wy) * 4.8f, seed);
                float nMed = FbmNoise(u * 13.0f, v * 13.0f, seed + 5.1f);
                float nFine = Mathf.PerlinNoise(u * 38f + seed * 3.3f, v * 38f + seed * 2.1f);
                float mask = nBig * 0.72f + nMed * 0.20f + nFine * 0.08f;

                float blackMask = SmoothEdge(threshold, threshold + 0.06f, mask);
                float singeMask = SmoothEdge(threshold - 0.07f, threshold + 0.015f, mask) * (1f - blackMask);

                r = Mathf.Lerp(r, r * 0.30f + 0.03f, singeMask);
                g = Mathf.Lerp(g, g * 0.20f + 0.015f, singeMask);
                b = Mathf.Lerp(b, b * 0.14f + 0.008f, singeMask);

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

    private static Material BuildTexturedLitMat(string matPath, string albP, string nrmP, Color tint, float metallic, float smooth, bool transparent = false, float bumpScale = 0.75f, Vector2 tiling = default)
    {
        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        Material m = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, matPath); }
        else m.shader = sh;

        var alb = AssetDatabase.LoadAssetAtPath<Texture2D>(albP);
        if (alb != null) m.SetTexture("_BaseMap", alb);
        if (!string.IsNullOrEmpty(nrmP))
        {
            var nrm = AssetDatabase.LoadAssetAtPath<Texture2D>(nrmP);
            if (nrm != null) { m.SetTexture("_BumpMap", nrm); m.EnableKeyword("_NORMALMAP"); m.SetFloat("_BumpScale", bumpScale); }
        }
        if (tiling.sqrMagnitude > 0.001f)
        {
            m.SetTextureScale("_BaseMap", tiling);
            m.SetTextureScale("_BumpMap", tiling);
        }

        m.SetColor("_BaseColor", tint);
        m.SetFloat("_Metallic", metallic);
        m.SetFloat("_Smoothness", smooth);
        m.SetFloat("_WorkflowMode", 1.0f);

        if (transparent)
        {
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = 2460;
        }
        else
        {
            m.SetFloat("_Surface", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.One);
            m.SetFloat("_DstBlend", (float)BlendMode.Zero);
            m.SetFloat("_ZWrite", 1f);
            m.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = 2000;
        }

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

        // Exact under-nose gun muzzle tip for LDOE turret fire VFX & tracer spawn
        var eye = new GameObject("EyeGimbal");
        eye.transform.SetParent(hullPivot.transform, false);
        eye.transform.localPosition = new Vector3(0f, -0.16f, 0.72f);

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

        Material fireMat = BuildParticleMat($"{VfxDir}/ArcWreck_FireMat.mat", LdoeFireSheetPath, additive: true, new Color(1.0f, 0.92f, 0.78f, 1f), 3001);
        Material smokeMat = BuildParticleMat($"{VfxDir}/ArcWreck_SmokeMat.mat", darkSmokePath, additive: false, new Color(0.20f, 0.19f, 0.18f, 0.88f), 3000);
        Material emberMat = BuildParticleMat($"{VfxDir}/ArcWreck_EmberMat.mat", LdoeSparkTexPath, additive: true, new Color(1.0f, 0.72f, 0.25f, 1f), 3002);
        Material scorchMat = BuildAlphaQuadMat($"{VfxDir}/ArcWreck_ScorchDecal.mat", scorchPath);

        GameObject root = new GameObject("ArcWreck_FireVfx");
        root.layer = 0;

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

    private static void BuildTurretFireVfxPrefabs()
    {
        Material muzzleMat = BuildParticleMat($"{VfxDir}/ArcTurret_MuzzleFlashMat.mat", LdoeMuzzleFlashTexPath, additive: true, new Color(1.0f, 0.88f, 0.56f, 1f), 3010);
        Material bulletMat = BuildParticleMat($"{VfxDir}/ArcTurret_BulletMat.mat", LdoeBulletTexPath, additive: true, new Color(1.0f, 0.82f, 0.40f, 1f), 3011);
        Material sparkMat = BuildParticleMat($"{VfxDir}/ArcTurret_SparkMat.mat", LdoeSparkTexPath, additive: true, new Color(1.0f, 0.78f, 0.30f, 1f), 3012);

        // 1. LDOE-style 3D crossed turret muzzle flash + ejected brass sparks + muzzle flash light
        GameObject mfRoot = new GameObject("ArcDrone1_TurretFireVfx");
        mfRoot.layer = 0;

        GameObject flashMesh = new GameObject("FlashQuads");
        flashMesh.layer = 0;
        flashMesh.transform.SetParent(mfRoot.transform, false);
        CreateVfxQuad(flashMesh.transform, "FlashH", new Vector3(0f, 0f, 0.32f), new Vector3(0f, 90f, 0f), new Vector3(0.75f, 0.48f, 1f), muzzleMat);
        CreateVfxQuad(flashMesh.transform, "FlashV", new Vector3(0f, 0f, 0.32f), new Vector3(90f, 90f, 0f), new Vector3(0.75f, 0.48f, 1f), muzzleMat);
        CreateVfxQuad(flashMesh.transform, "FlashFront", new Vector3(0f, 0f, 0.14f), Vector3.zero, new Vector3(0.54f, 0.54f, 1f), muzzleMat);

        var spGo = new GameObject("MuzzleSparks");
        spGo.layer = 0;
        spGo.transform.SetParent(mfRoot.transform, false);
        var ps = spGo.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = false;
        main.playOnAwake = false;
        main.duration = 0.25f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.14f, 0.32f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 5.5f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.11f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.92f, 0.55f, 1f), new Color(1f, 0.52f, 0.12f, 1f));
        main.gravityModifier = 0.75f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 32;
        var em = ps.emission;
        em.rateOverTime = 0f;
        em.SetBursts(new[] { new ParticleSystem.Burst(0f, 7) });
        var sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Cone;
        sh.angle = 26f;
        sh.radius = 0.04f;
        var ren = spGo.GetComponent<ParticleSystemRenderer>();
        ren.sharedMaterial = sparkMat;
        ren.renderMode = ParticleSystemRenderMode.Stretch;
        ren.velocityScale = 0.05f;
        ren.lengthScale = 1.6f;

        var lightGo = new GameObject("MuzzleLight");
        lightGo.layer = 0;
        lightGo.transform.SetParent(mfRoot.transform, false);
        lightGo.transform.localPosition = new Vector3(0f, 0f, 0.25f);
        var pl = lightGo.AddComponent<Light>();
        pl.type = LightType.Point;
        pl.color = new Color(1f, 0.68f, 0.24f, 1f);
        pl.range = 4.5f;
        pl.intensity = 3.2f;
        pl.shadows = LightShadows.None;
        lightGo.SetActive(false);
        flashMesh.SetActive(false);

        PrefabUtility.SaveAsPrefabAsset(mfRoot, $"{ResRoot}/ArcDrone1_TurretFireVfx.prefab");
        UnityEngine.Object.DestroyImmediate(mfRoot);

        // 2. High-speed fiery turret bullet tracer (tapered LDOE bullet streak)
        string tracerTexPath = $"{VfxDir}/ArcTurret_TracerStreak.png";
        {
            const int tw = 128, th = 32;
            Texture2D t = new Texture2D(tw, th, TextureFormat.RGBA32, false, false);
            Color32[] px = new Color32[tw * th];
            for (int y = 0; y < th; y++)
            {
                float ny = (y / (float)(th - 1)) * 2f - 1f;
                float ry = Mathf.Clamp01(1f - Mathf.Abs(ny));
                float coreY = Mathf.Pow(ry, 2.2f);
                for (int x = 0; x < tw; x++)
                {
                    float u = x / (float)(tw - 1); // 0 = tail, 1 = nose
                    float lenFade = SmoothEdge(0.0f, 0.72f, u) * (1f - SmoothEdge(0.86f, 1.0f, u));
                    float v = coreY * lenFade;
                    float hot = Mathf.Pow(ry, 4.5f) * SmoothEdge(0.45f, 0.90f, u) * (1f - SmoothEdge(0.90f, 1.0f, u));
                    byte r = (byte)Mathf.Clamp(Mathf.RoundToInt((v * 1.0f + hot * 0.4f) * 255f), 0, 255);
                    byte g = (byte)Mathf.Clamp(Mathf.RoundToInt((v * 0.62f + hot * 0.55f) * 255f), 0, 255);
                    byte b = (byte)Mathf.Clamp(Mathf.RoundToInt((v * 0.16f + hot * 0.50f) * 255f), 0, 255);
                    byte a = (byte)Mathf.Clamp(Mathf.RoundToInt(v * 255f), 0, 255);
                    px[y * tw + x] = new Color32(r, g, b, a);
                }
            }
            t.SetPixels32(px);
            t.Apply();
            File.WriteAllBytes(tracerTexPath, t.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(tracerTexPath, ImportAssetOptions.ForceSynchronousImport);
            ConfigureTex(tracerTexPath, TextureImporterType.Default, true, 128, alphaIsTransparency: true, wrap: TextureWrapMode.Clamp);
        }
        Material tracerMat = BuildParticleMat($"{VfxDir}/ArcTurret_BulletMat.mat", tracerTexPath, additive: true, new Color(1.0f, 0.92f, 0.62f, 1f), 3011);

        GameObject bRoot = new GameObject("ArcDrone1_TurretBullet");
        bRoot.layer = 0;
        CreateVfxQuad(bRoot.transform, "TracerH", Vector3.zero, new Vector3(0f, 90f, 0f), new Vector3(1.35f, 0.12f, 1f), tracerMat);
        CreateVfxQuad(bRoot.transform, "TracerV", Vector3.zero, new Vector3(90f, 90f, 0f), new Vector3(1.35f, 0.12f, 1f), tracerMat);
        PrefabUtility.SaveAsPrefabAsset(bRoot, $"{ResRoot}/ArcDrone1_TurretBullet.prefab");
        UnityEngine.Object.DestroyImmediate(bRoot);

        // 3. Concrete wall / target bullet impact sparks
        GameObject impRoot = new GameObject("ArcDrone1_WallImpactSparks");
        impRoot.layer = 0;
        var ips = impRoot.AddComponent<ParticleSystem>();
        var im = ips.main;
        im.loop = false;
        im.playOnAwake = true;
        im.duration = 0.35f;
        im.startLifetime = new ParticleSystem.MinMaxCurve(0.14f, 0.30f);
        im.startSpeed = new ParticleSystem.MinMaxCurve(2.2f, 6.0f);
        im.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.12f);
        im.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.92f, 0.55f, 1f), new Color(1f, 0.45f, 0.10f, 1f));
        im.gravityModifier = 0.9f;
        im.simulationSpace = ParticleSystemSimulationSpace.World;
        im.stopAction = ParticleSystemStopAction.Destroy;
        var iem = ips.emission;
        iem.rateOverTime = 0f;
        iem.SetBursts(new[] { new ParticleSystem.Burst(0f, 10) });
        var ish = ips.shape;
        ish.shapeType = ParticleSystemShapeType.Hemisphere;
        ish.radius = 0.06f;
        var iren = impRoot.GetComponent<ParticleSystemRenderer>();
        iren.sharedMaterial = sparkMat;
        iren.renderMode = ParticleSystemRenderMode.Stretch;
        iren.velocityScale = 0.04f;
        iren.lengthScale = 1.8f;
        PrefabUtility.SaveAsPrefabAsset(impRoot, $"{ResRoot}/ArcDrone1_WallImpactSparks.prefab");
        UnityEngine.Object.DestroyImmediate(impRoot);
    }

    private static void CreateVfxQuad(Transform parent, string name, Vector3 pos, Vector3 euler, Vector3 scale, Material mat)
    {
        var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        q.name = name;
        q.layer = 0;
        UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>());
        q.transform.SetParent(parent, false);
        q.transform.localPosition = pos;
        q.transform.localEulerAngles = euler;
        q.transform.localScale = scale;
        var mr = q.GetComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        mr.shadowCastingMode = ShadowCastingMode.Off;
        mr.receiveShadows = false;
    }

    private static void BuildIndustrialArenaPrefabs()
    {
        // 1. Bake 1K Industrial Courtyard Floor (cracked asphalt + poured concrete bay slabs + expansion joints + soft feathered edge!)
        string yardAlbPath = $"{ArenaDir}/IndustrialYard_Floor_1K.png";
        string yardNrmPath = $"{ArenaDir}/IndustrialYard_Floor_Normal_1K.png";
        {
            Texture2D tAsph = LoadReadablePng(LdoeAsphaltTexPath);
            Texture2D tConc = LoadReadablePng(LdoeConcreteFloorTexPath);
            Texture2D tCrack = LoadReadablePng(LdoeAsphaltCrackTexPath);
            Color32[] pAsph = tAsph != null ? tAsph.GetPixels32() : null;
            Color32[] pConc = tConc != null ? tConc.GetPixels32() : null;
            Color32[] pCrack = tCrack != null ? tCrack.GetPixels32() : null;

            const int sz = 1024;
            Color32[] outPx = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float v = (float)y / (sz - 1);
                for (int x = 0; x < sz; x++)
                {
                    float u = (float)x / (sz - 1);
                    Color asph = pAsph != null ? SampleBilinear(pAsph, tAsph.width, tAsph.height, u * 5f, v * 5f) : new Color(0.28f, 0.29f, 0.30f);
                    Color conc = pConc != null ? SampleBilinear(pConc, tConc.width, tConc.height, u * 6f, v * 6f) : new Color(0.45f, 0.44f, 0.42f);
                    Color crack = pCrack != null ? SampleBilinear(pCrack, tCrack.width, tCrack.height, (u * 0.55f) % 0.55f, v * 3f) : asph;

                    // Mix asphalt apron with large weathered concrete loading bays
                    float bayNoise = FbmNoise(u * 3.8f, v * 3.8f, 3.3f);
                    float inConcreteBay = SmoothEdge(0.18f, 0.22f, u) * (1f - SmoothEdge(0.78f, 0.82f, u)) *
                                          SmoothEdge(0.18f, 0.22f, v) * (1f - SmoothEdge(0.78f, 0.82f, v));
                    Color col = Color.Lerp(Color.Lerp(asph, crack, 0.45f), conc * 0.86f, inConcreteBay * 0.78f + SmoothEdge(0.48f, 0.62f, bayNoise) * 0.25f);

                    // Concrete slab expansion joints (subtle dark seams every 1/8th)
                    float gx = Mathf.Abs(Mathf.Repeat(u * 8f, 1f) - 0.5f);
                    float gy = Mathf.Abs(Mathf.Repeat(v * 8f, 1f) - 0.5f);
                    float seam = Mathf.Max(SmoothEdge(0.486f, 0.496f, gx), SmoothEdge(0.486f, 0.496f, gy)) * inConcreteBay;
                    col *= (1f - seam * 0.36f);

                    // Subtle weathered oil stains & grime
                    float oil = SmoothEdge(0.56f, 0.66f, FbmNoise(u * 9.2f, v * 9.2f, 8.7f));
                    col *= (1f - oil * 0.32f);

                    // Faded yellow industrial bay perimeter line inside the concrete apron
                    float onStripeX = (Mathf.Abs(u - 0.22f) < 0.007f || Mathf.Abs(u - 0.78f) < 0.007f) && (v > 0.22f && v < 0.78f) ? 1f : 0f;
                    float onStripeY = (Mathf.Abs(v - 0.22f) < 0.007f || Mathf.Abs(v - 0.78f) < 0.007f) && (u > 0.22f && u < 0.78f) ? 1f : 0f;
                    float stripe = Mathf.Max(onStripeX, onStripeY) * (1f - oil * 0.6f) * (0.55f + 0.45f * Mathf.PerlinNoise(u * 40f, v * 40f));
                    col = Color.Lerp(col, new Color(0.58f, 0.46f, 0.14f), stripe * 0.65f);

                    // Solid opaque concrete & asphalt industrial compound floor (standalone location, zero Base_01 grass!)
                    outPx[y * sz + x] = new Color32(
                        (byte)Mathf.Clamp(Mathf.RoundToInt(col.r * 255f), 0, 255),
                        (byte)Mathf.Clamp(Mathf.RoundToInt(col.g * 255f), 0, 255),
                        (byte)Mathf.Clamp(Mathf.RoundToInt(col.b * 255f), 0, 255),
                        255);
                }
            }

            Texture2D outTex = new Texture2D(sz, sz, TextureFormat.RGBA32, false, false);
            outTex.SetPixels32(outPx);
            outTex.Apply();
            File.WriteAllBytes(yardAlbPath, outTex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(outTex);
            AssetDatabase.ImportAsset(yardAlbPath, ImportAssetOptions.ForceSynchronousImport);
            ConfigureTex(yardAlbPath, TextureImporterType.Default, true, 1024, alphaIsTransparency: false, wrap: TextureWrapMode.Repeat);
            SaveSobelNormalMap(outPx, sz, sz, yardNrmPath, 2.2f);

            if (tAsph != null) UnityEngine.Object.DestroyImmediate(tAsph);
            if (tConc != null) UnityEngine.Object.DestroyImmediate(tConc);
            if (tCrack != null) UnityEngine.Object.DestroyImmediate(tCrack);
        }

        // 2. Bake 1K Weathered Industrial Concrete Wall Texture + Normal Map (vertical grime, formwork seams, tie-rod holes!)
        string wallAlbPath = $"{ArenaDir}/IndustrialConcrete_Wall_1K.png";
        string wallNrmPath = $"{ArenaDir}/IndustrialConcrete_Wall_Normal_1K.png";
        {
            Texture2D tWall = LoadReadablePng(LdoeConcreteWallTexPath);
            Texture2D tConc = LoadReadablePng(LdoeConcreteFloorTexPath);
            Color32[] pWall = tWall != null ? tWall.GetPixels32() : null;
            Color32[] pConc = tConc != null ? tConc.GetPixels32() : null;

            const int sz = 512;
            Color32[] outPx = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float v = (float)y / (sz - 1); // 0 = bottom, 1 = top
                for (int x = 0; x < sz; x++)
                {
                    float u = (float)x / (sz - 1);
                    Color cBase = pConc != null ? SampleBilinear(pConc, tConc.width, tConc.height, u * 2.5f, v * 2.0f) : new Color(0.50f, 0.49f, 0.46f);
                    Color cWall = pWall != null ? SampleBilinear(pWall, tWall.width, tWall.height, 0.22f + u * 0.72f, 0.14f + v * 0.65f) : cBase;
                    Color col = Color.Lerp(cBase, cWall, 0.55f);

                    // Ground dampness & mud splatter along bottom 22% + rain streaks down from top parapet
                    float grimeNoise = FbmNoise(u * 8f, v * 4f, 4.4f);
                    float bottomGrime = (1f - SmoothEdge(0.0f, 0.24f + grimeNoise * 0.10f, v));
                    float topStreak = SmoothEdge(0.76f - grimeNoise * 0.18f, 1.0f, v) * SmoothEdge(0.45f, 0.65f, Mathf.PerlinNoise(u * 26f, v * 2.5f));
                    col = Color.Lerp(col, col * new Color(0.45f, 0.43f, 0.38f), bottomGrime * 0.75f);
                    col *= (1f - topStreak * 0.28f);

                    // Concrete formwork panel grooves (horizontal & vertical seams)
                    float seamH = SmoothEdge(0.482f, 0.495f, Mathf.Abs(Mathf.Repeat(v * 3f, 1f) - 0.5f));
                    float seamV = SmoothEdge(0.486f, 0.496f, Mathf.Abs(Mathf.Repeat(u * 4f, 1f) - 0.5f));
                    float seam = Mathf.Max(seamH, seamV);
                    col *= (1f - seam * 0.32f);

                    // Formwork tie-rod bolt holes
                    float rx = Mathf.Repeat(u * 4f, 1f) - 0.5f;
                    float ry = Mathf.Repeat(v * 3f, 1f) - 0.5f;
                    float bolt = 1f - SmoothEdge(0.025f, 0.048f, Mathf.Sqrt(rx * rx + ry * ry));
                    col *= (1f - bolt * 0.55f);

                    // Subtle weathered industrial grey-olive tone matching LDOE lighting
                    col = new Color(col.r * 0.94f, col.g * 0.94f, col.b * 0.90f, 1f);
                    outPx[y * sz + x] = new Color32(
                        (byte)Mathf.Clamp(Mathf.RoundToInt(col.r * 255f), 0, 255),
                        (byte)Mathf.Clamp(Mathf.RoundToInt(col.g * 255f), 0, 255),
                        (byte)Mathf.Clamp(Mathf.RoundToInt(col.b * 255f), 0, 255),
                        255);
                }
            }

            Texture2D outTex = new Texture2D(sz, sz, TextureFormat.RGBA32, false, false);
            outTex.SetPixels32(outPx);
            outTex.Apply();
            File.WriteAllBytes(wallAlbPath, outTex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(outTex);
            AssetDatabase.ImportAsset(wallAlbPath, ImportAssetOptions.ForceSynchronousImport);
            ConfigureTex(wallAlbPath, TextureImporterType.Default, true, 512);
            SaveSobelNormalMap(outPx, sz, sz, wallNrmPath, 2.5f);

            if (tWall != null) UnityEngine.Object.DestroyImmediate(tWall);
            if (tConc != null) UnityEngine.Object.DestroyImmediate(tConc);
        }

        Material yardFloorMat = BuildTexturedLitMat($"{ArenaDir}/IndustrialYard_Floor.mat", yardAlbPath, yardNrmPath, new Color(0.86f, 0.87f, 0.84f, 1f), 0.04f, 0.16f, transparent: false, bumpScale: 0.75f);
        Material outerAsphaltMat = BuildTexturedLitMat($"{ArenaDir}/IndustrialYard_OuterAsphalt.mat", LdoeAsphaltTexPath, yardNrmPath, new Color(0.72f, 0.74f, 0.72f, 1f), 0.04f, 0.15f, transparent: false, bumpScale: 0.65f, tiling: new Vector2(14f, 14f));
        Material wallConcMat = BuildTexturedLitMat($"{ArenaDir}/IndustrialConcrete_Wall.mat", wallAlbPath, wallNrmPath, new Color(0.84f, 0.84f, 0.80f, 1f), 0.05f, 0.18f, transparent: false, bumpScale: 0.85f);
        Material interiorFloorMat = BuildTexturedLitMat($"{ArenaDir}/IndustrialConcrete_InteriorFloor.mat", LdoeConcreteFloorTexPath, wallNrmPath, new Color(0.68f, 0.69f, 0.66f, 1f), 0.06f, 0.22f, transparent: false, bumpScale: 0.45f, tiling: new Vector2(3f, 3f));
        Material roofMat = BuildTexturedLitMat($"{ArenaDir}/IndustrialConcrete_Roof.mat", LdoeAsphaltTexPath, wallNrmPath, new Color(0.54f, 0.55f, 0.53f, 1f), 0.08f, 0.18f, transparent: false, bumpScale: 0.65f, tiling: new Vector2(2f, 2f));
        Material steelMat = BuildSolidMat($"{ArenaDir}/IndustrialSteel_Rusted.mat", new Color(0.20f, 0.21f, 0.20f, 1f), 0.72f, 0.30f);
        Material hazardMat = BuildSolidMat($"{ArenaDir}/IndustrialHazard_Yellow.mat", new Color(0.66f, 0.50f, 0.14f, 1f), 0.10f, 0.22f);

        // 3. IndustrialYard_Ground.prefab (Full standalone 76m x 76m asphalt apron + 38m x 34m concrete slab compound + Ground collider + Perimeter walls!)
        {
            GameObject yard = new GameObject("IndustrialYard_Ground");
            yard.layer = 0;

            // Outer 76m x 76m seamless industrial cracked asphalt ground (no grass/void visible anywhere at max zoom)
            var outer = GameObject.CreatePrimitive(PrimitiveType.Quad);
            outer.name = "OuterAsphaltGround";
            outer.layer = 0;
            UnityEngine.Object.DestroyImmediate(outer.GetComponent<Collider>());
            outer.transform.SetParent(yard.transform, false);
            outer.transform.localPosition = new Vector3(0f, -0.01f, 0f);
            outer.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            outer.transform.localScale = new Vector3(76f, 76f, 1f);
            var omr = outer.GetComponent<MeshRenderer>();
            omr.sharedMaterial = outerAsphaltMat;
            omr.shadowCastingMode = ShadowCastingMode.Off;
            omr.receiveShadows = true;

            // Inner 36m x 32m weathered poured concrete slab compound with expansion joints & faded yellow bay lines
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = "YardSurface";
            q.layer = 0;
            UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>());
            q.transform.SetParent(yard.transform, false);
            q.transform.localPosition = new Vector3(0f, 0.005f, 0f);
            q.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            q.transform.localScale = new Vector3(36f, 32f, 1f);
            var mr = q.GetComponent<MeshRenderer>();
            mr.sharedMaterial = yardFloorMat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = true;

            // Solid Ground layer collider (Layer 14: Ground) so grounding/raycasts work identically to native LDOE locations
            int groundLayer = LayerMask.NameToLayer("Ground");
            if (groundLayer < 0) groundLayer = 14;
            var gColGo = new GameObject("GroundCollider");
            gColGo.layer = groundLayer;
            gColGo.transform.SetParent(yard.transform, false);
            gColGo.transform.localPosition = new Vector3(0f, -0.5f, 0f);
            var gBox = gColGo.AddComponent<BoxCollider>();
            gBox.size = new Vector3(80f, 1f, 80f);

            // Concrete compound perimeter boundary walls (36m x 32m enclosed industrial test facility!)
            Material matWalls = BuildModularSheetMat("KitSheet_Walls");
            Material matStruct = BuildModularSheetMat("KitSheet_Structure");
            Material matRoof = BuildModularSheetMat("KitSheet_RoofProps");
            Material matTact = BuildModularSheetMat("KitSheet_TacticalInterior");

            var modPrefabs = BuildModularKitPiecePrefabs(matWalls, matStruct, matRoof, matTact);

            const float PW = 36f, PD = 32f, PH = 3.8f, PT = 0.90f;
            if (modPrefabs.TryGetValue("Mod_BlastWall_Section", out GameObject perimWallPrefab) && perimWallPrefab != null)
            {
                // Tile real beveled modular T-wall barriers around the 36m x 32m compound perimeter!
                for (int i = 0; i < 6; i++)
                {
                    float px = -14.5f + i * 5.80f;
                    PlaceModularPiece(yard.transform, perimWallPrefab, $"Perim_N_{i}", new Vector3(px, 0f, PD * 0.5f), 0f);
                    PlaceModularPiece(yard.transform, perimWallPrefab, $"Perim_S_{i}", new Vector3(px, 0f, -PD * 0.5f), 180f);
                }
                for (int i = 0; i < 5; i++)
                {
                    float pz = -11.6f + i * 5.80f;
                    PlaceModularPiece(yard.transform, perimWallPrefab, $"Perim_W_{i}", new Vector3(-PW * 0.5f, 0f, pz), -90f);
                    PlaceModularPiece(yard.transform, perimWallPrefab, $"Perim_E_{i}", new Vector3(PW * 0.5f, 0f, pz), 90f);
                }
                AddLdoeObstacle(yard.transform, "PerimObs_N", new Vector3(0f, PH * 0.5f, PD * 0.5f), new Vector3(PW + PT, PH + 0.6f, PT));
                AddLdoeObstacle(yard.transform, "PerimObs_S", new Vector3(0f, PH * 0.5f, -PD * 0.5f), new Vector3(PW + PT, PH + 0.6f, PT));
                AddLdoeObstacle(yard.transform, "PerimObs_W", new Vector3(-PW * 0.5f, PH * 0.5f, 0f), new Vector3(PT, PH + 0.6f, PD));
                AddLdoeObstacle(yard.transform, "PerimObs_E", new Vector3(PW * 0.5f, PH * 0.5f, 0f), new Vector3(PT, PH + 0.6f, PD));
            }
            else
            {
                CreateWallSegment(yard.transform, "Perimeter_North", new Vector3(0f, PH * 0.5f, PD * 0.5f), new Vector3(PW + PT, PH, PT), wallConcMat, steelMat, hazardMat);
                CreateWallSegment(yard.transform, "Perimeter_South", new Vector3(0f, PH * 0.5f, -PD * 0.5f), new Vector3(PW + PT, PH, PT), wallConcMat, steelMat, hazardMat);
                CreateWallSegment(yard.transform, "Perimeter_West", new Vector3(-PW * 0.5f, PH * 0.5f, 0f), new Vector3(PT, PH, PD), wallConcMat, steelMat, hazardMat);
                CreateWallSegment(yard.transform, "Perimeter_East", new Vector3(PW * 0.5f, PH * 0.5f, 0f), new Vector3(PT, PH, PD), wallConcMat, steelMat, hazardMat);
            }

            PrefabUtility.SaveAsPrefabAsset(yard, $"{ArenaDir}/IndustrialYard_Ground.prefab");
            UnityEngine.Object.DestroyImmediate(yard);

            // 4. Prop_TallConcreteWall.prefab (Built from legal Blender modular precast T-wall barrier!)
            BuildModularTallBlastWallPrefab(modPrefabs);

            // 5. Prop_ConcreteBoxBuilding.prefab (4x3 = 9.6m x 7.2m fully modular industrial building with cutaway RoofGroup!)
            BuildModularIndustrialBuildingPrefab(modPrefabs);
        }
    }

    private static Material BuildModularSheetMat(string sheetName)
    {
        string albPath = $"{ModularKitDir}/{sheetName}_Albedo.png";
        string nrmPath = $"{ModularKitDir}/{sheetName}_Normal.png";
        string msPath = $"{ModularKitDir}/{sheetName}_MetallicSmoothness.png";
        string aoPath = $"{ModularKitDir}/{sheetName}_AO.png";
        string matPath = $"{ModularKitDir}/Mat_{sheetName}.mat";

        if (File.Exists(albPath)) ConfigureTex(albPath, TextureImporterType.Default, true, 2048, alphaIsTransparency: false, wrap: TextureWrapMode.Clamp);
        if (File.Exists(nrmPath)) ConfigureTex(nrmPath, TextureImporterType.NormalMap, false, 2048, alphaIsTransparency: false, wrap: TextureWrapMode.Clamp);
        if (File.Exists(msPath)) ConfigureTex(msPath, TextureImporterType.Default, false, 2048, alphaIsTransparency: false, wrap: TextureWrapMode.Clamp);
        if (File.Exists(aoPath)) ConfigureTex(aoPath, TextureImporterType.Default, false, 2048, alphaIsTransparency: false, wrap: TextureWrapMode.Clamp);

        Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material m = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, matPath); }
        else m.shader = sh;

        Texture2D alb = AssetDatabase.LoadAssetAtPath<Texture2D>(albPath);
        Texture2D nrm = AssetDatabase.LoadAssetAtPath<Texture2D>(nrmPath);
        Texture2D ms = AssetDatabase.LoadAssetAtPath<Texture2D>(msPath);
        Texture2D ao = AssetDatabase.LoadAssetAtPath<Texture2D>(aoPath);

        if (alb != null) { m.SetTexture("_BaseMap", alb); m.SetTexture("_MainTex", alb); }
        // Warm sunlit dusty-taupe tint calibrated to match LDOE Base_01 ground & lighting palette
        bool isRoofSheet = string.Equals(sheetName, "KitSheet_RoofProps", System.StringComparison.OrdinalIgnoreCase);
        Color baseTint = isRoofSheet ? new Color(0.80f, 0.78f, 0.74f, 1f) : new Color(0.71f, 0.69f, 0.64f, 1f);
        m.SetColor("_BaseColor", baseTint);
        m.SetColor("_Color", baseTint);

        if (nrm != null)
        {
            m.SetTexture("_BumpMap", nrm);
            m.SetFloat("_BumpScale", 1.0f);
            m.EnableKeyword("_NORMALMAP");
        }
        if (ms != null)
        {
            m.SetTexture("_MetallicGlossMap", ms);
            m.SetFloat("_Metallic", 1.0f);
            m.SetFloat("_Smoothness", 1.0f);
            m.SetFloat("_SmoothnessTextureChannel", 0f);
            m.EnableKeyword("_METALLICSPECGLOSSMAP");
        }
        if (ao != null)
        {
            m.SetTexture("_OcclusionMap", ao);
            m.SetFloat("_OcclusionStrength", 0.88f);
            m.EnableKeyword("_OCCLUSIONMAP");
        }

        m.SetFloat("_Surface", 0f);
        m.SetFloat("_Cull", 2f);
        m.SetFloat("_EnvironmentReflections", 1f);
        m.SetFloat("_SpecularHighlights", 1f);
        EditorUtility.SetDirty(m);
        return m;
    }

    private static System.Collections.Generic.Dictionary<string, GameObject> BuildModularKitPiecePrefabs(
        Material matWalls, Material matStruct, Material matRoof, Material matTact)
    {
        var map = new System.Collections.Generic.Dictionary<string, GameObject>();
        (string name, Material mat)[] specs =
        {
            ("Mod_Wall_Solid", matWalls),
            ("Mod_Wall_Window", matWalls),
            ("Mod_Wall_DoorPortal", matWalls),
            ("Mod_Column_Corner", matStruct),
            ("Mod_Column_Mid", matStruct),
            ("Mod_Floor_Tile", matStruct),
            ("Mod_Roof_Parapet", matStruct),
            ("Mod_Roof_Panel", matRoof),
            ("Mod_Roof_Skylight", matRoof),
            ("Mod_Roof_HVAC", matRoof),
            ("Mod_Exterior_Ladder", matRoof),
            ("Mod_BlastWall_Section", matTact),
            ("Mod_Interior_Workbench", matTact),
        };

        for (int i = 0; i < specs.Length; i++)
        {
            string fbxPath = $"{ModularKitDir}/{specs[i].name}.fbx";
            if (!File.Exists(fbxPath))
            {
                Debug.LogWarning("[ModularKit] Missing FBX: " + fbxPath);
                continue;
            }
            ConfigureFbx(fbxPath);
            GameObject fbx = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            if (fbx == null) continue;

            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(fbx);
            PrefabUtility.UnpackPrefabInstance(inst, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            inst.name = specs[i].name;
            inst.layer = 0;
            foreach (Transform t in inst.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 0;
            ApplyMatRecursive(inst, specs[i].mat);

            if (specs[i].name == "Mod_Wall_DoorPortal")
            {
                var mf = inst.GetComponentInChildren<MeshFilter>(true);
                if (mf != null && mf.sharedMesh != null)
                {
                    Bounds b = mf.sharedMesh.bounds;
                    Debug.Log($"[ModularKit] Mod_Wall_DoorPortal bounds: min={b.min} max={b.max}");
                }
            }

            string prefabPath = $"{ModularPrefabsDir}/{specs[i].name}.prefab";
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(inst, prefabPath);
            UnityEngine.Object.DestroyImmediate(inst);
            map[specs[i].name] = saved;
        }
        return map;
    }

    private static GameObject PlaceModularPiece(Transform parent, GameObject piecePrefab, string name, Vector3 localPos, float yawDeg)
    {
        if (piecePrefab == null) return null;
        GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(piecePrefab);
        PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        go.name = name;
        go.layer = 0;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.Euler(0f, yawDeg, 0f);
        go.transform.localScale = Vector3.one;
        return go;
    }

    private static void BuildModularTallBlastWallPrefab(System.Collections.Generic.Dictionary<string, GameObject> kit)
    {
        GameObject wall = new GameObject("Prop_TallConcreteWall");
        wall.layer = 0;
        if (kit.TryGetValue("Mod_BlastWall_Section", out GameObject piece) && piece != null)
        {
            PlaceModularPiece(wall.transform, piece, "BlastWall_Mesh", Vector3.zero, 0f);
        }
        AddLdoeObstacle(wall.transform, "Obstacle", new Vector3(0f, 2.0f, 0f), new Vector3(5.96f, 4.2f, 1.04f));
        PrefabUtility.SaveAsPrefabAsset(wall, $"{ArenaDir}/Prop_TallConcreteWall.prefab");
        UnityEngine.Object.DestroyImmediate(wall);
    }

    private static void BuildModularIndustrialBuildingPrefab(System.Collections.Generic.Dictionary<string, GameObject> kit)
    {
        GameObject bldg = new GameObject("Prop_ConcreteBoxBuilding");
        bldg.layer = 0;

        // 4 x 3 Modular Grid (BAY = 2.40m => 9.60m wide X x 7.20m deep Z, H = 3.60m)
        const float BAY = 2.40f;
        const float H = 3.60f;
        const float T = 0.42f;
        const float HX = 4.80f;
        const float HZ = 3.60f;

        float[] bxList = { -3.60f, -1.20f, 1.20f, 3.60f };
        float[] bzList = { -2.40f, 0.00f, 2.40f };

        // Detect outward local Z axis of Mod_Wall_DoorPortal (canopy sticks out ~1.1m on outward face!)
        float outwardSign = 1f;
        if (kit.TryGetValue("Mod_Wall_DoorPortal", out GameObject dp) && dp != null)
        {
            var mf = dp.GetComponentInChildren<MeshFilter>(true);
            if (mf != null && mf.sharedMesh != null)
            {
                Bounds b = mf.sharedMesh.bounds;
                outwardSign = (Mathf.Abs(b.max.z) >= Mathf.Abs(b.min.z)) ? 1f : -1f;
            }
        }
        // If outward is +Z: North=0, South=180, East=+90, West=-90; if outward is -Z: North=180, South=0, East=-90, West=+90
        float yawNorth = outwardSign > 0f ? 0f : 180f;
        float yawSouth = outwardSign > 0f ? 180f : 0f;
        float yawEast = outwardSign > 0f ? 90f : -90f;
        float yawWest = outwardSign > 0f ? -90f : 90f;

        // 1. Modular Interior Tiled Concrete Floor (4 x 3 bays)
        var floorGroup = new GameObject("FloorGroup");
        floorGroup.layer = 0;
        floorGroup.transform.SetParent(bldg.transform, false);
        GameObject floorTile = kit.ContainsKey("Mod_Floor_Tile") ? kit["Mod_Floor_Tile"] : null;
        for (int ix = 0; ix < bxList.Length; ix++)
            for (int iz = 0; iz < bzList.Length; iz++)
                PlaceModularPiece(floorGroup.transform, floorTile, $"Floor_{ix}_{iz}", new Vector3(bxList[ix], 0f, bzList[iz]), 0f);

        // 2. Modular Perimeter Walls (South & East have wide walk-in DoorPortals with propped blast doors & canopies!)
        var wallsGroup = new GameObject("WallsGroup");
        wallsGroup.layer = 0;
        wallsGroup.transform.SetParent(bldg.transform, false);
        GameObject wSolid = kit.ContainsKey("Mod_Wall_Solid") ? kit["Mod_Wall_Solid"] : null;
        GameObject wWin = kit.ContainsKey("Mod_Wall_Window") ? kit["Mod_Wall_Window"] : null;
        GameObject wDoor = kit.ContainsKey("Mod_Wall_DoorPortal") ? kit["Mod_Wall_DoorPortal"] : null;

        // South facade (z = -3.60): [Window, DoorPortal (x=-1.20), Window, Solid]
        GameObject[] southBays = { wWin, wDoor, wWin, wSolid };
        for (int i = 0; i < 4; i++)
            PlaceModularPiece(wallsGroup.transform, southBays[i], $"Wall_South_{i}", new Vector3(bxList[i], 0f, -HZ), yawSouth);

        // North facade (z = +3.60): [Solid, Window, Window, Solid]
        GameObject[] northBays = { wSolid, wWin, wWin, wSolid };
        for (int i = 0; i < 4; i++)
            PlaceModularPiece(wallsGroup.transform, northBays[i], $"Wall_North_{i}", new Vector3(bxList[i], 0f, HZ), yawNorth);

        // East facade (x = +4.80): [Solid, DoorPortal (z=0.00), Window]
        GameObject[] eastBays = { wSolid, wDoor, wWin };
        for (int i = 0; i < 3; i++)
            PlaceModularPiece(wallsGroup.transform, eastBays[i], $"Wall_East_{i}", new Vector3(HX, 0f, bzList[i]), yawEast);

        // West facade (x = -4.80): [Window, Solid, Solid]
        GameObject[] westBays = { wWin, wSolid, wSolid };
        for (int i = 0; i < 3; i++)
            PlaceModularPiece(wallsGroup.transform, westBays[i], $"Wall_West_{i}", new Vector3(-HX, 0f, bzList[i]), yawWest);

        // 3. Structural Corner & Mid Pilaster Columns (seamlessly frame every 2.40m modular bay!)
        GameObject colCorner = kit.ContainsKey("Mod_Column_Corner") ? kit["Mod_Column_Corner"] : null;
        GameObject colMid = kit.ContainsKey("Mod_Column_Mid") ? kit["Mod_Column_Mid"] : null;
        Vector3[] cornerPos = {
            new Vector3(-HX, 0f, -HZ), new Vector3(HX, 0f, -HZ),
            new Vector3(-HX, 0f,  HZ), new Vector3(HX, 0f,  HZ)
        };
        for (int i = 0; i < cornerPos.Length; i++)
            PlaceModularPiece(wallsGroup.transform, colCorner, $"CornerCol_{i}", cornerPos[i], 0f);

        float[] midX = { -2.40f, 0.00f, 2.40f };
        for (int i = 0; i < midX.Length; i++)
        {
            PlaceModularPiece(wallsGroup.transform, colMid, $"MidCol_S_{i}", new Vector3(midX[i], 0f, -HZ), yawSouth);
            PlaceModularPiece(wallsGroup.transform, colMid, $"MidCol_N_{i}", new Vector3(midX[i], 0f, HZ), yawNorth);
        }
        float[] midZ = { -1.20f, 1.20f };
        for (int i = 0; i < midZ.Length; i++)
        {
            PlaceModularPiece(wallsGroup.transform, colMid, $"MidCol_E_{i}", new Vector3(HX, 0f, midZ[i]), yawEast);
            PlaceModularPiece(wallsGroup.transform, colMid, $"MidCol_W_{i}", new Vector3(-HX, 0f, midZ[i]), yawWest);
        }

        // Exterior Gooseneck Steel Access Ladder bolted flush against East wall South bay
        if (kit.TryGetValue("Mod_Exterior_Ladder", out GameObject ladderPrefab) && ladderPrefab != null)
            PlaceModularPiece(wallsGroup.transform, ladderPrefab, "ExteriorLadder", new Vector3(HX + T * 0.5f + 0.21f, 0f, -2.40f), yawEast);

        // 4. Modular Interior Industrial Workshop Equipment (NW corner, clean walking lanes around both doorways!)
        if (kit.TryGetValue("Mod_Interior_Workbench", out GameObject wbPrefab) && wbPrefab != null)
        {
            PlaceModularPiece(bldg.transform, wbPrefab, "Interior_Workbench", new Vector3(-2.60f, 0.06f, 2.45f), yawSouth);
            AddLdoeObstacle(bldg.transform, "Obstacle_InteriorWorkbench", new Vector3(-2.60f, 0.78f, 2.45f), new Vector3(2.22f, 1.55f, 1.26f));
        }

        // Subtle warm industrial interior ceiling lamp (illuminates shop floor when RoofGroup cuts away)
        var intLightGo = new GameObject("InteriorWorkLight");
        intLightGo.layer = 0;
        intLightGo.transform.SetParent(bldg.transform, false);
        intLightGo.transform.localPosition = new Vector3(0.0f, 3.05f, 0.2f);
        var il = intLightGo.AddComponent<Light>();
        il.type = LightType.Point;
        il.color = new Color(1.0f, 0.86f, 0.65f, 1f);
        il.intensity = 1.25f;
        il.range = 8.8f;
        il.shadows = LightShadows.None;

        // 5. Exact Layer 9: Obstacle + NavMeshObstacle Wall Colliders (both 2.04m doorways 100% open & walkable!)
        const float colH = H + 0.6f;
        const float colT = T + 0.16f;
        // North wall (solid continuous)
        AddLdoeObstacle(bldg.transform, "Obs_North", new Vector3(0f, colH * 0.5f, HZ), new Vector3(HX * 2f + colT, colH, colT));
        // West wall (solid continuous)
        AddLdoeObstacle(bldg.transform, "Obs_West", new Vector3(-HX, colH * 0.5f, 0f), new Vector3(colT, colH, HZ * 2f));
        // South wall (DoorPortal centered at x = -1.20f, clear opening [-2.22 .. -0.18])
        AddLdoeObstacle(bldg.transform, "Obs_SouthLeft", new Vector3(-3.60f, colH * 0.5f, -HZ), new Vector3(BAY + 0.22f, colH, colT));
        AddLdoeObstacle(bldg.transform, "Obs_SouthRight", new Vector3(2.40f, colH * 0.5f, -HZ), new Vector3(BAY * 2f + 0.22f, colH, colT));
        // East wall (DoorPortal centered at z = 0.00f, clear opening [-1.02 .. +1.02])
        AddLdoeObstacle(bldg.transform, "Obs_EastSouth", new Vector3(HX, colH * 0.5f, -2.40f), new Vector3(colT, colH, BAY + 0.22f));
        AddLdoeObstacle(bldg.transform, "Obs_EastNorth", new Vector3(HX, colH * 0.5f, 2.40f), new Vector3(colT, colH, BAY + 0.22f));

        // 6. Modular Cutaway RoofGroup (hides cleanly when player steps inside either doorway!)
        var roofGroup = new GameObject("RoofGroup");
        roofGroup.layer = 0;
        roofGroup.transform.SetParent(bldg.transform, false);

        GameObject rPanel = kit.ContainsKey("Mod_Roof_Panel") ? kit["Mod_Roof_Panel"] : null;
        GameObject rParapet = kit.ContainsKey("Mod_Roof_Parapet") ? kit["Mod_Roof_Parapet"] : null;
        GameObject rSkylight = kit.ContainsKey("Mod_Roof_Skylight") ? kit["Mod_Roof_Skylight"] : null;
        GameObject rHvac = kit.ContainsKey("Mod_Roof_HVAC") ? kit["Mod_Roof_HVAC"] : null;

        for (int ix = 0; ix < bxList.Length; ix++)
            for (int iz = 0; iz < bzList.Length; iz++)
                PlaceModularPiece(roofGroup.transform, rPanel, $"RoofPanel_{ix}_{iz}", new Vector3(bxList[ix], H, bzList[iz]), 0f);

        for (int i = 0; i < 4; i++)
        {
            PlaceModularPiece(roofGroup.transform, rParapet, $"Parapet_S_{i}", new Vector3(bxList[i], H, -HZ), yawSouth);
            PlaceModularPiece(roofGroup.transform, rParapet, $"Parapet_N_{i}", new Vector3(bxList[i], H, HZ), yawNorth);
        }
        for (int i = 0; i < 3; i++)
        {
            PlaceModularPiece(roofGroup.transform, rParapet, $"Parapet_E_{i}", new Vector3(HX, H, bzList[i]), yawEast);
            PlaceModularPiece(roofGroup.transform, rParapet, $"Parapet_W_{i}", new Vector3(-HX, H, bzList[i]), yawWest);
        }

        // Gable industrial skylight monitor (East-center) & HVAC chiller + duct + hatch (West-North, zero overlap!)
        PlaceModularPiece(roofGroup.transform, rSkylight, "Roof_Skylight", new Vector3(1.65f, H + 0.25f, 0.25f), 0f);
        PlaceModularPiece(roofGroup.transform, rHvac, "Roof_HVAC", new Vector3(-2.55f, H + 0.25f, 1.35f), 0f);

        PrefabUtility.SaveAsPrefabAsset(bldg, $"{ArenaDir}/Prop_ConcreteBoxBuilding.prefab");
        UnityEngine.Object.DestroyImmediate(bldg);
    }

    private static void CreateWallSegment(Transform parent, string name, Vector3 pos, Vector3 size, Material concMat, Material steelMat, Material hazardMat)
    {
        var seg = new GameObject(name);
        seg.layer = 0;
        seg.transform.SetParent(parent, false);
        seg.transform.localPosition = pos;

        CreatePropPart(seg.transform, "Slab", Vector3.zero, size, concMat);
        // Dark steel footing plinth along wall base
        CreatePropPart(seg.transform, "Plinth", new Vector3(0f, -size.y * 0.5f + 0.16f, 0f), new Vector3(size.x + 0.08f, 0.32f, size.z + 0.08f), steelMat);
        // Subtle hazard band near lower section
        CreatePropPart(seg.transform, "Trim", new Vector3(0f, -size.y * 0.5f + 0.44f, 0f), new Vector3(size.x + 0.04f, 0.09f, size.z + 0.04f), hazardMat);

        AddLdoeObstacle(seg.transform, "Obstacle", Vector3.zero, new Vector3(size.x + 0.14f, size.y + 0.6f, size.z + 0.14f));
    }

    private static GameObject CreatePropPart(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat, bool castShadow = true)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.layer = 0;
        UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;
        var mr = go.GetComponent<MeshRenderer>();
        if (mr != null)
        {
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = castShadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
            mr.receiveShadows = true;
        }
        return go;
    }

    private static void AddLdoeObstacle(Transform parent, string name, Vector3 localPos, Vector3 boxSize)
    {
        int obsLayer = LayerMask.NameToLayer("Obstacle");
        if (obsLayer < 0) obsLayer = 9;
        var go = new GameObject(name);
        go.layer = obsLayer;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;

        var box = go.AddComponent<BoxCollider>();
        box.size = boxSize;
        box.center = Vector3.zero;

        var nav = go.AddComponent<NavMeshObstacle>();
        nav.shape = NavMeshObstacleShape.Box;
        nav.size = boxSize;
        nav.carving = true;
        nav.carveOnlyStationary = true;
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
