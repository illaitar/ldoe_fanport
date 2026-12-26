// PORTED_CLASS: Assets.Core.Models.Builder.Grid.EmptyBuilderGridModel
using System.Collections.Generic;
using Assets.Core.Models.SerializableModels;
using Core.Models.Builder.Grid.Cell;
using UnityEngine;

namespace Assets.Core.Models.Builder.Grid
{
    public class EmptyBuilderGridModel : IBuilderGridModel
    {
        // PORTED_RVA: 0x5ed6f68
        // PORTED_RVA: 0x5ed7004
        public event BuilderGridModelHandler Changed;

        // PORTED_RVA: 0x5ed70a0
        public int SizeX => 0;
        // PORTED_RVA: 0x5ed70a8
        public int SizeY => 0;
        // PORTED_RVA: 0x5ed70b0
        public BuilderGridCellModel this[int x, int y] => null;

        // PORTED_RVA: 0x5ed70b8
        public EmptyBuilderGridModel(int sizeX, int sizeY)
        {
        }

        // PORTED_RVA: 0x5ed70c0
        public IList<IndexedItem> GetRectItems(RectInt rect)
        {
            return null;
        }

        // PORTED_RVA: 0x5ed70c8
        public void SetItem(int x, int y, IndexedItem item)
        {
        }

        // PORTED_RVA: 0x5ed70cc
        public void SetRectItem(RectInt rect, IndexedItem item)
        {
        }

        // PORTED_RVA: 0x5ed70d0
        public void RemoveItem(int x, int y)
        {
        }

        // PORTED_RVA: 0x5ed70d4
        public void RemoveRectItem(RectInt rect)
        {
        }

        // PORTED_RVA: 0x5ed70d8
        public bool IsPointFree(int x, int y)
        {
            return false;
        }

        // PORTED_RVA: 0x5ed70e0
        public bool IsPointFree(int x, int y, IndexedItem translatedItem)
        {
            return false;
        }

        // PORTED_RVA: 0x5ed70e8
        public bool IsRectFree(RectInt rect)
        {
            return false;
        }

        // PORTED_RVA: 0x5ed70f0
        public bool IsRectFree(RectInt rect, IndexedItem translatedItem)
        {
            return false;
        }

        // PORTED_RVA: 0x5ed70f8
        public bool PointInsideGrid(int x, int y)
        {
            return false;
        }

        // PORTED_RVA: 0x5ed7100
        public bool RectInsideGrid(RectInt rect)
        {
            return false;
        }

        // PORTED_RVA: 0x5ed7108
        public void Clear()
        {
        }
    }
}
