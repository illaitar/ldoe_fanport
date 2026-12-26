// PORTED_CLASS: CombineChunk
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public sealed class CombineChunk
{
    private readonly global::System.Collections.Generic.Dictionary<global::CombineGroupId, global::CombineGroup> _groups =
        new global::System.Collections.Generic.Dictionary<global::CombineGroupId, global::CombineGroup>(global::CombineGroupIdEqualityComparer.Instance);
    public int ChunkIndex;
    private bool _isDirty;

    public bool IsEmpty
    {
        // PORTED_RVA: 0x44a5694
        get => _groups.Count == 0;
    }

    // PORTED_RVA: 0x44a49a8
    public CombineChunk(int chunkIndex)
    {
        ChunkIndex = chunkIndex;
    }

    // PORTED_RVA: 0x44a4a70
    public void Add(global::ICombinedMeshRendererLowLevelApi renderer)
    {
        global::CombineGroupId groupId = renderer.CombineGroupId;
        if (!_groups.TryGetValue(groupId, out global::CombineGroup group))
        {
            group = new global::CombineGroup();
            _groups.Add(groupId, group);
        }
        group.Add(renderer);
        _isDirty = true;
    }

    // PORTED_RVA: 0x44a4d58
    public void Remove(global::ICombinedMeshRendererLowLevelApi renderer, global::CombineGroupId groupId)
    {
        global::CombineGroup group = _groups[groupId];
        group.Remove(renderer);
        if (group.IsEmpty)
        {
            group.Dispose();
            _groups.Remove(groupId);
        }
        _isDirty = true;
    }

    // PORTED_RVA: 0x44a4f04
    public void Recombine()
    {
        if (!_isDirty)
        {
            return;
        }
        _isDirty = false;
        foreach (global::CombineGroup group in _groups.Values)
        {
            group.Recombine();
        }
    }
}
