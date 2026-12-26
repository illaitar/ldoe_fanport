// PORTED_CLASS: Terrain.InfiniteTerrainChunks
namespace Terrain
{
    public class InfiniteTerrainChunks : global::System.IDisposable
    {
        private struct VertexData
        {
            public global::UnityEngine.Vector3 Position;
        }

        private struct ChunkMeshData
        {
            public global::Unity.Collections.NativeArray<global::Terrain.InfiniteTerrainChunks.VertexData> vertices;

            // PORTED_RVA: 0x511552c
            public void Dispose()
            {
                if (vertices.IsCreated)
                {
                    vertices.Dispose();
                }
            }
        }

        [global::Unity.Burst.BurstCompileAttribute]
        private struct JobGenerateChunkMesh : global::Unity.Jobs.IJobParallelFor
        {
            [global::Unity.Collections.ReadOnlyAttribute]
            public global::Unity.Collections.NativeArray<global::UnityEngine.Vector2Int> Input;
            [global::Unity.Collections.ReadOnlyAttribute]
            public global::Unity.Collections.NativeArray<sbyte> VertexOffsets;
            [global::Unity.Collections.ReadOnlyAttribute]
            public global::Unity.Collections.NativeArray<global::UnityEngine.Color32> WobbleMap;
            [global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
            public global::Unity.Collections.NativeArray<global::Terrain.InfiniteTerrainChunks.VertexData> OutputVerts;
            public float WobbleMaxValue;
            public float MaxHeight;
            public int ChunkResolution;
            public global::UnityEngine.Vector2Int TerrainSize;
            public int ChunkSize;
            public float HeightStep;
            public int VerticesPerAxis;
            public int VerticesPerChunk;

            // PORTED_RVA: 0x51168f8
            public void Execute(int index)
            {
                global::UnityEngine.Vector2Int chunkIndex = Input[index];
                global::UnityEngine.Vector3 offset = global::UnityEngine.Vector3.zero;
                float step = (float)ChunkSize / ChunkResolution;
                int baseVert = VerticesPerChunk * index;
                int rowOffset = 0;
                for (int z = 0; z < VerticesPerAxis; z++)
                {
                    for (int x = 0; x < VerticesPerAxis; x++)
                    {
                        GetDataForVertex(chunkIndex, x, z, step, out offset);
                        OutputVerts[baseVert + rowOffset + x] = new global::Terrain.InfiniteTerrainChunks.VertexData
                        {
                            Position = new global::UnityEngine.Vector3(
                                step * x + ChunkSize * chunkIndex.x + offset.x,
                                offset.y,
                                step * z + ChunkSize * chunkIndex.y + offset.z)
                        };
                    }
                    rowOffset += VerticesPerAxis;
                }
            }

            // PORTED_RVA: 0x5116a70
            private void GetDataForVertex(global::UnityEngine.Vector2Int chunkIndex, int x, int z, float step, out global::UnityEngine.Vector3 offset)
            {
                int totalX = ChunkResolution * TerrainSize.x;
                int maxZ = ChunkResolution * TerrainSize.y - 1;
                int gx = global::UnityEngine.Mathf.Min(totalX - 1, x + ChunkResolution * (chunkIndex.x + (TerrainSize.x >> 1)));
                int gz = global::UnityEngine.Mathf.Min(maxZ, z + (chunkIndex.y + (TerrainSize.y >> 1)) * ChunkResolution);
                int idx = global::UnityEngine.Mathf.Clamp(gx + totalX * gz, 0, VertexOffsets.Length - 1);
                float height = VertexOffsets[idx] * HeightStep;
                offset = global::UnityEngine.Vector3.zero;
                float t = global::UnityEngine.Mathf.Abs(height / MaxHeight);
                float amp = WobbleMaxValue * step * global::UnityEngine.Mathf.Sin(t * global::UnityEngine.Mathf.PI);
                global::UnityEngine.Color32 wobble = WobbleMap[idx % WobbleMap.Length];
                float r = (wobble.r / 255f) * 2f - 1f;
                float b = (wobble.b / 255f) * 2f - 1f;
                float ct = global::UnityEngine.Mathf.Min(t, 1f);
                if (height > 0f)
                {
                    float g = (wobble.g / 255f) * 2f - 1f;
                    float a = (wobble.a / 255f) * 2f - 1f;
                    offset.x = amp * (b + ct * (r - b));
                    offset.y = height;
                    offset.z = amp * (a + ct * (g - a));
                }
                else
                {
                    float w = amp * (r + ct * (b - r));
                    offset.x = w;
                    offset.y = height;
                    offset.z = w;
                }
            }
        }

        public struct QuantizedVertexKey : global::System.IEquatable<global::Terrain.InfiniteTerrainChunks.QuantizedVertexKey>
        {
            private readonly int _x;
            private readonly int _y;
            private readonly int _z;

            // PORTED_RVA: 0x5116c58
            public QuantizedVertexKey(global::Unity.Mathematics.float3 v, float precision = 0.0001f)
            {
                float inv = 1f / precision;
                _x = global::UnityEngine.Mathf.RoundToInt(v.x * inv);
                _y = global::UnityEngine.Mathf.RoundToInt(v.y * inv);
                _z = global::UnityEngine.Mathf.RoundToInt(v.z * inv);
            }

