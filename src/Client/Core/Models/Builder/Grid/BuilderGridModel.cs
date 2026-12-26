// PORTED_CLASS: Core.Models.Builder.Grid.BuilderGridModel
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Grid;
using Assets.Core.Models.SerializableModels;
using Core.Models.Builder.Grid.Cell;
using UnityEngine;

namespace Core.Models.Builder.Grid
{
    public class BuilderGridModel : IBuilderGridModel
    {
        // PORTED_RVA: 0x587b440
        public static readonly string[] Digits = GetDigitsStringEnumeration(400).ToArray();

        private readonly BuilderGridCellModel[,] _grid;

        // PORTED_RVA: 0x587a1e8
        public int SizeX { get; }

        // PORTED_RVA: 0x587a1f0
        public int SizeY { get; }

        // PORTED_RVA: 0x587a1f8
        public BuilderGridCellModel this[int x, int y] => _grid[y, x];

        // PORTED_RVA: 0x587a140
        // PORTED_RVA: 0x587b4bc
        private static IEnumerable<string> GetDigitsStringEnumeration(int maxDigit)
        {
            for (int i = 0; i <= maxDigit; i++)
            {
                yield return i.ToString();
            }
        }

        // PORTED_RVA: 0x587a244
        public BuilderGridModel(int sizeX, int sizeY)
        {
            SizeX = sizeX;
            SizeY = sizeY;
            _grid = new BuilderGridCellModel[sizeY, sizeX];
            for (int y = 0; y < sizeY; y++)
            {
                for (int x = 0; x < sizeX; x++)
                {
                    _grid[y, x] = new BuilderGridCellModel();
                }
            }
        }

        // PORTED_RVA: 0x587a38c
        public IList<IndexedItem> GetRectItems(RectInt rect)
        {
            IList<IndexedItem> items = new List<IndexedItem>();
            for (int y = rect.yMin; y < rect.yMax; y++)
            {
                for (int x = rect.xMin; x < rect.xMax; x++)
                {
                    IndexedItem item = _grid[y, x].Item;
                    if (item != null)
                    {
                        items.Add(item);
                    }
                }
            }

            return items;
        }

        // PORTED_RVA: 0x587a59c
        public void SetItem(int x, int y, IndexedItem item)
        {
            _grid[y, x].SetItem(item);
            MarkChanged();
        }

        // PORTED_RVA: 0x587a6d8
        public void SetRectItem(RectInt rect, IndexedItem item)
        {
            for (int y = rect.yMin; y < rect.yMax; y++)
            {
                for (int x = rect.xMin; x < rect.xMax; x++)
                {
                    SetItem(x, y, item);
                }
            }

            MarkChanged();
        }

        // PORTED_RVA: 0x587a7e0
        public void RemoveItem(int x, int y)
        {
            _grid[y, x].RemoveItem();
            MarkChanged();
        }

        // PORTED_RVA: 0x587a858
        public void RemoveRectItem(RectInt rect)
        {
            for (int y = rect.yMin; y < rect.yMax; y++)
            {
                for (int x = rect.xMin; x < rect.xMax; x++)
                {
                    RemoveItem(x, y);
                }
            }

            MarkChanged();
        }

        // PORTED_RVA: 0x587a950
        public bool IsPointFree(int x, int y)
        {
            return _grid[y, x].Item == null;
        }

        // PORTED_RVA: 0x587a9ac
        public bool IsPointFree(int x, int y, IndexedItem translatedItem)
        {
            IndexedItem item = _grid[y, x].Item;
            if (item == null)
            {
                return true;
            }

            return translatedItem.Id == item.Id && translatedItem.Index == item.Index;
        }

        // PORTED_RVA: 0x587aa4c
        public bool IsRectFree(RectInt rect)
        {
            return GetRectItems(rect).Count == 0;
        }

        // PORTED_RVA: 0x587ab18
        public bool IsRectFree(RectInt rect, IndexedItem translatedItem)
        {
            foreach (IndexedItem item in GetRectItems(rect))
            {
                if (translatedItem != null && (translatedItem.Id != item.Id || translatedItem.Index != item.Index))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x587ae1c
        public bool PointInsideGrid(int x, int y)
        {
            return x >= 0 && y >= 0 && x < SizeX && y < SizeY;
        }

        // PORTED_RVA: 0x587ae48
        public bool RectInsideGrid(RectInt rect)
        {
            return rect.xMin >= 0 && rect.yMin >= 0 && rect.xMax - 1 < SizeX && rect.yMax - 1 < SizeY;
        }

        // PORTED_RVA: 0x587af40
        public void Clear()
        {
            for (int y = 0; y < SizeY; y++)
            {
                for (int x = 0; x < SizeX; x++)
                {
                    _grid[y, x].RemoveItem();
                }
            }

            MarkChanged();
        }

        // PORTED_RVA: 0x587afe4
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool hasPrevRow = false;
            for (int y = 0; y < SizeY; y++)
            {
                if (hasPrevRow)
                {
                    writer.NextValue();
                }

                writer.WriteKey(Digits[y]);
                writer.WriteDictionaryStart();
                bool hasPrevCell = false;
                for (int x = 0; x < SizeX; x++)
                {
                    BuilderGridCellModel cell = _grid[y, x];
                    if (cell.Item != null)
                    {
                        if (hasPrevCell)
                        {
                            writer.NextValue();
                        }

                        writer.WriteKeyValue(Digits[x], cell);
                        hasPrevCell = true;
                    }
                }

                writer.WriteDictionaryEnd();
                hasPrevRow = true;
            }

            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x587a610
        private void MarkChanged()
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }
    }
}
