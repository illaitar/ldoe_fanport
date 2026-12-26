// PORTED_CLASS: Assets.Core.Game.Battle.Location.MeshColliderGenerator.SplineWallGenerator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.MeshColliderGenerator
{
    public class SplineWallGenerator : global::UnityEngine.MonoBehaviour
    {
        public const string GeneratedMeshName = "Collider Mesh";
        [global::UnityEngine.HeaderAttribute("Настройки Стены")]
        [global::UnityEngine.TooltipAttribute("Длина одного сегмента (квада) стены.")]
        [global::UnityEngine.SerializeField]
        private float segmentLength = 1f;
        [global::UnityEngine.TooltipAttribute("Высота стены.")]
        [global::UnityEngine.SerializeField]
        private float wallHeight = 3f;
        [global::UnityEngine.TooltipAttribute("Генерировать сплошной меш для замкнутых сплайнов.")]
        [global::UnityEngine.SerializeField]
        private bool generateFilledClosedMesh;
        [global::UnityEngine.TooltipAttribute("Оптимизировать прямые участки: между двумя соседними linear-узлами строить один сегмент вместо нескольких.")]
        [global::UnityEngine.SerializeField]
        private bool optimizeLinearSegments = true;
        [global::UnityEngine.TooltipAttribute("Тип коллайдера")]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.ColliderType colliderType = global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.ColliderType.Obstacle;
        [global::UnityEngine.TooltipAttribute("Насколько сместить коллайдер атаки 'внутрь' (по отрицательной нормали) от стены.")]
        [global::UnityEngine.SerializeField]
        private float attackColliderOffset = 0.5f;
        [global::UnityEngine.HeaderAttribute("Настройки Гизмо")]
        [global::UnityEngine.TooltipAttribute("Включает и выключает отображение Гизмо для предпросмотра.")]
        [global::UnityEngine.SerializeField]
        private bool showGizmos = true;
        private global::UnityEngine.Rendering.SubMeshDescriptor _subMeshDescriptor = new global::UnityEngine.Rendering.SubMeshDescriptor(0, 0, global::UnityEngine.MeshTopology.Triangles);
        private const global::UnityEngine.Rendering.MeshUpdateFlags MeshUpdateFlags = (global::UnityEngine.Rendering.MeshUpdateFlags)(15);
        // PORTED_RVA: 0x4b7e558
        private static readonly string[] LayerNames = new string[]
        {
            "Obstacle",
            "AttackCollider",
            "Default"
        };
        private global::UnityEngine.Mesh _generatedMesh;

        // PORTED_RVA: 0x4b7aa4c
        // PORTED_RVA: 0x4b7aa54
        public float SegmentLength
        {
            get => segmentLength;
            set => segmentLength = value;
        }

        // PORTED_RVA: 0x4b7aa5c
        // PORTED_RVA: 0x4b7aa64
        public float Height
        {
            get => wallHeight;
            set => wallHeight = value;
        }

        // PORTED_RVA: 0x4b7aa6c
        // PORTED_RVA: 0x4b7aa74
        public bool Convex
        {
            get => generateFilledClosedMesh;
            set => generateFilledClosedMesh = value;
        }

        // PORTED_RVA: 0x4b7aa7c
        // PORTED_RVA: 0x4b7aa84
        public int Type
        {
            get => (int)colliderType;
            set => colliderType = (global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.ColliderType)value;
        }

        // PORTED_RVA: 0x4b7aa8c
        // PORTED_RVA: 0x4b7aa94
        public float Offset
        {
            get => attackColliderOffset;
            set => attackColliderOffset = value;
        }

        // PORTED_RVA: 0x4b7aa9c
        private static int GetLayer(global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.ColliderType type) => (int)type;

        // PORTED_RVA: 0x4b7aaa0
        private float GetSegmentLength() => segmentLength > 0.01f ? segmentLength : 0.01f;

        // PORTED_RVA: 0x4b7aab4
        private void Start()
        {
            showGizmos = false;
            if (!HasAssignedColliderMesh())
            {
                GenerateAllMeshes();
            }
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                transform.GetChild(i).gameObject.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4b7ab4c
        private bool HasAssignedColliderMesh()
        {
            return TryGetComponent<global::UnityEngine.MeshCollider>(out global::UnityEngine.MeshCollider meshCollider) && meshCollider.sharedMesh != null;
        }

        // PORTED_RVA: 0x4b7b48c
        public global::UnityEngine.Splines.Spline[] GetSplineData()
        {
            global::System.Collections.Generic.List<global::UnityEngine.Splines.Spline> list = new global::System.Collections.Generic.List<global::UnityEngine.Splines.Spline>();
            foreach (global::UnityEngine.Splines.SplineContainer splineContainer in GetComponentsInChildren<global::UnityEngine.Splines.SplineContainer>(true))
            {
                for (int i = 0; i < splineContainer.Splines.Count; i++)
                {
                    list.Add(splineContainer.Splines[i]);
                }
            }
            return list.ToArray();
        }

        // PORTED_RVA: 0x4b7ac08
        [global::UnityEngine.ContextMenu("Перегенерировать стены (Regenerate Walls)")]
        public void GenerateAllMeshes()
        {
            ReleaseGeneratedMesh();
            gameObject.layer = GetLayer(colliderType);
            global::UnityEngine.Splines.SplineContainer[] componentsInChildren = GetComponentsInChildren<global::UnityEngine.Splines.SplineContainer>(true);
            if (generateFilledClosedMesh)
            {
                GenerateFilledClosedMesh(componentsInChildren);
                return;
            }
            global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.SplineJobData> list = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.SplineJobData>();
            int num = 0;
            int num2 = 0;
            int num3 = 0;
            foreach (global::UnityEngine.Splines.SplineContainer splineContainer in componentsInChildren)
            {
                for (int i = 0; i < splineContainer.Splines.Count; i++)
                {
                    global::UnityEngine.Splines.Spline spline = splineContainer.Splines[i];
                    float length = spline.GetLength();
                    global::System.Collections.Generic.List<float> list2 = BuildSampleTValues(spline);
                    if (list2.Count >= 2)
                    {
                        int num4 = list2.Count * 2;
                        int num5 = list2.Count * 6 - 6;
                        list.Add(new global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.SplineJobData
                        {
                            Spline = spline,
                            Transform = splineContainer.transform,
                            Length = length,
                            PointCount = list2.Count,
                            VertexBufferStart = num,
                            VertexBufferLength = num4,
                            IndexOffset = num3,
                            IndexBufferStart = num2,
                            IndexBufferLength = num5,
                            SampleTValues = list2
                        });
                        num3 += num4;
                        num += num4;
                        num2 += num5;
                    }
                }
            }
            global::Unity.Collections.NativeArray<global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.VertexData> nativeArray = new global::Unity.Collections.NativeArray<global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.VertexData>(num, global::Unity.Collections.Allocator.TempJob);
            global::Unity.Collections.NativeArray<int> nativeArray2 = new global::Unity.Collections.NativeArray<int>(num2, global::Unity.Collections.Allocator.TempJob);
            global::Unity.Collections.NativeArray<global::Unity.Jobs.JobHandle> jobs = new global::Unity.Collections.NativeArray<global::Unity.Jobs.JobHandle>(list.Count, global::Unity.Collections.Allocator.TempJob);
            global::Unity.Jobs.JobHandle jobHandle = default;
            for (int j = 0; j < list.Count; j++)
            {
                global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.SplineJobData splineJobData = list[j];
                global::Unity.Collections.NativeArray<global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.VertexData> nativeArray3 = GenerateWallMeshData(splineJobData.Spline, splineJobData.Transform, splineJobData.SampleTValues);
                global::Unity.Collections.NativeSlice<global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.VertexData> outputVertices = new global::Unity.Collections.NativeSlice<global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.VertexData>(nativeArray, splineJobData.VertexBufferStart, splineJobData.VertexBufferLength);
                global::Unity.Collections.NativeSlice<int> outputTriangles = new global::Unity.Collections.NativeSlice<int>(nativeArray2, splineJobData.IndexBufferStart, splineJobData.IndexBufferLength);
                global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.GenerateColliderJob jobData = new global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.GenerateColliderJob
                {
                    InputPoints = nativeArray3,
                    IndexOffset = splineJobData.IndexOffset,
                    ExecuteLimit = nativeArray3.Length - 1,
                    WallHeight = wallHeight,
                    OutputVertices = outputVertices,
                    OutputTriangles = outputTriangles
                };
                jobHandle = global::Unity.Jobs.IJobForExtensions.ScheduleParallel(jobData, nativeArray3.Length, 8, jobHandle);
                jobs[j] = nativeArray3.Dispose(jobHandle);
            }
            list.Clear();
            global::Unity.Jobs.JobHandle.CombineDependencies(jobs).Complete();
            global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
            mesh.name = "Collider Mesh";
            mesh.SetVertexBufferParams(num, global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.VertexData.Layout);
            mesh.SetIndexBufferParams(num2, global::UnityEngine.Rendering.IndexFormat.UInt32);
            mesh.SetVertexBufferData(nativeArray, 0, 0, num, 0, MeshUpdateFlags);
            mesh.SetIndexBufferData(nativeArray2, 0, 0, num2, MeshUpdateFlags);
            _subMeshDescriptor.indexCount = num2;
            mesh.SetSubMesh(0, _subMeshDescriptor, MeshUpdateFlags);
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();
            nativeArray.Dispose();
            nativeArray2.Dispose();
            jobs.Dispose();
            AssignGeneratedMesh(mesh);
        }

        // PORTED_RVA: 0x4b7b8a4
        private void GenerateFilledClosedMesh(global::UnityEngine.Splines.SplineContainer[] splineContainers)
        {
            global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
            global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
            foreach (global::UnityEngine.Splines.SplineContainer splineContainer in splineContainers)
            {
                for (int i = 0; i < splineContainer.Splines.Count; i++)
                {
                    global::UnityEngine.Splines.Spline spline = splineContainer.Splines[i];
                    if (!TryAppendFilledClosedSplineMesh(spline, splineContainer.transform, list, list2))
                    {
                        AppendWallMesh(spline, splineContainer.transform, list, list2);
                    }
                }
            }
            global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
            mesh.name = "Collider Mesh";
            mesh.SetVertices(list);
            mesh.SetTriangles(list2, 0);
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();
            AssignGeneratedMesh(mesh);
        }

        // PORTED_RVA: 0x4b7cacc
        private void AssignGeneratedMesh(global::UnityEngine.Mesh mesh)
        {
            if (!TryGetComponent<global::UnityEngine.MeshCollider>(out global::UnityEngine.MeshCollider meshCollider))
            {
                meshCollider = gameObject.AddComponent<global::UnityEngine.MeshCollider>();
            }
            meshCollider.sharedMesh = mesh;
            _generatedMesh = mesh;
        }

        // PORTED_RVA: 0x4b7d178
        private void AppendWallMesh(global::UnityEngine.Splines.Spline spline, global::UnityEngine.Transform splineTransform, global::System.Collections.Generic.List<global::UnityEngine.Vector3> vertices, global::System.Collections.Generic.List<int> triangles)
        {
            if (spline.GetLength() < 0.01f)
            {
                return;
            }
            global::System.Collections.Generic.List<float> list = BuildSampleTValues(spline);
            if (list.Count < 2)
            {
                return;
            }
            global::Unity.Collections.NativeArray<global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.VertexData> nativeArray = GenerateWallMeshData(spline, splineTransform, list);
            int num = vertices.Count;
            int length = nativeArray.Length;
            for (int i = 0; i < length; i++)
            {
                global::UnityEngine.Vector3 position = nativeArray[i].Position;
                vertices.Add(position);
                vertices.Add(position + global::UnityEngine.Vector3.up * wallHeight);
            }
            for (int j = 0; j < length - 1; j++)
            {
                triangles.Add(num);
                triangles.Add(num + 1);
                triangles.Add(num + 2);
                triangles.Add(num + 2);
                triangles.Add(num + 1);
                triangles.Add(num + 3);
                num += 2;
            }
            nativeArray.Dispose();
        }

        // PORTED_RVA: 0x4b7cb8c
        private bool TryAppendFilledClosedSplineMesh(global::UnityEngine.Splines.Spline spline, global::UnityEngine.Transform splineTransform, global::System.Collections.Generic.List<global::UnityEngine.Vector3> vertices, global::System.Collections.Generic.List<int> triangles)
        {
            if (!spline.Closed || spline.GetLength() < 0.01f)
            {
                return false;
            }
            global::System.Collections.Generic.List<float> list = BuildSampleTValues(spline, false, 3);
            if (list.Count < 3)
            {
                return false;
            }
            global::System.Collections.Generic.List<global::UnityEngine.Vector3> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>(list.Count);
            global::UnityEngine.Matrix4x4 matrix4x = transform.worldToLocalMatrix * splineTransform.localToWorldMatrix;
            float num = colliderType == global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.ColliderType.AttackCollider ? attackColliderOffset : 0f;
            for (int i = 0; i < list.Count; i++)
            {
                global::UnityEngine.Splines.SplineUtility.Evaluate(spline, list[i], out global::Unity.Mathematics.float3 posF, out global::Unity.Mathematics.float3 tangentF, out _);
                global::UnityEngine.Vector3 vector = matrix4x.MultiplyPoint3x4(posF);
                if (global::UnityEngine.Mathf.Abs(num) > global::UnityEngine.Mathf.Epsilon)
                {
                    global::UnityEngine.Vector3 vector2 = matrix4x.MultiplyVector(tangentF);
                    if (vector2.sqrMagnitude > global::UnityEngine.Mathf.Epsilon)
                    {
                        global::UnityEngine.Vector3 normalized = global::UnityEngine.Vector3.Cross(vector2.normalized, global::UnityEngine.Vector3.up).normalized;
                        vector += normalized * num;
                    }
                }
                AddUniqueBoundaryPoint(list2, vector);
            }
            RemoveClosingDuplicate(list2);
            if (list2.Count < 3)
            {
                return false;
            }
            global::System.Collections.Generic.List<int> list3 = global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.SplineClosedMeshTriangulator.Triangulate(list2);
            if (list3.Count < 3)
            {
                return false;
            }
            AppendFilledClosedMesh(list2, list3, vertices, triangles);
            return true;
        }

        // PORTED_RVA: 0x4b7d8a0
        private void AppendFilledClosedMesh(global::System.Collections.Generic.List<global::UnityEngine.Vector3> boundary, global::System.Collections.Generic.List<int> capTriangles, global::System.Collections.Generic.List<global::UnityEngine.Vector3> vertices, global::System.Collections.Generic.List<int> triangles)
        {
            int count = boundary.Count;
            int count2 = vertices.Count;
            for (int i = 0; i < count; i++)
            {
                global::UnityEngine.Vector3 vector = boundary[i];
                vertices.Add(vector);
                vertices.Add(vector + global::UnityEngine.Vector3.up * wallHeight);
            }
            int num = count2;
            for (int j = 0; j < count; j++)
            {
                int num2 = count2 + ((j + 1) % count) * 2;
                triangles.Add(num);
                triangles.Add(num + 1);
                triangles.Add(num2);
                triangles.Add(num2);
                triangles.Add(num + 1);
                triangles.Add(num2 + 1);
                num += 2;
            }
            for (int k = 0; k < capTriangles.Count; k += 3)
            {
                AppendCapTriangles(boundary, capTriangles[k], capTriangles[k + 1], capTriangles[k + 2], count2, triangles);
            }
        }

        // PORTED_RVA: 0x4b7ddb4
        private void AppendCapTriangles(global::System.Collections.Generic.List<global::UnityEngine.Vector3> boundary, int a, int b, int c, int indexOffset, global::System.Collections.Generic.List<int> triangles)
        {
            int num = indexOffset + a * 2;
            int num2 = indexOffset + b * 2;
            int num3 = indexOffset + c * 2;
            global::UnityEngine.Vector3 vector = boundary[b] - boundary[a];
            global::UnityEngine.Vector3 vector2 = boundary[c] - boundary[a];
            if (vector.z * vector2.x - vector.x * vector2.z > 0f)
            {
                AddDoubleSidedTriangle(triangles, num + 1, num2 + 1, num3 + 1);
                AddDoubleSidedTriangle(triangles, num3, num2, num);
            }
            else
            {
                AddDoubleSidedTriangle(triangles, num3 + 1, num2 + 1, num + 1);
                AddDoubleSidedTriangle(triangles, num, num2, num3);
            }
        }

        // PORTED_RVA: 0x4b7df38
        private static void AddDoubleSidedTriangle(global::System.Collections.Generic.List<int> triangles, int a, int b, int c)
        {
            triangles.Add(a);
            triangles.Add(b);
            triangles.Add(c);
            triangles.Add(c);
            triangles.Add(b);
            triangles.Add(a);
        }

        // PORTED_RVA: 0x4b7d65c
        private static void AddUniqueBoundaryPoint(global::System.Collections.Generic.List<global::UnityEngine.Vector3> boundary, global::UnityEngine.Vector3 point)
        {
            if (boundary.Count == 0 || (boundary[boundary.Count - 1] - point).sqrMagnitude >= 0.0001f)
            {
                boundary.Add(point);
            }
        }

        // PORTED_RVA: 0x4b7d798
        private static void RemoveClosingDuplicate(global::System.Collections.Generic.List<global::UnityEngine.Vector3> boundary)
        {
            if (boundary.Count > 1 && (boundary[0] - boundary[boundary.Count - 1]).sqrMagnitude < 0.0001f)
            {
                boundary.RemoveAt(boundary.Count - 1);
            }
        }

        // PORTED_RVA: 0x4b7e1d0
        private void OnDestroy()
        {
            ReleaseGeneratedMesh();
        }

        // PORTED_RVA: 0x4b7b730
        private void ReleaseGeneratedMesh()
        {
            if (_generatedMesh != null)
            {
                if (TryGetComponent<global::UnityEngine.MeshCollider>(out global::UnityEngine.MeshCollider meshCollider) && meshCollider.sharedMesh == _generatedMesh)
                {
                    meshCollider.sharedMesh = null;
                }
                if (global::UnityEngine.Application.isPlaying)
                {
                    global::UnityEngine.Object.Destroy(_generatedMesh);
                }
                else
                {
                    global::UnityEngine.Object.DestroyImmediate(_generatedMesh);
                }
                _generatedMesh = null;
            }
        }

        // PORTED_RVA: 0x4b7c254
        private global::Unity.Collections.NativeArray<global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.VertexData> GenerateWallMeshData(global::UnityEngine.Splines.Spline spline, global::UnityEngine.Transform splineTransform, global::System.Collections.Generic.List<float> sampleTValues)
        {
            int count = sampleTValues.Count;
            global::Unity.Collections.NativeArray<global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.VertexData> result = new global::Unity.Collections.NativeArray<global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.VertexData>(count, global::Unity.Collections.Allocator.TempJob);
            if (count == 0)
            {
                return result;
            }
            global::UnityEngine.Matrix4x4 matrix4x = transform.worldToLocalMatrix * splineTransform.localToWorldMatrix;
            float num = colliderType == global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.ColliderType.AttackCollider ? attackColliderOffset : 0f;
            if (count == 1)
            {
                global::UnityEngine.Vector3 position = matrix4x.MultiplyPoint3x4(global::UnityEngine.Splines.SplineUtility.EvaluatePosition(spline, sampleTValues[0]));
                result[0] = new global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.VertexData(position, global::UnityEngine.Vector3.right);
                return result;
            }
            global::UnityEngine.Vector3 vector = matrix4x.MultiplyPoint3x4(global::UnityEngine.Splines.SplineUtility.EvaluatePosition(spline, sampleTValues[0]));
            global::UnityEngine.Vector3 vector2 = matrix4x.MultiplyPoint3x4(global::UnityEngine.Splines.SplineUtility.EvaluatePosition(spline, sampleTValues[1]));
            global::UnityEngine.Vector3 normalized = global::UnityEngine.Vector3.Cross((vector2 - vector).normalized, global::UnityEngine.Vector3.up).normalized;
            result[0] = new global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.VertexData(vector + normalized * num, normalized);
            for (int i = 1; i < count; i++)
            {
                global::UnityEngine.Vector3 vector3 = matrix4x.MultiplyPoint3x4(global::UnityEngine.Splines.SplineUtility.EvaluatePosition(spline, sampleTValues[i]));
                global::UnityEngine.Vector3 vector4 = matrix4x.MultiplyPoint3x4(global::UnityEngine.Splines.SplineUtility.EvaluatePosition(spline, sampleTValues[i - 1]));
                global::UnityEngine.Vector3 normalized2 = global::UnityEngine.Vector3.Cross((vector3 - vector4).normalized, global::UnityEngine.Vector3.up).normalized;
                result[i] = new global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.VertexData(vector3 + normalized2 * num, normalized2);
            }
            return result;
        }

        // PORTED_RVA: 0x4b7bbbc
        private global::System.Collections.Generic.List<float> BuildSampleTValues(global::UnityEngine.Splines.Spline spline, bool includeEnd = true, int minPointCount = 2)
        {
            float num = segmentLength;
            float length = spline.GetLength();
            int count = spline.Count;
            global::System.Collections.Generic.List<float> list = new global::System.Collections.Generic.List<float>();
            if (length < 0.01f || count < 2)
            {
                return list;
            }
            global::System.Collections.Generic.List<float> list2 = new global::System.Collections.Generic.List<float>();
            list2.Add(0f);
            global::System.Collections.Generic.List<int> list3 = new global::System.Collections.Generic.List<int>();
            list3.Add(0);
            for (int i = 1; i < count; i++)
            {
                if (IsSharpKnot(spline, i))
                {
                    float knotTValue = GetKnotTValue(spline, i);
                    if (knotTValue > 0.0001f && knotTValue < 0.9999f)
                    {
                        list2.Add(knotTValue);
                        list3.Add(i);
                    }
                }
            }
            list2.Add(1f);
            list3.Add(spline.Closed ? count : count - 1);
            global::System.Collections.Generic.List<float> list4 = new global::System.Collections.Generic.List<float>();
            for (int j = 0; j < list2.Count - 1; j++)
            {
                float num2 = list2[j];
                float num3 = list2[j + 1] - num2;
                if (num3 >= 0.0001f)
                {
                    int num4 = IsLinearSegment(spline, list3[j], list3[j + 1], count) ? 1 : global::UnityEngine.Mathf.Max(1, global::UnityEngine.Mathf.CeilToInt(length * num3 / num));
                    for (int k = 0; k < num4; k++)
                    {
                        list4.Add(num2 + num3 * global::UnityEngine.Mathf.Clamp01((float)k / num4));
                    }
                }
            }
            if (includeEnd)
            {
                list4.Add(1f);
            }
            if (list4.Count < minPointCount)
            {
                RebuildUniformSampleTValues(list4, minPointCount, includeEnd);
            }
            return list4;
        }

        // PORTED_RVA: 0x4b7e3c4
        private static void RebuildUniformSampleTValues(global::System.Collections.Generic.List<float> result, int pointCount, bool includeEnd)
        {
            result.Clear();
            float num = includeEnd ? global::UnityEngine.Mathf.Max(1f, pointCount - 1) : global::UnityEngine.Mathf.Max(1f, pointCount);
            for (int i = 0; i < pointCount; i++)
            {
                result.Add(i / num);
            }
        }

        // PORTED_RVA: 0x4b7e1d4
        private static bool IsSharpKnot(global::UnityEngine.Splines.Spline spline, int index)
        {
            return index >= 0 && index < spline.Count && spline.GetTangentMode(index) == global::UnityEngine.Splines.TangentMode.Linear;
        }

        // PORTED_RVA: 0x4b7e2f8
        private bool IsLinearSegment(global::UnityEngine.Splines.Spline spline, int knot0, int knot1, int knotCount)
        {
            if (knot1 - knot0 != 1 || !optimizeLinearSegments)
            {
                return false;
            }
            return IsSharpKnot(spline, knot0 % knotCount) && IsSharpKnot(spline, knot1 % knotCount);
        }

        // PORTED_RVA: 0x4b7e230
        private static float GetKnotTValue(global::UnityEngine.Splines.Spline spline, int knotIndex)
        {
            if (knotIndex <= 0)
            {
                return 0f;
            }
            float length = spline.GetLength();
            if (length <= 0.0001f)
            {
                return 0f;
            }
            float num = 0f;
            int num2 = global::UnityEngine.Mathf.Min(knotIndex, spline.Count - 1);
            for (int i = 0; i < num2; i++)
            {
                num += spline.GetCurveLength(i);
            }
            return global::UnityEngine.Mathf.Clamp01(num / length);
        }

        // PORTED_RVA: 0x4b7e4d8
        public SplineWallGenerator()
        {
        }
    }
}