            // PORTED_RVA: 0x5116edc
            public bool Equals(global::Terrain.InfiniteTerrainChunks.QuantizedVertexKey other)
            {
                return _x == other._x && _y == other._y && _z == other._z;
            }

            // PORTED_RVA: 0x5116f10
            public override bool Equals(object obj)
            {
                return obj is global::Terrain.InfiniteTerrainChunks.QuantizedVertexKey other && Equals(other);
            }

            // PORTED_RVA: 0x5116fa8
            public override int GetHashCode()
            {
                return (_x * 73856093) ^ (_y * 19349663) ^ (_z * 83492791);
            }
        }

        [global::Unity.Burst.BurstCompileAttribute]
        private struct RemapJob : global::Unity.Jobs.IJobParallelFor
        {
            [global::Unity.Collections.ReadOnlyAttribute]
            public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> vertices;
            [global::Unity.Collections.ReadOnlyAttribute]
            public global::Unity.Collections.NativeArray<int> inputIndices;
            public global::Unity.Collections.NativeParallelHashMap<global::Terrain.InfiniteTerrainChunks.QuantizedVertexKey, int>.ParallelWriter vertexMap;
            public global::Unity.Collections.NativeArray<int> outputIndices;
            public float precision;

            // PORTED_RVA: 0x543c1bc
            public void Execute(int i)
            {
                int idx = inputIndices[i];
                global::Terrain.InfiniteTerrainChunks.QuantizedVertexKey key =
                    new global::Terrain.InfiniteTerrainChunks.QuantizedVertexKey(vertices[idx], precision);
                vertexMap.TryAdd(key, idx);
                outputIndices[i] = idx;
            }
        }

        [global::Unity.Burst.BurstCompileAttribute]
        private struct RemapFinalizeJob : global::Unity.Jobs.IJobParallelFor
        {
            [global::Unity.Collections.ReadOnlyAttribute]
            public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> vertices;
            [global::Unity.Collections.ReadOnlyAttribute]
            public global::Unity.Collections.NativeArray<int> inputIndices;
            [global::Unity.Collections.ReadOnlyAttribute]
            public global::Unity.Collections.NativeParallelHashMap<global::Terrain.InfiniteTerrainChunks.QuantizedVertexKey, int> vertexMap;
            public global::Unity.Collections.NativeArray<int> outputIndices;
            public float precision;

            // PORTED_RVA: 0x543c264
            public void Execute(int i)
            {
                int idx = inputIndices[i];
                global::Terrain.InfiniteTerrainChunks.QuantizedVertexKey key =
                    new global::Terrain.InfiniteTerrainChunks.QuantizedVertexKey(vertices[idx], precision);
                outputIndices[i] = vertexMap.TryGetValue(key, out int mapped) ? mapped : idx;
            }
        }

        public readonly global::UnityEngine.Camera TargetCamera;
        private float _frustrumExpansion;
        private int _chunkResolution;
        private int _chunkSize;
        private global::UnityEngine.Mesh _mesh;
        private global::UnityEngine.Vector2Int _terrainSize;
        private int[] _previousChunkIds;
        private int _previousChunkIdsLen;
        private global::System.Collections.Generic.Dictionary<int, global::Terrain.InfiniteTerrainChunks.ChunkMeshData> _chunks =
            new global::System.Collections.Generic.Dictionary<int, global::Terrain.InfiniteTerrainChunks.ChunkMeshData>();
        private global::System.Collections.Generic.Dictionary<global::UnityEngine.Vector3, int> _vertexMap;
        private global::System.Collections.Generic.List<global::UnityEngine.Vector3> _uniqueVertices;
        private global::UnityEngine.Vector2 _minCorner;
        private global::UnityEngine.Vector2 _maxCorner;
        private global::UnityEngine.Vector2Int _minIndex;
        private global::UnityEngine.Vector2Int _maxIndex;
        private int _totalChunks;
        private bool _isNeedUpdate;
        private readonly int _vertsPerChunk;
        private readonly int _indicesPerChunk;
        private readonly global::UnityEngine.Vector3[] _corners = new global::UnityEngine.Vector3[4];
        private readonly global::UnityEngine.Vector3[] _frustrumCorners = new global::UnityEngine.Vector3[4];
        private global::Unity.Collections.NativeArray<sbyte> _vertexHeights;
        private float _wobbleMaxValue;
        private float _maxHeight;
        private global::Unity.Collections.NativeArray<global::UnityEngine.Color32> _wobbleMap;
        private readonly global::UnityEngine.Rendering.SubMeshDescriptor _subMeshDescriptor =
            new global::UnityEngine.Rendering.SubMeshDescriptor(0, 0, global::UnityEngine.MeshTopology.Triangles);
        private const global::UnityEngine.Rendering.MeshUpdateFlags MeshUpdateFlags = (global::UnityEngine.Rendering.MeshUpdateFlags)(15);
        // PORTED_RVA: 0x5116838
        private static global::UnityEngine.Rendering.VertexAttributeDescriptor[] _vertexLayout =
            new global::UnityEngine.Rendering.VertexAttributeDescriptor[]
            {
                new global::UnityEngine.Rendering.VertexAttributeDescriptor(
                    global::UnityEngine.Rendering.VertexAttribute.Position,
                    global::UnityEngine.Rendering.VertexAttributeFormat.Float32,
                    3,
                    0)
            };
        private global::System.Collections.Generic.List<global::UnityEngine.Vector2Int> _newIds =
            new global::System.Collections.Generic.List<global::UnityEngine.Vector2Int>(64);
        private readonly global::System.Collections.Generic.HashSet<int> _removeIds =
            new global::System.Collections.Generic.HashSet<int>(64);
        private global::Unity.Collections.NativeArray<global::UnityEngine.Vector2Int> _jobInputIds;
        private global::Unity.Collections.NativeArray<global::Terrain.InfiniteTerrainChunks.VertexData> _jobVertexBuffer;
        private global::Unity.Collections.NativeArray<int> _IndexBuffer;
        private global::Terrain.InfiniteTerrainChunks.JobGenerateChunkMesh _chunkGeneratorJob;
        private global::Unity.Jobs.JobHandle _meshJobHandle;
        private bool _jobScheduled;
        private sbyte[] _heightMap;
        private float _heightStep;
        private global::UnityEngine.Vector2Int _bottomLeftCorner;

