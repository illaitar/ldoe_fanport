using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class LdoeNativeDroneAssetBuilder
{
    private const string ResRoot = "Assets/Resources/ArcDrones";
    private const string DroneDir = ResRoot + "/ArcDrone1";
    private const string CrabDir = ResRoot + "/ArcCrab1";

    [MenuItem("LDOE/ARC Drones/Build High-Detail AI3D Visual Prefabs")]
    public static void BuildNativeDronePrefabs()
    {
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        Material charredMat = BuildSolidMat($"{ResRoot}/ArcDebris_CharredInterior.mat", new Color(0.09f, 0.085f, 0.08f, 1f), 0.55f, 0.28f);
        charredMat.SetFloat("_Cull", 0f);
        EditorUtility.SetDirty(charredMat);

        BuildDroneVisualPrefab(charredMat);
        BuildCrabVisualPrefab(charredMat);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        Debug.Log("[LdoeNativeDroneAssetBuilder] Built ArcDrone1_Visual/Fractured & ArcCrab1_Visual/Fractured in Resources/ArcDrones.");
    }

    private static void BuildFracturedPrefab(string fbxPath, string prefabPath, Material exteriorMat, Material charredMat)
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
            var mf = mr.GetComponent<MeshFilter>();
            int subCount = (mf != null && mf.sharedMesh != null) ? mf.sharedMesh.subMeshCount : 1;
            var mats = new Material[Mathf.Max(1, subCount)];
            mats[0] = exteriorMat;
            for (int i = 1; i < mats.Length; i++) mats[i] = charredMat;
            mr.sharedMaterials = mats;
            mr.shadowCastingMode = ShadowCastingMode.On;
            mr.receiveShadows = true;
        }
        foreach (var c in inst.GetComponentsInChildren<Collider>(true))
            UnityEngine.Object.DestroyImmediate(c);

        PrefabUtility.SaveAsPrefabAsset(inst, prefabPath);
        UnityEngine.Object.DestroyImmediate(inst);
    }

    private static void ConfigureTex(string path, TextureImporterType type, bool srgb, int maxSize)
    {
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp == null) return;
        imp.textureType = type;
        imp.sRGBTexture = srgb;
        imp.maxTextureSize = maxSize;
        imp.mipmapEnabled = true;
        imp.anisoLevel = 4;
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

    private static Material BuildLdoeWeatheredPbrMat(string matPath, string texDir, string prefix, bool doubleSided = false, float scorchMul = 1.0f)
    {
        string albP = $"{texDir}/{prefix}_Albedo_1K.png";
        string nrmP = $"{texDir}/{prefix}_Normal_1K.png";
        string msP = $"{texDir}/{prefix}_MetallicSmoothness_1K.png";
        string aoP = $"{texDir}/{prefix}_AO_1K.png";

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
        m.SetFloat("_Smoothness", doubleSided ? 0.26f : 0.34f);
        m.SetFloat("_OcclusionStrength", 0.72f);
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

        Material hullMat = BuildLdoeWeatheredPbrMat($"{DroneDir}/ArcDrone1_LdoePBR.mat", $"{DroneDir}/Textures_1K", "ArcDrone1");
        Material debrisMat = BuildLdoeWeatheredPbrMat($"{DroneDir}/ArcDrone1_DebrisPBR.mat", $"{DroneDir}/Textures_1K", "ArcDrone1", doubleSided: true, scorchMul: 0.86f);
        Material rotorMat = BuildRotorBlurMat($"{DroneDir}/ArcDrone1_RotorBlur.mat");

        BuildFracturedPrefab($"{DroneDir}/ArcDrone1_Fractured.fbx", $"{ResRoot}/ArcDrone1_Fractured.prefab", debrisMat, charredMat);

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

        Material chassisMat = BuildLdoeWeatheredPbrMat($"{CrabDir}/ArcCrab1_LdoePBR.mat", $"{CrabDir}/Textures_1K", "ArcCrab1");
        Material crabDebrisMat = BuildLdoeWeatheredPbrMat($"{CrabDir}/ArcCrab1_DebrisPBR.mat", $"{CrabDir}/Textures_1K", "ArcCrab1", doubleSided: true, scorchMul: 0.86f);
        BuildFracturedPrefab($"{CrabDir}/ArcCrab1_Fractured.fbx", $"{ResRoot}/ArcCrab1_Fractured.prefab", crabDebrisMat, charredMat);
        Material legSteelMat = BuildSolidMat($"{CrabDir}/ArcCrab1_LegSteel.mat", new Color(0.22f, 0.24f, 0.23f, 1f), 0.62f, 0.36f);
        Material legArmorMat = BuildSolidMat($"{CrabDir}/ArcCrab1_LegOliveArmor.mat", new Color(0.52f, 0.54f, 0.46f, 1f), 0.18f, 0.34f);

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
