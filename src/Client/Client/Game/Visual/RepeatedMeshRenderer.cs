// PORTED_CLASS: Client.Game.Visual.RepeatedMeshRenderer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Client.Game.Visual
{
    public sealed class RepeatedMeshRenderer : global::System.IDisposable
    {
        public readonly struct Handle
        {
            private readonly int _batch;
            private readonly int _slotPlusOne;
            private readonly int _generation;

            public bool IsValid
            {
                // PORTED_RVA: 0x4ebde20
                get => _slotPlusOne > 0;
            }

            internal int Batch
            {
                // PORTED_RVA: 0x4ebe674
                get => _batch;
            }

            internal int Slot
            {
                // PORTED_RVA: 0x4ebde30
                get => _slotPlusOne - 1;
            }

            internal int Generation
            {
                // PORTED_RVA: 0x4ebe67c
                get => _generation;
            }

            // PORTED_RVA: 0x4ebdb08
            internal Handle(int batch, int slot, int generation)
            {
                _batch = batch;
                _slotPlusOne = slot + 1;
                _generation = generation;
            }
        }

        private struct Slot
        {
            public global::System.ValueTuple<int, int> CellKey;
            public int IndexInCell;
            public int Generation;
            public bool Alive;
        }

        private sealed class Cell
        {
            public readonly global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4> Matrices = new global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4>();
            public readonly global::System.Collections.Generic.List<int> Slots = new global::System.Collections.Generic.List<int>();
            public global::UnityEngine.Bounds Bounds;
            public bool BoundsDirty;

            // PORTED_RVA: 0x4ebd958
            public Cell()
            {
            }
        }

        private sealed class Batch
        {
            public int Group;
            public global::UnityEngine.Mesh Mesh;
            public int SubMeshIndex;
            public global::UnityEngine.RenderParams RenderParams;
            public float CellSize;
            public global::UnityEngine.Bounds MeshBounds;
            public readonly global::System.Collections.Generic.Dictionary<global::System.ValueTuple<int, int>, global::Client.Game.Visual.RepeatedMeshRenderer.Cell> Cells = new global::System.Collections.Generic.Dictionary<global::System.ValueTuple<int, int>, global::Client.Game.Visual.RepeatedMeshRenderer.Cell>();
            public readonly global::System.Collections.Generic.List<global::Client.Game.Visual.RepeatedMeshRenderer.Slot> Slots = new global::System.Collections.Generic.List<global::Client.Game.Visual.RepeatedMeshRenderer.Slot>();
            public readonly global::System.Collections.Generic.Stack<int> FreeSlots = new global::System.Collections.Generic.Stack<int>();
            public int InstanceCount;

            // PORTED_RVA: 0x4ebd174
            public Batch()
            {
            }
        }

        private readonly global::System.Collections.Generic.List<bool> _groupsEnabled = new global::System.Collections.Generic.List<bool>();
        private readonly global::System.Collections.Generic.List<global::Client.Game.Visual.RepeatedMeshRenderer.Batch> _batches = new global::System.Collections.Generic.List<global::Client.Game.Visual.RepeatedMeshRenderer.Batch>();
        private readonly bool _supported;

        // PORTED_RVA: 0x4ebcd10
        public RepeatedMeshRenderer()
        {
            _supported = global::UnityEngine.SystemInfo.supportsInstancing;
        }

        // PORTED_RVA: 0x4ebce00
        public int CreateGroup(bool enabled)
        {
            _groupsEnabled.Add(enabled);
            return _groupsEnabled.Count - 1;
        }

        // PORTED_RVA: 0x4ebcec0
        public void SetGroupEnabled(int groupId, bool enabled)
        {
            _groupsEnabled[groupId] = enabled;
        }

        // PORTED_RVA: 0x4ebcf28
        public bool IsGroupEnabled(int groupId)
        {
            return _groupsEnabled[groupId];
        }

        // PORTED_RVA: 0x4ebcf80
        public int CreateBatch(int groupId, global::UnityEngine.Mesh mesh, int subMeshIndex, global::UnityEngine.Material material, int layer, global::UnityEngine.Rendering.ShadowCastingMode shadowCastingMode, bool receiveShadows, float cellSize)
        {
            bool _ = material.enableInstancing;
            global::Client.Game.Visual.RepeatedMeshRenderer.Batch batch = new global::Client.Game.Visual.RepeatedMeshRenderer.Batch
            {
                Group = groupId,
                Mesh = mesh,
                SubMeshIndex = subMeshIndex,
                CellSize = cellSize,
                MeshBounds = mesh.bounds,
                RenderParams = new global::UnityEngine.RenderParams(material)
                {
                    layer = layer,
                    shadowCastingMode = shadowCastingMode,
                    receiveShadows = receiveShadows,
                    lightProbeUsage = global::UnityEngine.Rendering.LightProbeUsage.Off,
                    motionVectorMode = global::UnityEngine.MotionVectorGenerationMode.ForceNoMotion,
                    reflectionProbeUsage = global::UnityEngine.Rendering.ReflectionProbeUsage.Off
                }
            };
            _batches.Add(batch);
            return _batches.Count - 1;
        }

        // PORTED_RVA: 0x4ebd2a4
        public global::Client.Game.Visual.RepeatedMeshRenderer.Handle Add(int batchId, in global::UnityEngine.Matrix4x4 localToWorld)
        {
            global::Client.Game.Visual.RepeatedMeshRenderer.Batch batch = _batches[batchId];
            global::UnityEngine.Bounds worldBounds = TransformBounds(in batch.MeshBounds, in localToWorld);
            global::System.ValueTuple<int, int> cellKey = CellKey(worldBounds.center, batch.CellSize);
            if (!batch.Cells.TryGetValue(cellKey, out global::Client.Game.Visual.RepeatedMeshRenderer.Cell cell))
            {
                cell = new global::Client.Game.Visual.RepeatedMeshRenderer.Cell
                {
                    Bounds = worldBounds
                };
                batch.Cells.Add(cellKey, cell);
            }
            else if (cell.Matrices.Count == 0)
            {
                cell.Bounds = worldBounds;
                cell.BoundsDirty = false;
            }
            else
            {
                cell.Bounds.Encapsulate(worldBounds);
            }

            int slotIndex = batch.FreeSlots.Count > 0 ? batch.FreeSlots.Pop() : AllocateSlot(batch);
            global::Client.Game.Visual.RepeatedMeshRenderer.Slot slot = batch.Slots[slotIndex];
            slot.CellKey = cellKey;
            slot.IndexInCell = cell.Matrices.Count;
            slot.Generation++;
            slot.Alive = true;
            batch.Slots[slotIndex] = slot;

            cell.Matrices.Add(localToWorld);
            cell.Slots.Add(slotIndex);
            batch.InstanceCount++;
            return new global::Client.Game.Visual.RepeatedMeshRenderer.Handle(batchId, slotIndex, slot.Generation);
        }

        // PORTED_RVA: 0x4ebdb18
        public void Remove(in global::Client.Game.Visual.RepeatedMeshRenderer.Handle handle)
        {
            if (!handle.IsValid)
            {
                return;
            }

            global::Client.Game.Visual.RepeatedMeshRenderer.Batch batch = _batches[handle.Batch];
            global::Client.Game.Visual.RepeatedMeshRenderer.Slot slot = batch.Slots[handle.Slot];
            if (!slot.Alive || slot.Generation != handle.Generation)
            {
                return;
            }

            global::Client.Game.Visual.RepeatedMeshRenderer.Cell cell = batch.Cells[slot.CellKey];
            int lastIndex = cell.Matrices.Count - 1;
            int indexInCell = slot.IndexInCell;
            if (indexInCell != lastIndex)
            {
                cell.Matrices[indexInCell] = cell.Matrices[lastIndex];
                int movedSlotIndex = cell.Slots[lastIndex];
                cell.Slots[indexInCell] = movedSlotIndex;
                global::Client.Game.Visual.RepeatedMeshRenderer.Slot movedSlot = batch.Slots[movedSlotIndex];
                movedSlot.IndexInCell = indexInCell;
                batch.Slots[movedSlotIndex] = movedSlot;
            }

            cell.Matrices.RemoveAt(lastIndex);
            cell.Slots.RemoveAt(lastIndex);
            cell.BoundsDirty = true;

            batch.Slots[handle.Slot] = new global::Client.Game.Visual.RepeatedMeshRenderer.Slot
            {
                Generation = slot.Generation
            };
            batch.FreeSlots.Push(handle.Slot);
            batch.InstanceCount--;
        }

        // PORTED_RVA: 0x4ebde3c
        public int GetInstanceCount(int batchId)
        {
            return _batches[batchId].InstanceCount;
        }

        // PORTED_RVA: 0x4ebdea0
        public int GetOccupiedCellCount(int batchId)
        {
            global::Client.Game.Visual.RepeatedMeshRenderer.Batch batch = _batches[batchId];
            int count = 0;
            foreach (global::Client.Game.Visual.RepeatedMeshRenderer.Cell cell in batch.Cells.Values)
            {
                if (cell.Matrices.Count > 0)
                {
                    count++;
                }
            }

            return count;
        }

        // PORTED_RVA: 0x4ebe04c
        public void Render()
        {
            if (!_supported)
            {
                return;
            }

            foreach (global::Client.Game.Visual.RepeatedMeshRenderer.Batch batch in _batches)
            {
                if (!_groupsEnabled[batch.Group])
                {
                    continue;
                }

                foreach (global::Client.Game.Visual.RepeatedMeshRenderer.Cell cell in batch.Cells.Values)
                {
                    int count = cell.Matrices.Count;
                    if (count == 0)
                    {
                        continue;
                    }

                    if (cell.BoundsDirty)
                    {
                        RecalculateBounds(batch, cell);
                    }

                    batch.RenderParams.worldBounds = cell.Bounds;
                    global::UnityEngine.Graphics.RenderMeshInstanced(batch.RenderParams, batch.Mesh, batch.SubMeshIndex, cell.Matrices, count, 0);
                }
            }
        }

        // PORTED_RVA: 0x4ebe5ec
        public void Dispose()
        {
            _batches.Clear();
            _groupsEnabled.Clear();
        }

        // PORTED_RVA: 0x4ebda34
        private static int AllocateSlot(global::Client.Game.Visual.RepeatedMeshRenderer.Batch batch)
        {
            batch.Slots.Add(default);
            return batch.Slots.Count - 1;
        }

        // PORTED_RVA: 0x4ebd84c
        private static global::System.ValueTuple<int, int> CellKey(global::UnityEngine.Vector3 worldPosition, float cellSize)
        {
            return new global::System.ValueTuple<int, int>(global::UnityEngine.Mathf.FloorToInt(worldPosition.x / cellSize), global::UnityEngine.Mathf.FloorToInt(worldPosition.z / cellSize));
        }

        // PORTED_RVA: 0x4ebe3e4
        private static void RecalculateBounds(global::Client.Game.Visual.RepeatedMeshRenderer.Batch batch, global::Client.Game.Visual.RepeatedMeshRenderer.Cell cell)
        {
            global::UnityEngine.Matrix4x4 first = cell.Matrices[0];
            global::UnityEngine.Bounds bounds = TransformBounds(in batch.MeshBounds, in first);
            for (int i = 1; i < cell.Matrices.Count; i++)
            {
                global::UnityEngine.Matrix4x4 matrix = cell.Matrices[i];
                bounds.Encapsulate(TransformBounds(in batch.MeshBounds, in matrix));
            }

            cell.Bounds = bounds;
            cell.BoundsDirty = false;
        }

        // PORTED_RVA: 0x4ebd728
        private static global::UnityEngine.Bounds TransformBounds(in global::UnityEngine.Bounds local, in global::UnityEngine.Matrix4x4 matrix)
        {
            global::UnityEngine.Vector3 localCenter = local.center;
            global::UnityEngine.Vector3 localExtents = local.extents;
            global::UnityEngine.Vector3 center = new global::UnityEngine.Vector3(
                localCenter.x * matrix.m00 + localCenter.y * matrix.m01 + localCenter.z * matrix.m02 + matrix.m03,
                localCenter.x * matrix.m10 + localCenter.y * matrix.m11 + localCenter.z * matrix.m12 + matrix.m13,
                localCenter.x * matrix.m20 + localCenter.y * matrix.m21 + localCenter.z * matrix.m22 + matrix.m23);
            global::UnityEngine.Vector3 extents = new global::UnityEngine.Vector3(
                global::UnityEngine.Mathf.Abs(matrix.m00) * localExtents.x + global::UnityEngine.Mathf.Abs(matrix.m01) * localExtents.y + global::UnityEngine.Mathf.Abs(matrix.m02) * localExtents.z,
                global::UnityEngine.Mathf.Abs(matrix.m10) * localExtents.x + global::UnityEngine.Mathf.Abs(matrix.m11) * localExtents.y + global::UnityEngine.Mathf.Abs(matrix.m12) * localExtents.z,
                global::UnityEngine.Mathf.Abs(matrix.m20) * localExtents.x + global::UnityEngine.Mathf.Abs(matrix.m21) * localExtents.y + global::UnityEngine.Mathf.Abs(matrix.m22) * localExtents.z);
            return new global::UnityEngine.Bounds(center, extents * 2f);
        }
    }
}