        public global::UnityEngine.Mesh Mesh
        {
            // PORTED_RVA: 0x51130c8
            get => _mesh;
        }

        // PORTED_RVA: 0x51130d0
        public InfiniteTerrainChunks(global::UnityEngine.Camera camera, global::UnityEngine.Vector2Int terrainResolution, int chunkSize, int chunkResolution, sbyte[] heightMap, global::UnityEngine.Texture2D wobbleMap, float heightStep = 0.05f, float wobbleMaxValue = 1f, float frustrumExpansion = 1f, int divider = 10)
        {
            TargetCamera = camera;
            _frustrumExpansion = frustrumExpansion;
            _terrainSize = terrainResolution;
            _bottomLeftCorner = new global::UnityEngine.Vector2Int(-(terrainResolution.x / 2), -(terrainResolution.y / 2));
            int res = chunkResolution + (chunkResolution & 1);
            int vertsPerAxis = res + 1;
            _chunkResolution = res;
            _chunkSize = chunkSize;
            _vertsPerChunk = vertsPerAxis * vertsPerAxis;
            _indicesPerChunk = res * res * 6;
            _mesh = new global::UnityEngine.Mesh
            {
                indexFormat = global::UnityEngine.Rendering.IndexFormat.UInt32
            };
            _wobbleMap = wobbleMap.GetPixelData<global::UnityEngine.Color32>(0);
            _vertexHeights = new global::Unity.Collections.NativeArray<sbyte>(
                terrainResolution.x * terrainResolution.y * (chunkResolution + 1) * (chunkResolution + 1),
                global::Unity.Collections.Allocator.Persistent);
            _heightMap = heightMap;
            _heightStep = heightStep;
            _maxHeight = heightStep * 127f;
            RecalcMaps(0.3f, new global::UnityEngine.Vector2Int(terrainResolution.x * divider, terrainResolution.y * divider));
            _wobbleMaxValue = wobbleMaxValue;
            _IndexBuffer = new global::Unity.Collections.NativeArray<int>(_indicesPerChunk * 56, global::Unity.Collections.Allocator.Persistent);
            int idx = 0;
            for (int c = 0; c < 56; c++)
            {
                int vertOffset = c * _vertsPerChunk;
                for (int z = 0; z < _chunkResolution; z++)
                {
                    for (int x = 0; x < _chunkResolution; x++)
                    {
                        int i0 = vertOffset + z * (_chunkResolution + 1) + x;
                        int i1 = i0 + vertsPerAxis;
                        if ((z & 1) == 0)
                        {
                            _IndexBuffer[idx] = i0;
                            _IndexBuffer[idx + 1] = i1;
                            _IndexBuffer[idx + 2] = i0 + 1;
                            _IndexBuffer[idx + 3] = i0 + 1;
                            _IndexBuffer[idx + 4] = i1;
                            _IndexBuffer[idx + 5] = i1 + 1;
                        }
                        else
                        {
                            _IndexBuffer[idx] = i0;
                            _IndexBuffer[idx + 1] = i1;
                            _IndexBuffer[idx + 2] = i1 + 1;
                            _IndexBuffer[idx + 3] = i0;
                            _IndexBuffer[idx + 4] = i1 + 1;
                            _IndexBuffer[idx + 5] = i0 + 1;
                        }
                        idx += 6;
                    }
                }
            }
        }

