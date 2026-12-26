// PORTED_CLASS: BakeVertexLight
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using UnityEngine;

public class BakeVertexLight : ControllerBase
{
    public Light SunLight;
    private List<Light> _lightsToBake = new List<Light>();
    private List<CustomPointLight> _customPointLightsToBake = new List<CustomPointLight>();
    private Mesh _meshCopy;
    private List<BakeMeshContainer> _newMeshesContainer = new List<BakeMeshContainer>();
    private List<int> _triangles = new List<int>();
    private readonly Color _blackColor = new Color(0f, 0f, 0f, 1f);
    [HideInInspector]
    public Camera MainCamera;
    private Plane[] _frustrumPlanes;
    private Coroutine _currentJob;
    private bool _useColorAlt;
    private List<Color> _colorsList = new List<Color>();

    // PORTED_RVA: 0x44c641c
    public BakeVertexLight()
    {
    }

    // PORTED_RVA: 0x44c4e7c
    public void Init(GameManager gameManager, BattleController battleController, bool useColorAlt)
    {
        if (!useColorAlt)
        {
            return;
        }

        MainCamera = battleController.CameraSystemController.LocationCamera;
        _useColorAlt = useColorAlt;
        Init(true);
        CallInited();
    }

    // PORTED_RVA: 0x44c4edc
    public void Init(bool disableLight = true)
    {
        SunLight.intensity = 0.3f;
        if (disableLight)
        {
            SunLight.enabled = false;
        }

        RenderSettings.ambientLight = new Color(0.2f, 0.22f, 0.25f, 1f);
        CreateLightsList();
        CreateBakeContainer();
        CalculateIsMeshesVisibleToLights();
        new BakeThreadJob(_customPointLightsToBake, _newMeshesContainer, _useColorAlt).BakeColorToMesh(false);
        SetColor(false);
    }

    // PORTED_RVA: 0x44c5d0c
    private IEnumerator Bake()
    {
        SetNeedUpdateToMeshesFromLight();
        CheckVisibilityToCamera();
        BakeThreadJob job = new BakeThreadJob(_customPointLightsToBake, _newMeshesContainer, _useColorAlt);
        job.Start();
        yield return StartCoroutine(job.WaitFor());
        SetColor(true);
        _currentJob = null;
    }

    // PORTED_RVA: 0x44c4fd4
    private void CreateLightsList()
    {
        CustomPointLight[] found = FindObjectsOfType<CustomPointLight>();
        _lightsToBake.Clear();
        _customPointLightsToBake.Clear();

        for (int i = 0; i < found.Length; i++)
        {
            _lightsToBake.Add(found[i].GetComponent<Light>());
            _customPointLightsToBake.Add(found[i]);
        }

        for (int i = 0; i < _customPointLightsToBake.Count; i++)
        {
            _customPointLightsToBake[i].Position = _lightsToBake[i].transform.position;
            _customPointLightsToBake[i].On = _lightsToBake[i].enabled;
            _customPointLightsToBake[i].Color = _lightsToBake[i].color;
        }
    }

    // PORTED_RVA: 0x44c52ec
    private void CreateBakeContainer()
    {
        VertexBakeObject[] objects = FindObjectsOfType<VertexBakeObject>();
        _newMeshesContainer.Clear();

        for (int i = 0; i < objects.Length; i++)
        {
            MeshFilter mf = objects[i].MeshFilter;
            if (mf == null)
            {
                continue;
            }

            Mesh meshCopy = new Mesh();
            BakeMeshContainer container = new BakeMeshContainer(meshCopy);
            _newMeshesContainer.Add(container);
            container.VertexBakeObject = objects[i];
            container.LocalMatrix = mf.transform.localToWorldMatrix;
            container.Bounds = mf.GetComponent<Renderer>().bounds;
            container.TransformRotation = mf.transform.rotation;

            Mesh shared = mf.sharedMesh;
            container.MeshCopy.vertices = shared.vertices;
            container.MeshCopy.subMeshCount = shared.subMeshCount;
            for (int s = 0; s < shared.subMeshCount; s++)
            {
                _triangles.Clear();
                shared.GetTriangles(_triangles, s);
                container.MeshCopy.SetTriangles(_triangles, s);
            }

            container.MeshCopy.normals = shared.normals;
            container.MeshCopy.colors = shared.colors;
            container.MeshCopy.uv = shared.uv;

            container.MeshCopy.GetVertices(container.VertexList);
            container.MeshCopy.GetNormals(container.NormalsList);
            container.MeshCopy.GetColors(_colorsList);

            if (_colorsList.Count == container.VertexList.Count)
            {
                container.ColorsList = _colorsList.ToArray();
            }
            else
            {
                container.ColorsList = new Color[container.VertexList.Count];
                for (int v = 0; v < container.VertexList.Count; v++)
                {
                    container.ColorsList[v] = _blackColor;
                }
            }

            Resources.UnloadAsset(mf.sharedMesh);
            mf.sharedMesh = container.MeshCopy;
        }
    }

