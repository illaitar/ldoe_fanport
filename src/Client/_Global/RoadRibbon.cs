// PORTED_CLASS: RoadRibbon
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.MeshRenderer), typeof(global::UnityEngine.MeshFilter))]
public class RoadRibbon : global::UnityEngine.MonoBehaviour
{
    public global::RoadGenerator.RibbonParams Parameters;
    public global::System.Collections.Generic.List<global::UnityEngine.Vector3> ControlPoints;

    // PORTED_RVA: 0x44b7298
    private void OnEnable()
    {
        global::UnityEngine.MeshCollider existingCollider = GetComponent<global::UnityEngine.MeshCollider>();
        if (existingCollider != null)
        {
            global::Location.GeneratorController.GeneratorController.SafeDestroy(existingCollider);
        }

        global::RoadGenerator.RibbonParams ribbonParams = global::RoadGenerator.RibbonParams.Instance(global::UnityEngine.Vector2.zero, global::UnityEngine.Vector2.zero, Parameters);
        global::RoadGenerator.Curves.CurveModels.Curve curve = global::RoadGenerator.Curves.CurveFactory.CreateCurve(ControlPoints, global::RoadGenerator.Curves.CurveType.CatmullRom, 30, null);
        global::UnityEngine.Camera mainCam = global::UnityEngine.Camera.main;
        global::RoadGenerator.Ribbon ribbon = new global::RoadGenerator.Ribbon(curve, mainCam, ColorizeRoad, ribbonParams);
        ribbon.GenerateFullRibbon();
        GetComponent<global::UnityEngine.MeshFilter>().sharedMesh = ribbon.Mesh;
    }

    // PORTED_RVA: 0x44b7478
    private static global::UnityEngine.Color ColorizeRoad(global::UnityEngine.Vector3 pos, global::UnityEngine.Vector3 scale, global::UnityEngine.Vector4 overrideScale)
    {
        global::UnityEngine.Vector3 noise = global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorNoise.GetRiggedBillowValueRoads(pos, scale.x, scale.y, scale.z);
        float r = global::UnityEngine.Mathf.Abs(global::UnityEngine.Mathf.Sqrt(noise.x));
        if (overrideScale.x >= 0f)
        {
            r = overrideScale.x;
        }
        float g = overrideScale.y < 0f ? noise.y : overrideScale.y;
        float b = overrideScale.z < 0f ? noise.z : overrideScale.z;
        float a = overrideScale.w < 0f ? 1f - g : overrideScale.w;
        return new global::UnityEngine.Color(r, g, b, a);
    }

    // PORTED_RVA: 0x44b7584
    public RoadRibbon()
    {
        ControlPoints = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
    }
}