        // PORTED_RVA: 0x5113598
        public void RecalcMaps(float weight, global::UnityEngine.Vector2Int sourceSize, int margin = 0)
        {
            global::Unity.Collections.NativeArray<sbyte> temp = new global::Unity.Collections.NativeArray<sbyte>(_vertexHeights.Length, global::Unity.Collections.Allocator.Temp);
            int dstWidth = _terrainSize.x * _chunkResolution;
            int dstHeight = _terrainSize.y * _chunkResolution;
            int innerWidth = dstWidth - margin * 2;
            int innerHeight = dstHeight - margin * 2;
            for (int y = margin; y < dstHeight - margin; y++)
            {
                float sy = ((float)sourceSize.y / innerHeight) * (y - margin) - 0.5f;
                int y0 = global::UnityEngine.Mathf.FloorToInt(sy);
                int y1 = global::System.Math.Min(y0 + 1, sourceSize.y - 1);
                y0 = global::System.Math.Max(0, y0);
                float ty = sy - y0;
                for (int x = margin; x < dstWidth - margin; x++)
                {
                    float sx = ((float)sourceSize.x / innerWidth) * (x - margin) - 0.5f;
                    int x0 = global::UnityEngine.Mathf.FloorToInt(sx);
                    int x1 = global::System.Math.Min(x0 + 1, sourceSize.x - 1);
                    x0 = global::System.Math.Max(0, x0);
                    float tx = sx - x0;
                    sbyte h00 = _heightMap[x0 + y0 * sourceSize.x];
                    sbyte h10 = _heightMap[x1 + y0 * sourceSize.x];
                    sbyte h01 = _heightMap[x0 + y1 * sourceSize.x];
                    sbyte h11 = _heightMap[x1 + y1 * sourceSize.x];
                    float row0 = h00 + tx * (h10 - h00);
                    float row1 = h01 + tx * (h11 - h01);
                    float h = row0 + ty * (row1 - row0);
                    temp[x + y * dstWidth] = (sbyte)global::UnityEngine.Mathf.RoundToInt(h);
                }
            }
            for (int m = 0; m < margin; m++)
            {
                int topSrc = margin * dstWidth;
                int botSrc = (dstHeight - 1 - margin) * dstWidth;
                int topDst = m * dstWidth;
                int botDst = (dstHeight - 1 - m) * dstWidth;
                for (int x = 0; x < dstWidth; x++)
                {
                    temp[topDst + x] = temp[topSrc + x];
                    temp[botDst + x] = temp[botSrc + x];
                }
            }
            for (int y = 0; y < dstHeight; y++)
            {
                int row = y * dstWidth;
                for (int m = 0; m < margin; m++)
                {
                    temp[row + m] = temp[row + margin];
                    temp[row + dstWidth - 1 - m] = temp[row + dstWidth - 1 - margin];
                }
            }
            for (int y = 0; y < dstHeight; y++)
            {
                int row = y * dstWidth;
                for (int x = 0; x < dstWidth; x++)
                {
                    int idx = row + x;
                    float c = temp[idx];
                    float l = x > 0 ? temp[idx - 1] : c;
                    float r = x < dstWidth - 1 ? temp[idx + 1] : c;
                    float d = y > 0 ? temp[idx - dstWidth] : c;
                    float u = y < dstHeight - 1 ? temp[idx + dstWidth] : c;
                    float smoothed = c * weight + (1f - weight) * (l + r + d + u) * 0.25f;
                    _vertexHeights[idx] = (sbyte)global::UnityEngine.Mathf.RoundToInt(smoothed);
                }
            }
            temp.Dispose();
            _isNeedUpdate = true;
        }

        // PORTED_RVA: 0x5113bc4
        public void GenerateTerrain()
        {
            UpdateFrustumCorners(TargetCamera, 0f);
            UpdateViewMinMax();
            if (_jobScheduled && _meshJobHandle.IsCompleted)
            {
                _meshJobHandle.Complete();
                ApplyJobMeshData();
                _jobScheduled = false;
            }
            if (_isNeedUpdate)
            {
                UpdateMesh();
            }
        }

        // PORTED_RVA: 0x5113c2c
        private void UpdateFrustumCorners(global::UnityEngine.Camera cam, float targetY = 0f)
        {
            global::UnityEngine.Vector3 pos = cam.transform.position;
            global::UnityEngine.Vector3 forward = cam.transform.forward;
            global::UnityEngine.Vector3 right = cam.transform.right;
            global::UnityEngine.Vector3 up = cam.transform.up;
            float height = 2f * global::UnityEngine.Mathf.Tan(cam.fieldOfView * global::UnityEngine.Mathf.Deg2Rad * 0.5f);
            float halfHeight = height * 0.5f;
            float halfWidth = height * cam.aspect * 0.5f;
            global::UnityEngine.Vector3 center = pos + forward;
            _corners[0] = center + up * halfHeight - right * halfWidth;
            _corners[1] = center + up * halfHeight + right * halfWidth;
            _corners[2] = center - up * halfHeight + right * halfWidth;
            _corners[3] = center - up * halfHeight - right * halfWidth;
            for (int i = 0; i < 4; i++)
            {
                global::UnityEngine.Vector3 dir = (_corners[i] - pos).normalized;
                float t = (targetY - pos.y) / (_corners[i].y - pos.y);
                _frustrumCorners[i] = pos + dir * t;
            }
        }

