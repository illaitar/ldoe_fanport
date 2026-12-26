// PORTED_CLASS: BzKovSoft.ObjectSlicer.BzSliceableBase
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using BzKovSoft.ObjectSlicer.EventHandlers;
using BzKovSoft.ObjectSlicer.Polygon;
using UnityEngine;

namespace BzKovSoft.ObjectSlicer
{
    [DisallowMultipleComponent]
    public abstract class BzSliceableBase : MonoBehaviour, IBzMeshSlicer
    {
        private readonly struct BzTriangleBound
        {
            public readonly float minX;
            public readonly float maxX;
            public readonly float minY;
            public readonly float maxY;
            public readonly float minZ;
            public readonly float maxZ;

            // PORTED_RVA: 0x959be64
            public BzTriangleBound(ref BzTriangle tr1)
            {
                minX = tr1.v1.x < tr1.v2.x ? tr1.v1.x : tr1.v2.x;
                minX = minX < tr1.v3.x ? minX : tr1.v3.x;
                maxX = tr1.v1.x > tr1.v2.x ? tr1.v1.x : tr1.v2.x;
                maxX = maxX > tr1.v3.x ? maxX : tr1.v3.x;
                minY = tr1.v1.y < tr1.v2.y ? tr1.v1.y : tr1.v2.y;
                minY = minY < tr1.v3.y ? minY : tr1.v3.y;
                maxY = tr1.v1.y > tr1.v2.y ? tr1.v1.y : tr1.v2.y;
                maxY = maxY > tr1.v3.y ? maxY : tr1.v3.y;
                minZ = tr1.v1.z < tr1.v2.z ? tr1.v1.z : tr1.v2.z;
                minZ = minZ < tr1.v3.z ? minZ : tr1.v3.z;
                maxZ = tr1.v1.z > tr1.v2.z ? tr1.v1.z : tr1.v2.z;
                maxZ = maxZ > tr1.v3.z ? maxZ : tr1.v3.z;
            }
        }

        protected class AdapterAndMesh
        {
            public IBzSliceAdapter adapter;
            public Mesh mesh;

            // PORTED_RVA: 0x959d450
            public AdapterAndMesh()
            {
            }
        }

        private readonly List<Task> _tasks = new List<Task>();
        public Material defaultSliceMaterial;
        public bool asynchronously;
        public bool waitIfBusy;
        public bool objectGrouping;

