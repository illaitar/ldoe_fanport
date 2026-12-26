// PORTED_CLASS: GeneratorColliderSystem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public static class GeneratorColliderSystem
{
    [global::System.Flags]
    private enum ChunkType : byte
    {
        Internal = 0,
        Left = 1,
        Top = 2,
        Right = 4,
        Bottom = 8,
        Corner = 16,
    }

    private class MeshData
    {
        public global::System.Collections.Generic.List<global::UnityEngine.Vector3> Vertices = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
        public global::System.Collections.Generic.List<int> Triangles = new global::System.Collections.Generic.List<int>();

        // PORTED_RVA: 0x44b2b4c
        public MeshData()
        {
        }
    }

    private static readonly global::System.Collections.Generic.List<global::UnityEngine.GameObject> _generatedObjects = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();
    private static readonly global::System.Collections.Generic.List<global::UnityEngine.Mesh> _generatedMeshes = new global::System.Collections.Generic.List<global::UnityEngine.Mesh>();

    // PORTED_RVA: 0x44b1eec
    public static void Generate(sbyte[] heightmap, int sizeX, int sizeY, global::UnityEngine.Transform parent, global::UnityEngine.Vector3 worldOffset, bool onlyPositiveHeights, int chunkSize = 20, float colliderHeight = 5f, float simplificationTolerance = 0.2f, int noiseFilterSize = 4)
    {
        ClearGenerated();
        global::Unity.Collections.NativeArray<bool> isWall = PreprocessMap(heightmap, sizeX, sizeY, noiseFilterSize, onlyPositiveHeights);
        for (int y = 0; y < sizeY; y += chunkSize)
        {
            for (int x = 0; x < sizeX; x += chunkSize)
            {
                MeshData meshData = new MeshData();
                ChunkType type = GetChunkType(x, y, chunkSize, sizeX, sizeY);
                global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>> segments =
                    FindContourSegmentsForChunk(isWall, sizeX, sizeY, x, y, chunkSize);
                if (segments.Count != 0)
                {
                    global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Vector2>> chains =
                        ChainEdges(segments, chunkSize, type);
                    foreach (global::System.Collections.Generic.List<global::UnityEngine.Vector2> chain in chains)
                    {
                        if (chain.Count > 1)
                        {
                            global::System.Collections.Generic.List<global::UnityEngine.Vector2> simplified = SimplifyPolygon(chain, simplificationTolerance);
                            if (simplified.Count > 1)
                            {
                                AppendWallGeometry(meshData, simplified, colliderHeight);
                            }
                        }
                    }

                    if (meshData.Vertices.Count > 0)
                    {
                        global::UnityEngine.GameObject go = new global::UnityEngine.GameObject(string.Format("ChunkCollider_{0}_{1}", x, y));
                        go.transform.parent = parent;
                        go.gameObject.layer = global::UnityEngine.LayerMask.NameToLayer("Obstacle");
                        go.transform.position = new global::UnityEngine.Vector3(worldOffset.x + x, worldOffset.y, worldOffset.z + y);
                        _generatedObjects.Add(go);

                        global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
                        mesh.name = string.Format("ColliderMesh_{0}_{1}", x, y);
                        mesh.vertices = meshData.Vertices.ToArray();
                        mesh.triangles = meshData.Triangles.ToArray();
                        mesh.RecalculateNormals();
                        mesh.RecalculateBounds();
                        _generatedMeshes.Add(mesh);

                        global::UnityEngine.MeshCollider collider = go.AddComponent<global::UnityEngine.MeshCollider>();
                        collider.sharedMesh = mesh;
                    }
                }
            }
        }
        isWall.Dispose();
    }

    // PORTED_RVA: 0x44b2660
    public static void ClearGenerated()
    {
        foreach (global::UnityEngine.Mesh mesh in _generatedMeshes)
        {
            if (mesh != null)
            {
                global::Location.GeneratorController.GeneratorController.SafeDestroy(mesh);
            }
        }
        _generatedMeshes.Clear();

        foreach (global::UnityEngine.GameObject go in _generatedObjects)
        {
            if (go != null)
            {
                global::Location.GeneratorController.GeneratorController.SafeDestroy(go);
            }
        }
        _generatedObjects.Clear();
    }

    // PORTED_RVA: 0x44b29d0
    private static global::Unity.Collections.NativeArray<bool> PreprocessMap(sbyte[] map, int sizeX, int sizeY, int noiseFilterSize, bool onlyPositiveHeights)
    {
        global::Unity.Collections.NativeArray<bool> result = new global::Unity.Collections.NativeArray<bool>(sizeX * sizeY, global::Unity.Collections.Allocator.TempJob);
        global::Unity.Collections.NativeArray<sbyte> heightmap = new global::Unity.Collections.NativeArray<sbyte>(map, global::Unity.Collections.Allocator.TempJob);
        global::PreprocessMapJob job = new global::PreprocessMapJob
        {
            Heightmap = heightmap,
            SizeX = sizeX,
            SizeY = sizeY,
            NoiseFilterSize = noiseFilterSize,
            OnlyPositiveHeights = onlyPositiveHeights,
            Result = result
        };
        global::Unity.Jobs.IJobExtensions.Schedule(job).Complete();
        heightmap.Dispose();
        return result;
    }

    // PORTED_RVA: 0x44b2c28
    private static ChunkType GetChunkType(int chunkX, int chunkY, int chunkSize, int sizeX, int sizeY)
    {
        ChunkType type = ChunkType.Internal;
        int edgeCount = 0;
        if (chunkX == 0)
        {
            type |= ChunkType.Left;
            edgeCount++;
        }
        if (chunkX + chunkSize >= sizeX)
        {
            type |= ChunkType.Right;
            edgeCount++;
        }
        if (chunkY == 0)
        {
            type |= ChunkType.Top;
            edgeCount++;
        }
        if (chunkY + chunkSize >= sizeY)
        {
            type |= ChunkType.Bottom;
            edgeCount++;
        }
        if (edgeCount >= 2)
        {
            type |= ChunkType.Corner;
        }
        return type;
    }

    // PORTED_RVA: 0x44b2c80
    private static global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>> FindContourSegmentsForChunk(
        global::Unity.Collections.NativeArray<bool> isWall, int sizeX, int sizeY, int startX, int startY, int chunkSize)
    {
        var segments = new global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>>();
        int endY = global::UnityEngine.Mathf.Min(startY + chunkSize, sizeY - 1);
        int endX = global::UnityEngine.Mathf.Min(startX + chunkSize, sizeX - 1);

        for (int y = startY; y < endY; y++)
        {
            float ly = y - startY;
            for (int x = startX; x < endX; x++)
            {
                float lx = x - startX;
                int state = 0;
                if (GetWall(isWall, x, y, sizeX, sizeY))
                {
                    state |= 1;
                }
                if (GetWall(isWall, x + 1, y, sizeX, sizeY))
                {
                    state |= 2;
                }
                if (GetWall(isWall, x + 1, y + 1, sizeX, sizeY))
                {
                    state |= 4;
                }
                if (GetWall(isWall, x, y + 1, sizeX, sizeY))
                {
                    state |= 8;
                }

                if (state == 0 || state == 15)
                {
                    continue;
                }

                global::UnityEngine.Vector2 left = new global::UnityEngine.Vector2(lx, ly + 0.5f);
                global::UnityEngine.Vector2 bottom = new global::UnityEngine.Vector2(lx + 0.5f, ly);
                global::UnityEngine.Vector2 right = new global::UnityEngine.Vector2(lx + 1f, ly + 0.5f);
                global::UnityEngine.Vector2 top = new global::UnityEngine.Vector2(lx + 0.5f, ly + 1f);

                switch (state)
                {
                    case 1:
                        segments.Add(new global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(left, bottom));
                        break;
                    case 2:
                        segments.Add(new global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(bottom, right));
                        break;
                    case 3:
                        segments.Add(new global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(left, right));
                        break;
                    case 4:
                        segments.Add(new global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(right, top));
                        break;
                    case 5:
                        segments.Add(new global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(left, bottom));
                        segments.Add(new global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(right, top));
                        break;
                    case 6:
                        segments.Add(new global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(bottom, top));
                        break;
                    case 7:
                        segments.Add(new global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(left, top));
                        break;
                    case 8:
                        segments.Add(new global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(top, left));
                        break;
                    case 9:
                        segments.Add(new global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(top, bottom));
                        break;
                    case 10:
                        segments.Add(new global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(top, left));
                        segments.Add(new global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(bottom, right));
                        break;
                    case 11:
                        segments.Add(new global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(top, right));
                        break;
                    case 12:
                        segments.Add(new global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(right, left));
                        break;
                    case 13:
                        segments.Add(new global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(right, bottom));
                        break;
                    case 14:
                        segments.Add(new global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(bottom, left));
                        break;
                }
            }
        }
        return segments;
    }

    // PORTED_RVA: 0x44b32dc
    private static global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Vector2>> ChainEdges(
        global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>> segments,
        int size,
        ChunkType type)
    {
        var chains = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Vector2>>();
        if (segments.Count == 0)
        {
            return chains;
        }

        var remaining = new global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.Vector2, global::UnityEngine.Vector2>>(segments);
        while (remaining.Count > 0)
        {
            var chain = new global::System.Collections.Generic.LinkedList<global::UnityEngine.Vector2>();
            var firstSeg = remaining[remaining.Count - 1];
            remaining.RemoveAt(remaining.Count - 1);
            chain.AddLast(firstSeg.Item1);
            chain.AddLast(firstSeg.Item2);

            bool added;
            do
            {
                added = false;
                for (int i = remaining.Count - 1; i >= 0; i--)
                {
                    var seg = remaining[i];
                    if (global::UnityEngine.Vector2.Distance(seg.Item1, chain.Last.Value) < 0.001f)
                    {
                        chain.AddLast(seg.Item2);
                        remaining.RemoveAt(i);
                        added = true;
                    }
                    else if (global::UnityEngine.Vector2.Distance(seg.Item2, chain.First.Value) < 0.001f)
                    {
                        chain.AddFirst(seg.Item1);
                        remaining.RemoveAt(i);
                        added = true;
                    }
                }
            }
            while (added && global::UnityEngine.Vector2.Distance(chain.First.Value, chain.Last.Value) > 0.001f);

            chains.Add(new global::System.Collections.Generic.List<global::UnityEngine.Vector2>(chain));
        }

        if (type != ChunkType.Internal)
        {
            foreach (var chain in chains)
            {
                AdjustChainEdges(chain, size - 1, type, 20f);
            }
        }
        return chains;
    }

    // PORTED_RVA: 0x44b38c4
    private static global::System.Collections.Generic.List<global::UnityEngine.Vector2> SimplifyPolygon(
        global::System.Collections.Generic.List<global::UnityEngine.Vector2> polygon, float tolerance)
    {
        if (polygon.Count < 3)
        {
            return new global::System.Collections.Generic.List<global::UnityEngine.Vector2>(polygon);
        }

        var simplified = new global::System.Collections.Generic.List<global::UnityEngine.Vector2>();
        simplified.Add(polygon[0]);
        DouglasPeuckerRecursive(polygon, 0, polygon.Count - 1, tolerance * tolerance, simplified);
        return simplified;
    }

    // PORTED_RVA: 0x44b3a64
    private static void AppendWallGeometry(MeshData meshData, global::System.Collections.Generic.List<global::UnityEngine.Vector2> contour, float height)
    {
        int count = contour.Count;
        int baseIndex = meshData.Vertices.Count;
        bool isClosed = false;
        if (count >= 3 && global::UnityEngine.Vector2.Distance(contour[0], contour[count - 1]) < 0.001f)
        {
            isClosed = true;
            count--;
        }

        for (int i = 0; i < count; i++)
        {
            global::UnityEngine.Vector2 p = contour[i];
            meshData.Vertices.Add(new global::UnityEngine.Vector3(p.x, 0f, p.y));
            meshData.Vertices.Add(new global::UnityEngine.Vector3(p.x, height, p.y));
        }

        int segmentCount = isClosed ? count : count - 1;
        for (int i = 0; i < segmentCount; i++)
        {
            int a = baseIndex + i * 2;
            int b = baseIndex + ((i + 1) % count) * 2;
            meshData.Triangles.Add(a);
            meshData.Triangles.Add(b);
            meshData.Triangles.Add(a + 1);
            meshData.Triangles.Add(b);
            meshData.Triangles.Add(b + 1);
            meshData.Triangles.Add(a + 1);
        }
    }

    // PORTED_RVA: 0x44b3f70
    public static void CollectWallSegments(sbyte[] heightmap, int sizeX, int sizeY, global::UnityEngine.Vector3 worldOffset, bool onlyPositiveHeights, global::System.Collections.Generic.List<global::UnityEngine.Vector3> outSegments, int chunkSize = 20, float colliderHeight = 5f, float simplificationTolerance = 0.2f, int noiseFilterSize = 4)
    {
        outSegments.Clear();
        global::Unity.Collections.NativeArray<bool> isWall = PreprocessMap(heightmap, sizeX, sizeY, noiseFilterSize, onlyPositiveHeights);
        try
        {
            for (int y = 0; y < sizeY; y += chunkSize)
            {
                for (int x = 0; x < sizeX; x += chunkSize)
                {
                    MeshData meshData = new MeshData();
                    ChunkType type = GetChunkType(x, y, chunkSize, sizeX, sizeY);
                    var segments = FindContourSegmentsForChunk(isWall, sizeX, sizeY, x, y, chunkSize);
                    if (segments.Count != 0)
                    {
                        var chains = ChainEdges(segments, chunkSize, type);
                        foreach (var chain in chains)
                        {
                            if (chain.Count > 1)
                            {
                                var simplified = SimplifyPolygon(chain, simplificationTolerance);
                                if (simplified.Count > 1)
                                {
                                    AppendWallGeometry(meshData, simplified, colliderHeight);
                                }
                            }
                        }

                        if (meshData.Vertices.Count != 0)
                        {
                            AppendMeshEdgeSegments(meshData, new global::UnityEngine.Vector3(worldOffset.x + x, worldOffset.y, worldOffset.z + y), outSegments);
                        }
                    }
                }
            }
        }
        finally
        {
            isWall.Dispose();
        }
    }

    // PORTED_RVA: 0x44b4454
    private static void AppendMeshEdgeSegments(MeshData meshData, global::UnityEngine.Vector3 origin, global::System.Collections.Generic.List<global::UnityEngine.Vector3> outSegments)
    {
        var tris = meshData.Triangles;
        var verts = meshData.Vertices;
        for (int i = 2; i < tris.Count; i += 3)
        {
            global::UnityEngine.Vector3 v0 = origin + verts[tris[i - 2]];
            global::UnityEngine.Vector3 v1 = origin + verts[tris[i - 1]];
            global::UnityEngine.Vector3 v2 = origin + verts[tris[i]];
            outSegments.Add(v0);
            outSegments.Add(v1);
            outSegments.Add(v1);
            outSegments.Add(v2);
            outSegments.Add(v2);
            outSegments.Add(v0);
        }
    }

    // PORTED_RVA: 0x44b4858
    private static bool GetWall(global::Unity.Collections.NativeArray<bool> isWall, int x, int y, int sizeX, int sizeY)
    {
        if (x >= 0 && y >= 0 && x < sizeX && y < sizeY)
        {
            return isWall[x + sizeX * y];
        }
        return false;
    }

    // PORTED_RVA: 0x44b488c
    private static void AdjustChainEdges(global::System.Collections.Generic.List<global::UnityEngine.Vector2> chain, float size, ChunkType type, float offset)
    {
        if (chain.Count == 0)
        {
            return;
        }

        global::UnityEngine.Vector2 first = chain[0];
        global::UnityEngine.Vector2 offsetDirFirst = global::UnityEngine.Vector2.zero;
        if ((type & ChunkType.Left) != 0 && first.x <= 0f)
        {
            offsetDirFirst.x = -1f;
        }
        else if ((type & ChunkType.Right) != 0 && first.x >= size)
        {
            offsetDirFirst.x = 1f;
        }
        if ((type & ChunkType.Top) != 0 && first.y <= 0f)
        {
            offsetDirFirst.y = -1f;
        }
        else if ((type & ChunkType.Bottom) != 0 && first.y >= size)
        {
            offsetDirFirst.y = 1f;
        }
        if (offsetDirFirst != global::UnityEngine.Vector2.zero)
        {
            chain.Insert(0, first + offsetDirFirst * offset);
        }

        global::UnityEngine.Vector2 last = chain[chain.Count - 1];
        global::UnityEngine.Vector2 offsetDirLast = global::UnityEngine.Vector2.zero;
        if ((type & ChunkType.Left) != 0 && last.x <= 0f)
        {
            offsetDirLast.x = -1f;
        }
        else if ((type & ChunkType.Right) != 0 && last.x >= size)
        {
            offsetDirLast.x = 1f;
        }
        if ((type & ChunkType.Top) != 0 && last.y <= 0f)
        {
            offsetDirLast.y = -1f;
        }
        else if ((type & ChunkType.Bottom) != 0 && last.y >= size)
        {
            offsetDirLast.y = 1f;
        }
        if (offsetDirLast != global::UnityEngine.Vector2.zero)
        {
            chain.Add(last + offsetDirLast * offset);
        }
    }

    // PORTED_RVA: 0x44b4b68
    private static void DouglasPeuckerRecursive(global::System.Collections.Generic.List<global::UnityEngine.Vector2> points, int firstIndex, int lastIndex, float toleranceSq, global::System.Collections.Generic.List<global::UnityEngine.Vector2> simplifiedPoints)
    {
        while (firstIndex < lastIndex)
        {
            if (global::UnityEngine.Vector2.Distance(points[firstIndex], points[lastIndex]) < 0.001f && lastIndex - firstIndex < 2)
            {
                return;
            }

            float maxDistSq = 0f;
            int index = -1;
            for (int i = firstIndex + 1; i < lastIndex; i++)
            {
                float distSq = PerpendicularDistanceSq(points[i], points[firstIndex], points[lastIndex]);
                if (distSq > maxDistSq)
                {
                    maxDistSq = distSq;
                    index = i;
                }
            }

            if (maxDistSq > toleranceSq && index != -1)
            {
                DouglasPeuckerRecursive(points, firstIndex, index, toleranceSq, simplifiedPoints);
                firstIndex = index;
            }
            else
            {
                simplifiedPoints.Add(points[lastIndex]);
                return;
            }
        }
    }

    // PORTED_RVA: 0x44b4e30
    private static float PerpendicularDistanceSq(global::UnityEngine.Vector2 point, global::UnityEngine.Vector2 lineStart, global::UnityEngine.Vector2 lineEnd)
    {
        float dx = lineEnd.x - lineStart.x;
        float dy = lineEnd.y - lineStart.y;
        if (dx == 0f && dy == 0f)
        {
            return (point.x - lineStart.x) * (point.x - lineStart.x) + (point.y - lineStart.y) * (point.y - lineStart.y);
        }

        float t = global::UnityEngine.Mathf.Clamp01(((point.x - lineStart.x) * dx + (point.y - lineStart.y) * dy) / (dx * dx + dy * dy));
        float projX = point.x - (lineStart.x + dx * t);
        float projY = point.y - (lineStart.y + dy * t);
        return projX * projX + projY * projY;
    }

    // PORTED_RVA: 0x44b4ec0
    private static void CreateBoundaryObstacle(global::UnityEngine.Transform root, global::System.Collections.Generic.List<global::UnityEngine.Vector3> points, float dotThreshold, float thickness, float height)
    {
        global::UnityEngine.GameObject go = new global::UnityEngine.GameObject("NavMeshObstacle");
        go.transform.SetParent(root);
        _generatedObjects.Add(go);

        int prevIdx = 0;
        for (int i = 1; i < points.Count - 1; i++)
        {
            global::UnityEngine.Vector3 dir1 = (points[i] - points[prevIdx]).normalized;
            global::UnityEngine.Vector3 dir2 = (points[i + 1] - points[i]).normalized;
            if (global::UnityEngine.Vector3.Dot(dir1, dir2) < dotThreshold)
            {
                CreateObstacleSegment(go.transform, "NavMeshObstacle", points[prevIdx], points[i], thickness, height);
                prevIdx = i;
            }
        }

        CreateObstacleSegment(go.transform, "NavMeshObstacle", points[prevIdx], points[points.Count - 1], thickness, height);
    }

    // PORTED_RVA: 0x44b53a4
    private static void CreateObstacleSegment(global::UnityEngine.Transform parent, string name, global::UnityEngine.Vector3 p1, global::UnityEngine.Vector3 p2, float thickness, float height)
    {
        global::UnityEngine.Vector3 diff = p2 - p1;
        float length = diff.magnitude;
        if (length < 0.01f)
        {
            return;
        }

        global::UnityEngine.GameObject go = new global::UnityEngine.GameObject(name);
        go.gameObject.layer = global::UnityEngine.LayerMask.NameToLayer("Obstacle");
        go.transform.SetParent(parent);
        go.transform.position = new global::UnityEngine.Vector3((p1.x + p2.x) * 0.5f, height * 0.5f, (p1.z + p2.z) * 0.5f);
        go.transform.rotation = global::UnityEngine.Quaternion.LookRotation(diff / length, global::UnityEngine.Vector3.up);

        global::UnityEngine.AI.NavMeshObstacle obstacle = go.AddComponent<global::UnityEngine.AI.NavMeshObstacle>();
        obstacle.shape = global::UnityEngine.AI.NavMeshObstacleShape.Box;
        obstacle.center = global::UnityEngine.Vector3.zero;
        obstacle.size = new global::UnityEngine.Vector3(thickness, height, length);
        obstacle.carving = true;
    }

    // PORTED_RVA: 0x44b5660
    public static void CreateBoundaryColliders(global::System.Collections.Generic.List<global::RoadGenerator.SplineBoundarySystem.BoundaryCurve> curves, global::UnityEngine.Transform parent, float thickness, float height, float obstacleThickness, float obstacleHeight, float maxObstacleAngle = 5f)
    {
        if (curves == null || curves.Count == 0)
        {
            return;
        }

        float dotThreshold = global::UnityEngine.Mathf.Cos(maxObstacleAngle * global::UnityEngine.Mathf.Deg2Rad);
        for (int i = 0; i < curves.Count; i++)
        {
            global::RoadGenerator.SplineBoundarySystem.BoundaryCurve curve = curves[i];
            if (curve.Points != null && curve.Points.Count > 1)
            {
                global::UnityEngine.GameObject go = new global::UnityEngine.GameObject(string.Format("Boundary_{0}", i));
                go.transform.parent = parent;
                go.gameObject.layer = global::UnityEngine.LayerMask.NameToLayer("Obstacle");
                _generatedObjects.Add(go);

                global::UnityEngine.Mesh mesh = GenerateWallMesh(curve.Points, thickness, height);
                _generatedMeshes.Add(mesh);

                global::UnityEngine.MeshCollider collider = go.AddComponent<global::UnityEngine.MeshCollider>();
                collider.sharedMesh = mesh;

                CreateBoundaryObstacle(parent, curve.Points, dotThreshold, obstacleThickness, obstacleHeight);
            }
        }
    }

    // PORTED_RVA: 0x44b5a10
    private static global::UnityEngine.Mesh GenerateWallMesh(global::System.Collections.Generic.List<global::UnityEngine.Vector3> points, float thickness, float height)
    {
        if (points.Count < 2)
        {
            return new global::UnityEngine.Mesh();
        }

        var vertices = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
        var triangles = new global::System.Collections.Generic.List<int>();
        float halfThickness = thickness * 0.5f;

        for (int i = 0; i < points.Count; i++)
        {
            global::UnityEngine.Vector3 p = points[i];
            global::UnityEngine.Vector3 dir;
            if (i == 0)
            {
                dir = (points[1] - points[0]).normalized;
            }
            else if (i == points.Count - 1)
            {
                dir = (points[i] - points[points.Count - 2]).normalized;
            }
            else
            {
                global::UnityEngine.Vector3 dirPrev = (points[i] - points[i - 1]).normalized;
                global::UnityEngine.Vector3 dirNext = (points[i + 1] - points[i]).normalized;
                global::UnityEngine.Vector3 rightPrev = new global::UnityEngine.Vector3(-dirPrev.z, 0f, dirPrev.x);
                global::UnityEngine.Vector3 rightNext = new global::UnityEngine.Vector3(-dirNext.z, 0f, dirNext.x);
                dir = (rightPrev + rightNext).normalized;
                goto GotRight;
            }

            dir = new global::UnityEngine.Vector3(-dir.z, 0f, dir.x);

        GotRight:
            global::UnityEngine.Vector3 right = dir;
            global::UnityEngine.Vector3 leftBottom = p - right * halfThickness;
            leftBottom.y = 0f;
            global::UnityEngine.Vector3 rightBottom = p + right * halfThickness;
            rightBottom.y = 0f;
            global::UnityEngine.Vector3 up = global::UnityEngine.Vector3.up * height;

            vertices.Add(leftBottom);
            vertices.Add(rightBottom);
            vertices.Add(leftBottom + up);
            vertices.Add(rightBottom + up);
        }

        for (int i = 0; i < points.Count - 1; i++)
        {
            int b = i * 4;
            triangles.AddRange(new int[] { b + 1, b + 5, b + 7, b + 1, b + 7, b + 3 });
            triangles.AddRange(new int[] { b + 4, b, b + 2, b + 4, b + 2, b + 6 });
            triangles.AddRange(new int[] { b + 2, b + 6, b + 7, b + 2, b + 7, b + 3 });
            triangles.AddRange(new int[] { b + 5, b + 1, b, b + 5, b, b + 4 });
        }

        triangles.AddRange(new int[] { 0, 2, 3, 0, 3, 1 });
        int last = points.Count * 4;
        triangles.AddRange(new int[] { last - 4, last - 3, last - 1, last - 4, last - 1, last - 2 });

        global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    // PORTED_RVA: 0x44b6514
    [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        _generatedObjects.Clear();
        _generatedMeshes.Clear();
    }
}