        // PORTED_RVA: 0x511429c
        private void UpdateViewMinMax()
        {
            _minCorner = new global::UnityEngine.Vector2(float.MaxValue, float.MaxValue);
            _maxCorner = new global::UnityEngine.Vector2(float.MinValue, float.MinValue);
            for (int i = 0; i < 4; i++)
            {
                global::UnityEngine.Vector3 corner = _frustrumCorners[i];
                _minCorner.x = global::UnityEngine.Mathf.Min(_minCorner.x, corner.x - _frustrumExpansion);
                _minCorner.y = global::UnityEngine.Mathf.Min(_minCorner.y, corner.z - _frustrumExpansion);
                _maxCorner.x = global::UnityEngine.Mathf.Max(_maxCorner.x, corner.x + _frustrumExpansion);
                _maxCorner.y = global::UnityEngine.Mathf.Max(_maxCorner.y, corner.z + _frustrumExpansion);
            }
            global::UnityEngine.Vector2Int newMin = new global::UnityEngine.Vector2Int(
                global::UnityEngine.Mathf.FloorToInt(_minCorner.x / _chunkSize),
                global::UnityEngine.Mathf.FloorToInt(_minCorner.y / _chunkSize));
            global::UnityEngine.Vector2Int newMax = new global::UnityEngine.Vector2Int(
                global::UnityEngine.Mathf.FloorToInt(_maxCorner.x / _chunkSize),
                global::UnityEngine.Mathf.FloorToInt(_maxCorner.y / _chunkSize));
            _isNeedUpdate = newMin != _minIndex || newMax != _maxIndex;
            _minIndex = newMin;
            _maxIndex = newMax;
            _totalChunks = (_maxIndex.x - _minIndex.x + 1) * (_maxIndex.y - _minIndex.y + 1);
        }

        // PORTED_RVA: 0x5114534
        private void ApplyJobMeshData()
        {
            int vertsPerChunk = (_chunkResolution + 1) * (_chunkResolution + 1);
            for (int i = 0; i < _jobInputIds.Length; i++)
            {
                global::Unity.Collections.NativeArray<global::Terrain.InfiniteTerrainChunks.VertexData> verts =
                    new global::Unity.Collections.NativeArray<global::Terrain.InfiniteTerrainChunks.VertexData>(vertsPerChunk, global::Unity.Collections.Allocator.Persistent);
                global::Unity.Collections.NativeArray<global::Terrain.InfiniteTerrainChunks.VertexData>.Copy(_jobVertexBuffer, i * vertsPerChunk, verts, 0, vertsPerChunk);
                _chunks.Add(LinearChunkId(_jobInputIds[i]), new global::Terrain.InfiniteTerrainChunks.ChunkMeshData { vertices = verts });
            }
            _jobVertexBuffer.Dispose();
            _jobInputIds.Dispose();
            ApplyChunksToMesh();
        }

        // PORTED_RVA: 0x51146b0
        private void UpdateMesh()
        {
            global::System.Buffers.ArrayPool<int> pool = global::System.Buffers.ArrayPool<int>.Shared;
            int[] currentIds = pool.Rent(_totalChunks);
            if (_previousChunkIds != null && _previousChunkIdsLen > 0)
            {
                for (int i = 0; i < _previousChunkIdsLen; i++)
                {
                    _removeIds.Add(_previousChunkIds[i]);
                }
            }
            int count = 0;
            for (int x = _minIndex.x; x <= _maxIndex.x; x++)
            {
                for (int y = _minIndex.y; y <= _maxIndex.y; y++)
                {
                    global::UnityEngine.Vector2Int chunkIdx = new global::UnityEngine.Vector2Int(x, y);
                    int id = LinearChunkId(chunkIdx);
                    currentIds[count++] = id;
                    if (_chunks.ContainsKey(id))
                    {
                        _removeIds.Remove(id);
                    }
                    else
                    {
                        _newIds.Add(chunkIdx);
                    }
                }
            }
            bool unchanged = count == _previousChunkIdsLen &&
                global::System.MemoryExtensions.SequenceEqual(
                    new global::System.ReadOnlySpan<int>(currentIds, 0, count),
                    new global::System.ReadOnlySpan<int>(_previousChunkIds, 0, _previousChunkIdsLen));
            if (!unchanged)
            {
                int newCount = _newIds.Count;
                if (!_jobInputIds.IsCreated || _jobInputIds.Length != newCount)
                {
                    _jobInputIds = new global::Unity.Collections.NativeArray<global::UnityEngine.Vector2Int>(
                        newCount,
                        global::Unity.Collections.Allocator.TempJob,
                        global::Unity.Collections.NativeArrayOptions.UninitializedMemory);
                }
                for (int i = 0; i < newCount; i++)
                {
                    _jobInputIds[i] = _newIds[i];
                }
                _jobVertexBuffer = new global::Unity.Collections.NativeArray<global::Terrain.InfiniteTerrainChunks.VertexData>(
                    _vertsPerChunk * newCount,
                    global::Unity.Collections.Allocator.Persistent);
                foreach (int removeId in _removeIds)
                {
                    _chunks[removeId].Dispose();
                    _chunks.Remove(removeId);
                }
                if (_previousChunkIds != null)
                {
                    pool.Return(_previousChunkIds, false);
                }
                _previousChunkIds = currentIds;
                _previousChunkIdsLen = count;
                if (!_jobScheduled)
                {
                    _chunkGeneratorJob = new global::Terrain.InfiniteTerrainChunks.JobGenerateChunkMesh
                    {
                        Input = _jobInputIds,
                        VertexOffsets = _vertexHeights,
                        WobbleMap = _wobbleMap,
                        OutputVerts = _jobVertexBuffer,
                        WobbleMaxValue = _wobbleMaxValue,
                        MaxHeight = _maxHeight,
                        ChunkResolution = _chunkResolution,
                        TerrainSize = _terrainSize,
                        ChunkSize = _chunkSize,
                        HeightStep = _heightStep,
                        VerticesPerAxis = _chunkResolution + 1,
                        VerticesPerChunk = _vertsPerChunk
                    };
                    _meshJobHandle = global::Unity.Jobs.IJobParallelForExtensions.Schedule(_chunkGeneratorJob, newCount, 8);
                    _jobScheduled = true;
                }
                _newIds.Clear();
            }
            _removeIds.Clear();
        }