        // PORTED_RVA: 0x95995cc
        // PORTED_RVA: 0x959d458
        // PORTED_RVA: 0x959d4c0
        // PORTED_RVA: 0x959d4c8
        // PORTED_RVA: 0x959d4f0
        // PORTED_RVA: 0x959d6e4
        // PORTED_RVA: 0x959d6ec
        // PORTED_RVA: 0x959d708
        // PORTED_RVA: 0x959e508
        public async Task<BzSliceTryResult> SliceAsync(Plane plane, object sliceData)
        {
            if (this == null)
            {
                return null;
            }
            if (waitIfBusy)
            {
                await WaitTasksAsync();
            }
            else if (_tasks.Any(t => !t.IsCompleted))
            {
                return new BzSliceTryResult
                {
                    rejectMessage = "Task is busy."
                };
            }
            IBzObjectSlicedEvent[] events = gameObject.GetComponents<IBzObjectSlicedEvent>();
            for (int i = 0; i < events.Length; i++)
            {
                if (!events[i].OnSlice(this, plane, sliceData))
                {
                    return null;
                }
            }
            IComponentManager componentManager = GetComponentManager(plane);
            if (componentManager == null)
            {
                return null;
            }
            if (!componentManager.Success)
            {
                return new BzSliceTryResult();
            }
            Renderer[] renderers = GetRenderers(gameObject);
            SliceTryItem[] items = new SliceTryItem[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                AdapterAndMesh adapterAndMesh = GetAdapterAndMesh(renderer);
                if (adapterAndMesh == null)
                {
                    continue;
                }
                BzSliceConfiguration sliceConfiguration = renderer.gameObject.GetComponent<BzSliceConfiguration>();
                SliceConfigurationDto dto = (sliceConfiguration == null) ? BzSliceConfiguration.GetDefault() : sliceConfiguration.GetDto();
                BzMeshDataDissector dissector = new BzMeshDataDissector(adapterAndMesh.mesh, plane, renderer.sharedMaterials, adapterAndMesh.adapter, dto, objectGrouping);
                dissector.DefaultSliceMaterial = defaultSliceMaterial;
                items[i] = new SliceTryItem
                {
                    meshRenderer = renderer,
                    meshDissector = dissector
                };
            }
            SliceTry sliceTry = new SliceTry
            {
                items = items,
                componentManager = componentManager,
                position = transform.position
            };
            if (asynchronously)
            {
                await Task.Run(() => Work(sliceTry));
            }
            else
            {
                Work(sliceTry);
            }
            BzSliceTryResult result = new BzSliceTryResult();
            if (sliceTry.sliced)
            {
                result.sliced = true;
                result.plane = plane;
                result.resultObjects = ApplyChanges(sliceTry);
                GameObject[] resultGameObjects = result.resultObjects.Select(o => o.gameObject).ToArray();
                for (int i = 0; i < events.Length; i++)
                {
                    events[i].ObjectSliced(gameObject, resultGameObjects, result, sliceData);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x9599718
        // PORTED_RVA: 0x959e584
        // PORTED_RVA: 0x959e7dc
        public async Task WaitTasksAsync()
        {
            await Task.WhenAll(_tasks.ToArray());
        }

        // PORTED_RVA: 0x95997f0
        public void AddTask(Task task)
        {
            _tasks.Add(task);
        }

        protected abstract AdapterAndMesh GetAdapterAndMesh(Renderer renderer);

        // PORTED_RVA: 0x959989c
        private void Work(SliceTry sliceTry)
        {
            List<OneObjectItemMesh> itemMeshes = new List<OneObjectItemMesh>();
            bool anyPos = false;
            bool anyNeg = false;
            for (int i = 0; i < sliceTry.items.Length; i++)
            {
                SliceTryItem item = sliceTry.items[i];
                if (item == null)
                {
                    continue;
                }
                BzMeshDataDissector meshDissector = item.meshDissector;
                SliceResult sliceResult = meshDissector.Slice();
                item.SliceResult = sliceResult;
                anyNeg |= sliceResult == SliceResult.Neg || sliceResult == SliceResult.Sliced || sliceResult == SliceResult.Duplicate;
                anyPos |= sliceResult == SliceResult.Pos || sliceResult == SliceResult.Sliced || sliceResult == SliceResult.Duplicate;
                if (meshDissector.Configuration.SliceType == SliceType.Slice)
                {
                    foreach (BzMeshItemData mesh in meshDissector.MeshData.Meshes)
                    {
                        itemMeshes.Add(new OneObjectItemMesh
                        {
                            Side = mesh.side,
                            SliceType = meshDissector.Configuration.SliceType,
                            MeshRenderer = item.meshRenderer,
                            MeshDissector = meshDissector,
                            MeshData = meshDissector.MeshData,
                            Mesh = mesh
                        });
                    }
                }
                else
                {
                    if (anyNeg)
                    {
                        itemMeshes.Add(new OneObjectItemMesh
                        {
                            Side = false,
                            SliceType = meshDissector.Configuration.SliceType,
                            MeshRenderer = item.meshRenderer,
                            MeshDissector = meshDissector,
                            MeshData = meshDissector.MeshData
                        });
                    }
                    if (anyPos)
                    {
                        itemMeshes.Add(new OneObjectItemMesh
                        {
                            Side = true,
                            SliceType = meshDissector.Configuration.SliceType,
                            MeshRenderer = item.meshRenderer,
                            MeshDissector = meshDissector,
                            MeshData = meshDissector.MeshData
                        });
                    }
                }
            }
            OneObjectItem[] resultObjects = GroupObjects(itemMeshes);
            sliceTry.sliced = anyPos && anyNeg;
            if (sliceTry.sliced)
            {
                sliceTry.componentManager.OnSlicedWorkerThread(resultObjects);
            }
            sliceTry.resultObjects = FixObjectGroups(resultObjects);
        }

        // PORTED_RVA: 0x959b320
        // PORTED_RVA: 0x959d504
        private static OneObjectItem[] FixObjectGroups(OneObjectItem[] result)
        {
            bool changed = false;
            for (int i = 0; i < result.Length; i++)
            {
                OneObjectItem item1 = result[i];
                if (item1 == null)
                {
                    continue;
                }
                for (int j = i + 1; j < result.Length; j++)
                {
                    OneObjectItem item2 = result[j];
                    if (item2 == null || item1.groupNumber != item2.groupNumber)
                    {
                        continue;
                    }
                    foreach (OneObjectItemMesh mesh2 in item2.meshes)
                    {
                        bool merged = false;
                        foreach (OneObjectItemMesh mesh1 in item1.meshes)
                        {
                            if (mesh1.MeshData == mesh2.MeshData)
                            {
                                mesh1.AddMesh(mesh2);
                                merged = true;
                                break;
                            }
                        }
                        if (!merged)
                        {
                            item1.meshes.Add(mesh2);
                        }
                    }
                    result[j] = null;
                    changed = true;
                }
            }
            if (changed)
            {
                result = result.Where(o => o != null).ToArray();
            }
            return result;
        }

        // PORTED_RVA: 0x9599eb4
        // PORTED_RVA: 0x959d510
        // PORTED_RVA: 0x959d524
        private OneObjectItem[] GroupObjects(List<OneObjectItemMesh> itemMeshes)
        {
            List<OneObjectItem> result = new List<OneObjectItem>();
            int groupCounter = 0;
            foreach (OneObjectItemMesh itemMesh in itemMeshes)
            {
                if (itemMesh.SliceType != SliceType.Slice)
                {
                    continue;
                }
                List<OneObjectItem> matched = new List<OneObjectItem>();
                foreach (OneObjectItem group in result)
                {
                    if (group.side != itemMesh.Side)
                    {
                        continue;
                    }
                    if (objectGrouping)
                    {
                        bool intersects = false;
                        foreach (OneObjectItemMesh groupMesh in group.meshes)
                        {
                            if (FindIntersectionByTriangles(itemMesh.Mesh.triangles, groupMesh.Mesh.triangles))
                            {
                                intersects = true;
                                break;
                            }
                        }
                        if (!intersects)
                        {
                            continue;
                        }
                    }
                    matched.Add(group);
                }
                if (matched.Any())
                {
                    OneObjectItem first = matched.First();
                    List<OneObjectItem> rest = matched.Skip(1).ToList();
                    first.meshes.Add(itemMesh);
                    foreach (OneObjectItem other in rest)
                    {
                        result.Remove(other);
                        first.meshes.AddRange(other.meshes);
                    }
                }
                else
                {
                    groupCounter++;
                    result.Add(new OneObjectItem
                    {
                        groupNumber = groupCounter,
                        side = itemMesh.Side,
                        meshes = new List<OneObjectItemMesh> { itemMesh }
                    });
                }
            }
            foreach (OneObjectItem group in result)
            {
                List<IGrouping<BzMeshData, OneObjectItemMesh>> duplicates = group.meshes.GroupBy(m => m.MeshData).Where(g => g.Count() > 1).ToList();
                foreach (IGrouping<BzMeshData, OneObjectItemMesh> dupGroup in duplicates)
                {
                    OneObjectItemMesh first = dupGroup.First();
                    List<OneObjectItemMesh> rest = dupGroup.Skip(1).ToList();
                    foreach (OneObjectItemMesh other in rest)
                    {
                        group.meshes.Remove(other);
                        first.AddMesh(other);
                    }
                }
                foreach (OneObjectItemMesh mesh in group.meshes)
                {
                    mesh.Volume = BzSlicerHelper.VolumeOfMesh(mesh.Mesh.triangles, out Vector3 centerOfMass, out Vector3 centerOfPoints);
                    mesh.CenterOfMass = centerOfMass;
                    mesh.CenterOfPoints = centerOfPoints;
                }
            }
            foreach (OneObjectItemMesh itemMesh in itemMeshes)
            {
                if (itemMesh.SliceType == SliceType.Slice)
                {
                    continue;
                }
                Vector3 center = itemMesh.MeshDissector.Adapter.GetObjectCenterInWorldSpace();
                OneObjectItem closestGroup = null;
                OneObjectItemMesh closestMesh = null;
                float minDist = float.MaxValue;
                foreach (OneObjectItem group in result)
                {
                    if (group.side != itemMesh.Side)
                    {
                        continue;
                    }
                    foreach (OneObjectItemMesh mesh in group.meshes)
                    {
                        if (mesh.SliceType != SliceType.Slice)
                        {
                            continue;
                        }
                        float sqrDist = (center - mesh.CenterOfMass).sqrMagnitude;
                        if (sqrDist < minDist)
                        {
                            minDist = sqrDist;
                            closestGroup = group;
                            closestMesh = mesh;
                        }
                    }
                }
                itemMesh.CenterOfMass = closestMesh.CenterOfMass;
                itemMesh.CenterOfPoints = closestMesh.CenterOfPoints;
                closestGroup.meshes.Add(itemMesh);
            }
            return result.ToArray();
        }

        // PORTED_RVA: 0x959b934
        private static bool FindIntersectionByTriangles(List<BzTriangle> mesh1, List<BzTriangle> mesh2)
        {
            BzTriangleBound[] bounds1 = new BzTriangleBound[mesh1.Count];
            BzTriangleBound[] bounds2 = new BzTriangleBound[mesh2.Count];
            for (int i = 0; i < mesh1.Count; i++)
            {
                BzTriangle tr = mesh1[i];
                bounds1[i] = new BzTriangleBound(ref tr);
            }
            for (int i = 0; i < mesh2.Count; i++)
            {
                BzTriangle tr = mesh2[i];
                bounds2[i] = new BzTriangleBound(ref tr);
            }
            for (int i = 0; i < bounds1.Length; i++)
            {
                BzTriangle tr1 = mesh1[i];
                BzTriangleBound b1 = bounds1[i];
                for (int j = 0; j < bounds2.Length; j++)
                {
                    BzTriangleBound b2 = bounds2[j];
                    if (b2.minZ < b1.maxZ && b2.minY < b1.maxY && b2.minX < b1.maxX &&
                        b1.minX < b2.maxX && b1.minY < b2.maxY && b1.minZ < b2.maxZ)
                    {
                        BzTriangle tr2 = mesh2[j];
                        if (TriTriOverlap.TriTriIntersect(ref tr1, ref tr2))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x959c414
        // PORTED_RVA: 0x959cb60
        // PORTED_RVA: 0x959d578
        // PORTED_RVA: 0x959d66c
        // PORTED_RVA: 0x959d674
        private BzSlicerTryResultObject[] ApplyChanges(SliceTry sliceTry)
        {
            OneObjectItem[] objects = sliceTry.resultObjects;
            GameObject[] newObjects = GetNewObjects(objects);
            for (int i = 0; i < objects.Length; i++)
            {
                OneObjectItem item = objects[i];
                item.newObject = newObjects[i];
                foreach (OneObjectItemMesh mesh in item.meshes)
                {
                    mesh.MeshRenderer = BzSlicerHelper.GetSameComponentForDuplicate(mesh.MeshRenderer, gameObject, item.newObject);
                }
            }
            sliceTry.componentManager.OnSlicedMainThread(sliceTry.resultObjects);
            BzSlicerTryResultObject[] results = new BzSlicerTryResultObject[objects.Length];
            for (int i = 0; i < objects.Length; i++)
            {
                OneObjectItem item = objects[i];
                GameObject go = item.newObject;
                foreach (OneObjectItemMesh mesh in item.meshes)
                {
                    if (mesh.SliceType == SliceType.Slice)
                    {
                        BzGeneratedMesh generatedMesh = mesh.MeshData.GenerateMeshes(mesh.Mesh);
                        mesh.MeshDissector.Adapter.RebuildMesh(generatedMesh.mesh, generatedMesh.materials, mesh.MeshRenderer);
                    }
                }
                List<Renderer> renderersToDelete = GetRenderers(go).Where(r => !item.meshes.Any(m => m.MeshRenderer == r)).ToList();
                foreach (Renderer renderer in renderersToDelete)
                {
                    DeleteRenderer(renderer);
                }
                results[i] = new BzSlicerTryResultObject
                {
                    gameObject = go,
                    side = item.side,
                    meshes = GetItemResult(item)
                };
            }
            return results;
        }

        // PORTED_RVA: 0x959cc80
        private static BzMeshSliceResult[] GetItemResult(OneObjectItem oneObjectItem)
        {
            BzMeshSliceResult[] results = new BzMeshSliceResult[oneObjectItem.meshes.Count];
            for (int i = 0; i < oneObjectItem.meshes.Count; i++)
            {
                OneObjectItemMesh mesh = oneObjectItem.meshes[i];
                BzMeshSliceResult itemResult = new BzMeshSliceResult
                {
                    renderer = mesh.MeshRenderer,
                    sliceType = mesh.MeshDissector.Configuration.SliceType
                };
                if (itemResult.sliceType == SliceType.Slice && mesh.MeshDissector.Configuration.CreateCap)
                {
                    BzSliceEdgeResult[] edges = new BzSliceEdgeResult[mesh.MeshDissector.CapResult.Count];
                    for (int j = 0; j < edges.Length; j++)
                    {
                        edges[j] = MakeEdgeResult(mesh.MeshDissector.CapResult[j]);
                    }
                    itemResult.sliceEdges = edges;
                }
                results[i] = itemResult;
            }
            return results;
        }

        // PORTED_RVA: 0x959cf14
        private static BzSliceEdgeResult MakeEdgeResult(PolyMeshData polyMeshData)
        {
            return new BzSliceEdgeResult
            {
                vertices = polyMeshData.vertices,
                normals = polyMeshData.normals,
                boneWeights = polyMeshData.boneWeights
            };
        }

        // PORTED_RVA: 0x959cfa8
        protected virtual GameObject[] GetNewObjects(OneObjectItem[] objects)
        {
            string origName = gameObject.name;
            GameObject[] result = new GameObject[objects.Length];
            result[0] = gameObject;
            for (int i = 1; i < objects.Length; i++)
            {
                result[i] = Object.Instantiate(gameObject, gameObject.transform.parent);
            }
            int posCount = 0;
            int negCount = 0;
            for (int i = 0; i < objects.Length; i++)
            {
                if (objects[i].side)
                {
                    posCount++;
                    result[i].name = origName + "_pos_" + posCount.ToString(CultureInfo.InvariantCulture);
                }
                else
                {
                    negCount++;
                    result[i].name = origName + "_neg_" + negCount.ToString(CultureInfo.InvariantCulture);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x959cbb8
        private static void DeleteRenderer(Renderer renderer)
        {
            Object.Destroy(renderer);
            MeshFilter meshFilter = renderer.gameObject.GetComponent<MeshFilter>();
            if (meshFilter != null)
            {
                Object.Destroy(meshFilter);
            }
        }

        // PORTED_RVA: 0x959d24c
        protected virtual IComponentManager GetComponentManager(Plane plane)
        {
            Collider[] colliders = gameObject.GetComponentsInChildren<Collider>();
            return new StaticComponentManager(gameObject, plane, colliders);
        }

        // PORTED_RVA: 0x959cb68
        private Renderer[] GetRenderers(GameObject gameObject)
        {
            return gameObject.GetComponentsInChildren<Renderer>();
        }

        // PORTED_RVA: 0x959d3a4
        public override string ToString()
        {
            return GetType().Name;
        }

        // PORTED_RVA: 0x959d3c8
        protected BzSliceableBase()
        {
        }
    }
}
