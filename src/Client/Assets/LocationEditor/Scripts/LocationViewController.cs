// PORTED_CLASS: Assets.LocationEditor.Scripts.LocationViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Assets.LocationEditor.Scripts
{
    public class LocationViewController : MonoBehaviour
    {
        public GameObject GameObject;
        public Transform Transform;
        [Space]
        public Transform TerrainChunksTransform;
        public Transform GrassChunksTransform;
        public Transform CharactersTransform;
        public Transform ResourcesTransform;
        public Transform PropsTransform;
        public Transform DecorationsTransform;
        public Transform MarkersTransform;
        public Transform FloorTransform;
        public Transform WallsTransform;
        public Transform RoofTransform;
        public Transform FurnitureTransform;
        public Transform CombinedTransform;
        [Space]
        public Material TerrainMaterial;
        public Material GrassMaterial;
        [Space]
        public string ScenePath;
        public string SceneParentFolder;
        public string SceneName;
        public string SceneAssetsFolder;
        public string LocationFolder;
        public string TerrainChunksFolder;
        public string GrassChunksFolder;
        public string CombinedFolder;
        [Space]
        public int ChunksBorder = 1;
        public int ChunksCountX = 3;
        public int ChunksCountY = 3;
        public int ChunksResolution = 10;
        public float ChunksScale = 10f;
        [Space]
        public Material BuilderGridMaterial;
        public Transform BuilderGridTransform;
        public int BuilderGridSizeX = 100;
        public int BuilderGridSizeY = 100;
        public Vector2 BuilderGridOffset = Vector2.zero;
        public int BuilderChunkSize = 5;
        public int BuilderFloorCellSize = 2;
        public int BuilderWallCellSize = 1;
        [Space]
        public LocationViewChunk[] Chunks;
        public List<LocationViewObject> Characters = new List<LocationViewObject>();
        public List<LocationViewObject> Resources = new List<LocationViewObject>();
        public List<LocationViewObject> Props = new List<LocationViewObject>();
        public List<LocationViewObject> Decorations = new List<LocationViewObject>();
        public List<LocationViewObject> Markers = new List<LocationViewObject>();
        public List<LocationViewObject> Floor = new List<LocationViewObject>();
        public List<LocationViewObject> Walls = new List<LocationViewObject>();
        public List<LocationViewObject> Roof = new List<LocationViewObject>();
        public List<LocationViewObject> Furniture = new List<LocationViewObject>();
        [Space]
        public bool BuilderRoofShow;
        public bool ControlModifier;
        [Space]
        public bool CombinedShow;
        public List<MeshRenderer> CombinedRenderers = new List<MeshRenderer>();
        public List<CombinedObject> CombinedObjects = new List<CombinedObject>();

        public int BuilderChunksGridX
        {
            // PORTED_RVA: 0x53d1bc0
            get => BuilderChunkSize != 0 ? BuilderGridSizeX / BuilderChunkSize : 0;
        }

        public int BuilderChunksGridY
        {
            // PORTED_RVA: 0x53d1bd0
            get => BuilderChunkSize != 0 ? BuilderGridSizeY / BuilderChunkSize : 0;
        }

        public List<LocationViewObject> ClearedCharacters
        {
            // PORTED_RVA: 0x53d1be0
            get => ClearedList(ref Characters);
        }

        public List<LocationViewObject> ClearedResources
        {
            // PORTED_RVA: 0x53d1ce8
            get => ClearedList(ref Resources);
        }

        public List<LocationViewObject> ClearedProps
        {
            // PORTED_RVA: 0x53d1cf0
            get => ClearedList(ref Props);
        }

        public List<LocationViewObject> ClearedDecorations
        {
            // PORTED_RVA: 0x53d1cf8
            get => ClearedList(ref Decorations);
        }

        public List<LocationViewObject> ClearedMarkers
        {
            // PORTED_RVA: 0x53d1d00
            get => ClearedList(ref Markers);
        }

        public List<LocationViewObject> ClearedFloor
        {
            // PORTED_RVA: 0x53d1d08
            get => ClearedList(ref Floor);
        }

        public List<LocationViewObject> ClearedWalls
        {
            // PORTED_RVA: 0x53d1d10
            get => ClearedList(ref Walls);
        }

        public List<LocationViewObject> ClearedRoof
        {
            // PORTED_RVA: 0x53d1d18
            get => ClearedList(ref Roof);
        }

        public List<LocationViewObject> ClearedFurniture
        {
            // PORTED_RVA: 0x53d1d20
            get => ClearedList(ref Furniture);
        }

        public List<MeshRenderer> ClearedCombinedRenderers
        {
            // PORTED_RVA: 0x53d1d28
            get => ClearedList(ref CombinedRenderers);
        }

        public List<CombinedObject> ClearedCombinedObjects
        {
            // PORTED_RVA: 0x53d1e30
            get => ClearedList(ref CombinedObjects);
        }

        // PORTED_RVA: 0x53d2db4
        public LocationViewController()
        {
        }

        // PORTED_RVA: 0x53d1ef4
        public void Awake()
        {
            if (!Application.isPlaying)
            {
                return;
            }
            foreach (MeshRenderer renderer in ClearedCombinedRenderers)
            {
                renderer.enabled = false;
            }
            foreach (CombinedObject combinedObject in ClearedCombinedObjects)
            {
                combinedObject.GameObject.SetActive(true);
            }
            Destroy(this);
        }

        // PORTED_RVA: 0x53d21b0
        public void Init(Material terrainMaterialDefault, Material grassMaterialDefault, Material builderGridMaterial)
        {
            GameObject = gameObject;
            Transform = transform;
            CreateChildTransform("TerrainChunks", out TerrainChunksTransform);
            CreateChildTransform("GrassChunks", out GrassChunksTransform);
            CreateChildTransform("Characters", out CharactersTransform);
            CreateChildTransform("Resources", out ResourcesTransform);
            CreateChildTransform("Props", out PropsTransform);
            CreateChildTransform("Decorations", out DecorationsTransform);
            CreateChildTransform("Markers", out MarkersTransform);
            CreateChildTransform("Floor", out FloorTransform);
            CreateChildTransform("Walls", out WallsTransform);
            CreateChildTransform("Roof", out RoofTransform);
            CreateChildTransform("Furniture", out FurnitureTransform);
            CreateChildTransform("Combined", out CombinedTransform);
            ScenePath = SceneManager.GetActiveScene().path;
            SceneParentFolder = Path.GetDirectoryName(ScenePath);
            SceneName = SceneManager.GetActiveScene().name;
            SceneAssetsFolder = SceneParentFolder + "/" + SceneName;
            LocationFolder = SceneAssetsFolder + "/Location";
            TerrainChunksFolder = LocationFolder + "/TerrainChunks";
            GrassChunksFolder = LocationFolder + "/GrassChunks";
            CombinedFolder = LocationFolder + "/Combined";
            TerrainMaterial = terrainMaterialDefault;
            GrassMaterial = grassMaterialDefault;
            BuilderGridMaterial = builderGridMaterial;
            CreateBuilderGridTransform();
            SetupBuilderGrid();
        }

        // PORTED_RVA: 0x53d2610
        private void CreateChildTransform(string childName, out Transform childTransform)
        {
            childTransform = Transform.Find(childName);
            if (childTransform == null)
            {
                childTransform = new GameObject(childName).transform;
                childTransform.SetParent(Transform, true);
            }
        }

        // PORTED_RVA: 0x53d271c
        private void CreateBuilderGridTransform()
        {
            if (BuilderGridTransform != null)
            {
                return;
            }
            GameObject gridObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
            gridObject.name = "BuilderGrid";
            gridObject.layer = LayerMask.NameToLayer("Ignore Raycast");
            MeshRenderer renderer = gridObject.GetComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.On;
            renderer.receiveShadows = true;
            renderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.sharedMaterial = BuilderGridMaterial;
            DestroyImmediate(gridObject.GetComponent<MeshCollider>());
            Transform gridTransform = gridObject.transform;
            gridTransform.position = Vector3.up * 0.05f;
            gridTransform.rotation = Quaternion.Euler(90f, 0f, 0f);
            gridTransform.SetParent(Transform, true);
            BuilderGridTransform = gridTransform;
        }

        // PORTED_RVA: 0x53d2988
        public void SetupBuilderGrid()
        {
            BuilderGridTransform.localScale = new Vector3(BuilderGridSizeX * BuilderFloorCellSize, BuilderGridSizeY * BuilderFloorCellSize, 1f);
            BuilderGridMaterial.mainTextureScale = new Vector2(BuilderGridSizeX, BuilderGridSizeY);
        }

        // PORTED_RVA: 0x53d29e8
        public void SetBilderGridHeight(float gridHeight)
        {
            BuilderGridTransform.position = Vector3.up * (gridHeight + 0.05f);
        }

        // PORTED_RVA: 0x53d2a6c
        public bool CheckTerrainExist()
        {
            return Chunks != null && Chunks.Length != 0;
        }

        // PORTED_RVA: 0x53d2a8c
        public void ShowObjectsOfCategory(LocationViewObjectCategory category, bool show)
        {
            if (category == LocationViewObjectCategory.Roof)
            {
                foreach (LocationViewObject obj in ClearedRoof)
                {
                    obj.GameObject.SetActive(show);
                }
            }
            else if (category == LocationViewObjectCategory.Wall)
            {
                foreach (LocationViewObject obj in ClearedWalls)
                {
                    obj.GameObject.SetActive(show);
                }
            }
            else if (category == LocationViewObjectCategory.Floor)
            {
                foreach (LocationViewObject obj in ClearedFloor)
                {
                    obj.GameObject.SetActive(show);
                }
            }
        }

        // PORTED_RVA: 0x53d1be8
        private List<LocationViewObject> ClearedList(ref List<LocationViewObject> list)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i] == null)
                {
                    list.RemoveAt(i);
                }
            }
            return list;
        }

        // PORTED_RVA: 0x53d1d30
        private List<MeshRenderer> ClearedList(ref List<MeshRenderer> list)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i] == null)
                {
                    list.RemoveAt(i);
                }
            }
            return list;
        }

        // PORTED_RVA: 0x53d1e38
        private List<CombinedObject> ClearedList(ref List<CombinedObject> list)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i] == null)
                {
                    list.RemoveAt(i);
                }
            }
            return list;
        }
    }
}