        // PORTED_RVA: 0x5114e78
        private int LinearChunkId(global::UnityEngine.Vector2Int chunkIndex)
        {
            return (chunkIndex.x + _bottomLeftCorner.x) + _terrainSize.x * (chunkIndex.y + _bottomLeftCorner.y);
        }

        // PORTED_RVA: 0x5114e9c
        private void ApplyChunksToMesh()
        {
            int totalVerts = _chunks.Count * _vertsPerChunk;
            int totalIndices = _chunks.Count * _indicesPerChunk;
            _mesh.SetVertexBufferParams(totalVerts, _vertexLayout);
            _mesh.SetIndexBufferParams(totalIndices, global::UnityEngine.Rendering.IndexFormat.UInt32);
            int vertOffset = 0;
            foreach (global::Terrain.InfiniteTerrainChunks.ChunkMeshData chunk in _chunks.Values)
            {
                _mesh.SetVertexBufferData(chunk.vertices, 0, vertOffset, _vertsPerChunk, 0, MeshUpdateFlags);
                vertOffset += _vertsPerChunk;
            }
            global::Unity.Collections.NativeArray<int> inputIndices = new global::Unity.Collections.NativeArray<int>(
                totalIndices,
                global::Unity.Collections.Allocator.TempJob,
                global::Unity.Collections.NativeArrayOptions.UninitializedMemory);
            global::Unity.Collections.NativeArray<int>.Copy(_IndexBuffer, inputIndices, totalIndices);
            global::System.Collections.Generic.List<global::UnityEngine.Vector3> vertList =
                global::UnityEngine.Pool.CollectionPool<global::System.Collections.Generic.List<global::UnityEngine.Vector3>, global::UnityEngine.Vector3>.Get();
            vertList.Capacity = totalVerts;
            _mesh.GetVertices(vertList);
            global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> vertices =
                new global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3>(vertList.Count, global::Unity.Collections.Allocator.TempJob);
            for (int i = 0; i < vertList.Count; i++)
            {
                vertices[i] = vertList[i];
            }
            global::Unity.Collections.NativeParallelHashMap<global::Terrain.InfiniteTerrainChunks.QuantizedVertexKey, int> vertexMap =
                new global::Unity.Collections.NativeParallelHashMap<global::Terrain.InfiniteTerrainChunks.QuantizedVertexKey, int>(totalVerts, global::Unity.Collections.Allocator.TempJob);
            global::Unity.Collections.NativeArray<int> outputIndices =
                new global::Unity.Collections.NativeArray<int>(totalIndices, global::Unity.Collections.Allocator.TempJob);
            global::Terrain.InfiniteTerrainChunks.RemapJob remapJob = new global::Terrain.InfiniteTerrainChunks.RemapJob
            {
                vertices = vertices,
                inputIndices = inputIndices,
                vertexMap = vertexMap.AsParallelWriter(),
                outputIndices = outputIndices,
                precision = 1e-5f
            };
            global::Unity.Jobs.JobHandle remapHandle = global::Unity.Jobs.IJobParallelForExtensions.Schedule(remapJob, totalIndices, 8);
            global::Terrain.InfiniteTerrainChunks.RemapFinalizeJob finalizeJob = new global::Terrain.InfiniteTerrainChunks.RemapFinalizeJob
            {
                vertices = vertices,
                inputIndices = inputIndices,
                vertexMap = vertexMap,
                outputIndices = outputIndices,
                precision = 1e-5f
            };
            global::Unity.Jobs.JobHandle finalizeHandle = global::Unity.Jobs.IJobParallelForExtensions.Schedule(finalizeJob, totalIndices, 8, remapHandle);
            finalizeHandle.Complete();
            _mesh.SetIndexBufferData(outputIndices, 0, 0, totalIndices, MeshUpdateFlags);
            global::UnityEngine.Rendering.SubMeshDescriptor subMesh = _subMeshDescriptor;
            subMesh.indexCount = totalIndices;
            _mesh.SetSubMesh(0, subMesh, MeshUpdateFlags);
            _mesh.RecalculateNormals();
            _mesh.bounds = new global::UnityEngine.Bounds(
                new global::UnityEngine.Vector3((_maxCorner.x + _minCorner.x) * 0.5f, 0f, (_maxCorner.y + _minCorner.y) * 0.5f),
                new global::UnityEngine.Vector3(_maxCorner.x - _minCorner.x, 0f, _maxCorner.y - _minCorner.y));
            inputIndices.Dispose();
            outputIndices.Dispose();
            vertices.Dispose();
            vertexMap.Dispose();
            global::UnityEngine.Pool.CollectionPool<global::System.Collections.Generic.List<global::UnityEngine.Vector3>, global::UnityEngine.Vector3>.Release(vertList);
        }