    // PORTED_RVA: 0x44c5884
    private void CalculateIsMeshesVisibleToLights()
    {
        for (int i = 0; i < _customPointLightsToBake.Count; i++)
        {
            UpdateIsMeshesVisibleToLight(_customPointLightsToBake[i]);
        }
    }

    // PORTED_RVA: 0x44c5da0
    private void UpdateIsMeshesVisibleToLight(CustomPointLight light)
    {
        light.MeshesInRange.Clear();

        for (int i = 0; i < _newMeshesContainer.Count; i++)
        {
            BakeMeshContainer mesh = _newMeshesContainer[i];
            if (light.RoomIndex != mesh.VertexBakeObject.RoomIndex)
            {
                continue;
            }

            Vector3 closest = mesh.Bounds.ClosestPoint(light.Position);
            if (Vector3.Distance(closest, light.Position) <= light.Radius)
            {
                light.MeshesInRange.Add(mesh);
                if (light.IsDirty)
                {
                    mesh.IsDirty = true;
                }
                if (light.Animated)
                {
                    mesh.NeedUpdate = true;
                }
            }
        }
    }

    // PORTED_RVA: 0x44c5ff8
    private void SetNeedUpdateToMeshesFromLight()
    {
        for (int i = 0; i < _customPointLightsToBake.Count; i++)
        {
            CustomPointLight light = _customPointLightsToBake[i];
            if (!light.IsDirty)
            {
                continue;
            }

            for (int m = 0; m < light.MeshesInRange.Count; m++)
            {
                light.MeshesInRange[m].IsDirty = true;
            }

            light.Position = _lightsToBake[i].transform.position;
            UpdateIsMeshesVisibleToLight(light);
            light.IsDirty = false;
        }
    }

    // PORTED_RVA: 0x44c615c
    private void Update()
    {
    }

    // PORTED_RVA: 0x44c6160
    private void CheckVisibilityToCamera()
    {
        if (MainCamera == null)
        {
            return;
        }

        _frustrumPlanes = GeometryUtility.CalculateFrustumPlanes(MainCamera);
        for (int i = 0; i < _newMeshesContainer.Count; i++)
        {
            if (_newMeshesContainer[i].IsDirty)
            {
                _newMeshesContainer[i].Visible = true;
            }
            else
            {
                _newMeshesContainer[i].Visible = GeometryUtility.TestPlanesAABB(_frustrumPlanes, _newMeshesContainer[i].Bounds);
            }
        }
    }

    // PORTED_RVA: 0x44c5b38
    public void SetColor(bool inited = true)
    {
        for (int i = 0; i < _newMeshesContainer.Count; i++)
        {
            BakeMeshContainer mesh = _newMeshesContainer[i];
            if (!inited)
            {
                mesh.MeshCopy.colors = mesh.ColorsList;
            }
            else if (mesh.Visible && (mesh.IsDirty || mesh.NeedUpdate))
            {
                mesh.MeshCopy.colors = mesh.ColorsList;
                mesh.IsDirty = false;
            }
        }

        for (int i = 0; i < _lightsToBake.Count; i++)
        {
            Light light = _lightsToBake[i];
            CustomPointLight custom = _customPointLightsToBake[i];
            light.enabled = custom.On;
            light.color = _useColorAlt ? custom.ColorAlt : custom.Color;
        }
    }

    // PORTED_RVA: 0x44c6350
    public override void Dispose()
    {
        if (!InitedController)
        {
            return;
        }

        for (int i = 0; i < _newMeshesContainer.Count; i++)
        {
            Destroy(_newMeshesContainer[i].MeshCopy);
        }
    }
}
