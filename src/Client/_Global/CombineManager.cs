// PORTED_CLASS: CombineManager
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public static class CombineManager
{
    public const float CombineChunkSize = 10f;
    public const int SmallMeshesChunkId = int.MaxValue;
    private static global::CombineChunk _smallMeshesChunk = new global::CombineChunk(SmallMeshesChunkId);
    private static global::LdoeClient.Utils.Grid2d<global::CombineChunk> _chunks = new global::LdoeClient.Utils.Grid2d<global::CombineChunk>(0, 0, 4, 4);
    private static readonly global::System.Collections.Generic.List<global::CombineChunk> _chunksList = new global::System.Collections.Generic.List<global::CombineChunk>();
    private static readonly global::System.Collections.Generic.List<global::CombinedMeshRendererSession> _waitingRenderers = new global::System.Collections.Generic.List<global::CombinedMeshRendererSession>();
    private static readonly global::System.Collections.Generic.List<global::CombinedMeshRendererSession> _renderers = new global::System.Collections.Generic.List<global::CombinedMeshRendererSession>();
    private static bool _isInited;
    private static int _prevFrameCount;

    // PORTED_RVA: 0x44a5eec
    [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
        _smallMeshesChunk = new global::CombineChunk(SmallMeshesChunkId);
        _chunks = new global::LdoeClient.Utils.Grid2d<global::CombineChunk>(0, 0, 4, 4);
        _chunksList.Clear();
        _waitingRenderers.Clear();
        _renderers.Clear();
        _isInited = false;
        _prevFrameCount = 0;
    }

    // PORTED_RVA: 0x44a6104
    private static void OnBeginCameraRendering(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera cam)
    {
        if (_waitingRenderers.Count == 0 && _renderers.Count == 0)
        {
            return;
        }
        int frameCount = global::UnityEngine.Time.frameCount;
        if (frameCount != _prevFrameCount)
        {
            _prevFrameCount = frameCount;
            CombineChunks();
        }
    }

    // PORTED_RVA: 0x44a61ac
    private static void CombineChunks()
    {
        for (int i = 0; i < _waitingRenderers.Count; i++)
        {
            global::CombinedMeshRendererSession session = _waitingRenderers[i];
            if (!session.Renderer.IsEnabled)
            {
                session.Renderer.Unregister();
                _waitingRenderers.ReplaceWithLast(i);
                i--;
                continue;
            }

            global::UnityEngine.Mesh mesh = session.Renderer.Mesh;
            if (mesh != null)
            {
                global::CombineGroupId groupId = session.Renderer.CombineGroupId;
                global::UnityEngine.Matrix4x4 matrix = session.Renderer.LocalToWorldMatrix;
                global::UnityEngine.Matrix4x4 prevMatrix = session.LocalToWorldMatrix;
                if (groupId.Equals(session.CombineGroupId) &&
                    FastMatrixEquals3x4(ref matrix, ref prevMatrix) &&
                    mesh == session.Mesh &&
                    !session.Renderer.MaterialPropertyBlocksIsSet)
                {
                    AddRenderer(session.Renderer);
                    _waitingRenderers.ReplaceWithLast(i);
                    i--;
                }
                else
                {
                    _waitingRenderers[i] = new global::CombinedMeshRendererSession(session.Renderer, groupId, matrix, mesh);
                }
            }
        }

        for (int i = 0; i < _renderers.Count; i++)
        {
            global::CombinedMeshRendererSession session = _renderers[i];
            if (!session.Renderer.IsEnabled)
            {
                RemoveRenderer(session);
                session.Renderer.Unregister();
                _renderers.ReplaceWithLast(i);
                i--;
                continue;
            }

            global::CombineGroupId groupId = session.Renderer.CombineGroupId;
            global::UnityEngine.Matrix4x4 matrix = session.Renderer.LocalToWorldMatrix;
            global::UnityEngine.Mesh mesh = session.Renderer.Mesh;
            global::UnityEngine.Matrix4x4 prevMatrix = session.LocalToWorldMatrix;
            if (!groupId.Equals(session.CombineGroupId) ||
                !FastMatrixEquals3x4(ref matrix, ref prevMatrix) ||
                mesh != session.Mesh ||
                session.Renderer.MaterialPropertyBlocksIsSet)
            {
                RemoveRenderer(session);
                session.Renderer.SetCombinedState(false);
                _waitingRenderers.Add(new global::CombinedMeshRendererSession(session.Renderer, groupId, matrix, mesh));
                _renderers.ReplaceWithLast(i);
                i--;
            }
        }

        foreach (global::CombineChunk chunk in _chunksList)
        {
            chunk.Recombine();
        }
    }

    // PORTED_RVA: 0x44a6f5c
    public static void Register(global::ICombinedMeshRendererLowLevelApi renderer)
    {
        if (!_isInited)
        {
            _chunksList.Add(_smallMeshesChunk);
            _isInited = true;
            global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
        }

        renderer.SetCombinedState(false);
        _waitingRenderers.Add(new global::CombinedMeshRendererSession(
            renderer,
            renderer.CombineGroupId,
            renderer.LocalToWorldMatrix,
            renderer.Mesh));
    }

    // PORTED_RVA: 0x44a73e4
    public static void GetChunkPos(float worldX, float worldZ, out int x, out int y)
    {
        x = (int)(worldX / CombineChunkSize);
        y = (int)(worldZ / CombineChunkSize);
        if (worldX < 0f)
        {
            x--;
        }
        if (worldZ < 0f)
        {
            y--;
        }
    }

    // PORTED_RVA: 0x44a7448
    private static void AddRenderer(global::ICombinedMeshRendererLowLevelApi renderer)
    {
        global::UnityEngine.Matrix4x4 matrix = renderer.LocalToWorldMatrix;
        _renderers.Add(new global::CombinedMeshRendererSession(
            renderer,
            renderer.CombineGroupId,
            matrix,
            renderer.Mesh));

        if (renderer.IsSmallMesh)
        {
            renderer.SetChunk(SmallMeshesChunkId, SmallMeshesChunkId);
            _smallMeshesChunk.Add(renderer);
            return;
        }

        GetChunkPos(matrix.m03, matrix.m23, out int x, out int y);
        renderer.SetChunk(x, y);
        global::CombineChunk chunk = _chunks.GetItem(x, y);
        if (chunk == null)
        {
            chunk = new global::CombineChunk(_chunksList.Count);
            _chunks.AddItem(chunk, x, y);
            _chunksList.Add(chunk);
        }
        chunk.Add(renderer);
    }

    // PORTED_RVA: 0x44a7a24
    private static void RemoveRenderer(global::CombinedMeshRendererSession session)
    {
        session.Renderer.GetChunk(out int x, out int y);
        if (x == SmallMeshesChunkId && y == SmallMeshesChunkId)
        {
            _smallMeshesChunk.Remove(session.Renderer, session.CombineGroupId);
            return;
        }

        global::CombineChunk chunk = _chunks.GetItem(x, y);
        chunk.Remove(session.Renderer, session.CombineGroupId);
        if (chunk.IsEmpty)
        {
            _chunks.RemoveItem(x, y);
            int chunkIndex = chunk.ChunkIndex;
            _chunksList.ReplaceWithLast(chunkIndex);
            if (chunkIndex < _chunksList.Count)
            {
                _chunksList[chunkIndex].ChunkIndex = chunkIndex;
            }
        }
    }

    // PORTED_RVA: 0x44a7cfc
    private static bool FastMatrixEquals3x4(ref global::UnityEngine.Matrix4x4 first, ref global::UnityEngine.Matrix4x4 second)
    {
        return first.m00.Equals(second.m00) &&
            first.m10.Equals(second.m10) &&
            first.m20.Equals(second.m20) &&
            first.m01.Equals(second.m01) &&
            first.m11.Equals(second.m11) &&
            first.m21.Equals(second.m21) &&
            first.m02.Equals(second.m02) &&
            first.m12.Equals(second.m12) &&
            first.m22.Equals(second.m22) &&
            first.m03.Equals(second.m03) &&
            first.m13.Equals(second.m13) &&
            first.m23.Equals(second.m23);
    }

    // PORTED_RVA: 0x65db95c
    private static void ReplaceWithLast<T>(this global::System.Collections.Generic.List<T> list, int index)
    {
        int last = list.Count - 1;
        if (index < last)
        {
            list[index] = list[last];
        }
        list.RemoveAt(last);
    }
}