        // PORTED_RVA: 0x5115594
        public void Dispose()
        {
            if (_jobInputIds.IsCreated)
            {
                _jobInputIds.Dispose();
            }
            if (_jobVertexBuffer.IsCreated)
            {
                _jobVertexBuffer.Dispose();
            }
            if (_IndexBuffer.IsCreated)
            {
                _IndexBuffer.Dispose();
            }
            if (_vertexHeights.IsCreated)
            {
                _vertexHeights.Dispose();
            }
            if (_wobbleMap.IsCreated)
            {
                _wobbleMap.Dispose();
            }
            if (_chunks.Count > 0)
            {
                foreach (global::Terrain.InfiniteTerrainChunks.ChunkMeshData chunk in _chunks.Values)
                {
                    chunk.Dispose();
                }
                _chunks.Clear();
            }
            if (_mesh != null)
            {
                global::Location.GeneratorController.GeneratorController.SafeDestroy(_mesh);
                _mesh = null;
            }
        }

        // PORTED_RVA: 0x5115894
        public global::UnityEngine.Mesh[] ExportTerrain()
        {
            ExportTerrainChunks();
            return ApplyChunksToMeshEditor();
        }

        // PORTED_RVA: 0x5115fc4
        public global::UnityEngine.Mesh ExportCombinedTerrain(int lodStep = 1, global::System.Nullable<global::UnityEngine.Matrix4x4> worldToLocal = default)
        {
            ExportTerrainChunks();
            return ApplyChunksToCombinedMesh(lodStep, worldToLocal ?? global::UnityEngine.Matrix4x4.identity);
        }

        // PORTED_RVA: 0x51158ac
        private void ExportTerrainChunks()
        {
            if (_jobScheduled)
            {
                _meshJobHandle.Complete();
                ApplyJobMeshData();
                _jobScheduled = false;
            }
            _minIndex = new global::UnityEngine.Vector2Int(-(_terrainSize.x / 2), -(_terrainSize.y / 2));
            global::UnityEngine.Vector2Int max = _terrainSize - global::UnityEngine.Vector2Int.one;
            _previousChunkIdsLen = 0;
            _maxIndex = new global::UnityEngine.Vector2Int(max.x / 2, max.y / 2);
            _totalChunks = (_maxIndex.x - _minIndex.x + 1) * (_maxIndex.y - _minIndex.y + 1);
            UpdateMesh();
            _meshJobHandle.Complete();
            _jobScheduled = false;
            int vertsPerChunk = (_chunkResolution + 1) * (_chunkResolution + 1);
            for (int i = 0; i < _jobInputIds.Length; i++)
            {
                global::Unity.Collections.NativeArray<global::Terrain.InfiniteTerrainChunks.VertexData> verts =
                    new global::Unity.Collections.NativeArray<global::Terrain.InfiniteTerrainChunks.VertexData>(vertsPerChunk, global::Unity.Collections.Allocator.Persistent);
                global::Unity.Collections.NativeArray<global::Terrain.InfiniteTerrainChunks.VertexData>.Copy(_jobVertexBuffer, i * vertsPerChunk, verts, 0, vertsPerChunk);
                _chunks.Add(LinearChunkId(_jobInputIds[i]), new global::Terrain.InfiniteTerrainChunks.ChunkMeshData { vertices = verts });
            }
            _jobVertexBuffer.Dispose();
            _jobInputIds.Dispose();
        }

        // PORTED_RVA: 0x511610c
        private global::UnityEngine.Mesh ApplyChunksToCombinedMesh(int lodStep, global::UnityEngine.Matrix4x4 worldToLocal)
        {
            int clampedStep = global::UnityEngine.Mathf.Clamp(lodStep, 1, _chunkResolution);
            int chunkCount = _chunks.Count;
            int cells = global::UnityEngine.Mathf.Max(1, _chunkResolution / clampedStep);
            int vertsPerSide = cells + 1;
            int vertsPerChunk = vertsPerSide * vertsPerSide;
            int indicesPerChunk = cells * cells * 6;
            int totalIndices = indicesPerChunk * chunkCount;
            global::UnityEngine.Mesh.MeshDataArray meshDataArray = global::UnityEngine.Mesh.AllocateWritableMeshData(1);
            global::UnityEngine.Mesh.MeshData meshData = meshDataArray[0];
            meshData.SetVertexBufferParams(vertsPerChunk * chunkCount, _vertexLayout);
            meshData.SetIndexBufferParams(totalIndices, global::UnityEngine.Rendering.IndexFormat.UInt32);
            global::Unity.Collections.NativeArray<global::Terrain.InfiniteTerrainChunks.VertexData> outVerts =
                meshData.GetVertexData<global::Terrain.InfiniteTerrainChunks.VertexData>(0);
            global::Unity.Collections.NativeArray<int> outIndices = meshData.GetIndexData<int>();
            int vertBase = 0;
            int indexBase = 0;
            foreach (global::Terrain.InfiniteTerrainChunks.ChunkMeshData chunk in _chunks.Values)
            {
                for (int z = 0; z < vertsPerSide; z++)
                {
                    int srcZ = global::UnityEngine.Mathf.Min(_chunkResolution, global::UnityEngine.Mathf.RoundToInt(((float)_chunkResolution / cells) * z));
                    for (int x = 0; x < vertsPerSide; x++)
                    {
                        int srcX = global::UnityEngine.Mathf.Min(_chunkResolution, global::UnityEngine.Mathf.RoundToInt(((float)_chunkResolution / cells) * x));
                        global::UnityEngine.Vector3 pos = chunk.vertices[srcX + srcZ * (_chunkResolution + 1)].Position;
                        outVerts[vertBase + z * vertsPerSide + x] = new global::Terrain.InfiniteTerrainChunks.VertexData
                        {
                            Position = worldToLocal.MultiplyPoint3x4(pos)
                        };
                    }
                }
                int idx = indexBase;
                for (int z = 0; z < cells; z++)
                {
                    for (int x = 0; x < cells; x++)
                    {
                        int v0 = vertBase + z * vertsPerSide + x;
                        int v1 = v0 + vertsPerSide;
                        outIndices[idx] = v0;
                        outIndices[idx + 1] = v1;
                        outIndices[idx + 2] = v1 + 1;
                        outIndices[idx + 3] = v0;
                        outIndices[idx + 4] = v1 + 1;
                        outIndices[idx + 5] = v0 + 1;
                        idx += 6;
                    }
                }
                indexBase += indicesPerChunk;
                vertBase += vertsPerChunk;
            }
            global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh
            {
                name = "FullTerrainColliderMesh",
                indexFormat = global::UnityEngine.Rendering.IndexFormat.UInt32
            };
            meshData.subMeshCount = 1;
            global::UnityEngine.Rendering.SubMeshDescriptor subMesh = _subMeshDescriptor;
            subMesh.indexCount = totalIndices;
            meshData.SetSubMesh(0, subMesh, MeshUpdateFlags);
            global::UnityEngine.Mesh.ApplyAndDisposeWritableMeshData(meshDataArray, mesh, MeshUpdateFlags);
            mesh.RecalculateBounds();
            return mesh;
        }

        // PORTED_RVA: 0x5115b08
        private global::UnityEngine.Mesh[] ApplyChunksToMeshEditor()
        {
            global::UnityEngine.Mesh[] meshes = new global::UnityEngine.Mesh[_chunks.Count];
            int chunkIdx = 0;
            foreach (global::Terrain.InfiniteTerrainChunks.ChunkMeshData chunk in _chunks.Values)
            {
                global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh
                {
                    name = string.Format("Terrain Mesh chunk {0}", chunkIdx)
                };
                mesh.SetVertexBufferParams(_vertsPerChunk, _vertexLayout);
                mesh.SetIndexBufferParams(_indicesPerChunk, global::UnityEngine.Rendering.IndexFormat.UInt32);
                mesh.SetVertexBufferData(chunk.vertices, 0, 0, _vertsPerChunk, 0, MeshUpdateFlags);
                global::Unity.Collections.NativeArray<int> indices = new global::Unity.Collections.NativeArray<int>(
                    _indicesPerChunk,
                    global::Unity.Collections.Allocator.Temp,
                    global::Unity.Collections.NativeArrayOptions.UninitializedMemory);
                int idx = 0;
                for (int z = 0; z < _chunkResolution; z++)
                {
                    for (int x = 0; x < _chunkResolution; x++)
                    {
                        int v0 = z * (_chunkResolution + 1) + x;
                        int v1 = v0 + _chunkResolution + 1;
                        indices[idx] = v0;
                        indices[idx + 1] = v1;
                        indices[idx + 2] = v1 + 1;
                        indices[idx + 3] = v0;
                        indices[idx + 4] = v1 + 1;
                        indices[idx + 5] = v0 + 1;
                        idx += 6;
                    }
                }
                mesh.SetIndexBufferData(indices, 0, 0, indices.Length, MeshUpdateFlags);
                global::UnityEngine.Rendering.SubMeshDescriptor subMesh = _subMeshDescriptor;
                subMesh.indexCount = _indicesPerChunk;
                mesh.SetSubMesh(0, subMesh, MeshUpdateFlags);
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                indices.Dispose();
                meshes[chunkIdx++] = mesh;
            }
            return meshes;
        }
    }
}
