// PORTED_CLASS: Models.BuilderGrid.BuilderGrid
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;
using Models.BuilderGridLayer;
using Models.Maths;
using Models.Model.BuilderLayerDescription;
using Models.Model.BuilderSettings;
using Models.NavigationGrid.NavGrid;

namespace Models.BuilderGrid
{
    public class BuilderGrid : IBuilderGrid
    {
        private readonly int _width;
        private readonly int _height;
        private readonly float _startX;
        private readonly float _startY;
        private readonly float _cellSize;
        private readonly ICollection<int> _unlockedCells = new HashSet<int>();
        private readonly IDictionary<IBuilderLayerDescription, IBuilderGridLayer> _layers = new Dictionary<IBuilderLayerDescription, IBuilderGridLayer>();

        // PORTED_RVA: 0x8c4c18c
        public int Width => _width;

        // PORTED_RVA: 0x8c4c194
        public int Height => _height;

        // PORTED_RVA: 0x8c4c19c
        public float StartX => _startX;

        // PORTED_RVA: 0x8c4c1a4
        public float StartY => _startY;

        // PORTED_RVA: 0x8c4c1ac
        public float CellSize => _cellSize;

        // PORTED_RVA: 0x8c4b878
        public BuilderGrid(IBuilderSettingsDescription builderSettings, INavGrid navGrid, Framework.Legacy.Core.Collection.IReadOnlyCollection<IBuilderLayerDescription> builderLayers)
        {
            if (builderSettings == null)
            {
                throw new ArgumentException("wrong builderSettings argument");
            }
            if (navGrid == null)
            {
                throw new ArgumentException("wrong navGrid argument");
            }
            if (builderLayers == null)
            {
                throw new ArgumentException("wrong builderLayers argument");
            }

            int navWidth = navGrid.Width;
            int navHeight = navGrid.Height;
            float navCellSize = navGrid.CellSize;
            float navStartX = navGrid.StartX;
            float navStartY = navGrid.StartY;

            int navCellsInBuilderCell = builderSettings.NavigationCellsInBuilderCell;
            Int2 size = builderSettings.Size;
            if (size.x > (navWidth - 1) / navCellsInBuilderCell || size.y > (navHeight - 1) / navCellsInBuilderCell)
            {
                throw new ArgumentException("wrong builderSettings grid size");
            }

            _width = size.x;
            _height = size.y;
            if (_width <= 0 || _height <= 0)
            {
                throw new ArgumentException("not recommended navGrid params");
            }

            _cellSize = navCellSize * navCellsInBuilderCell;
            _startX = navStartX + navCellSize * (navWidth / 2 + builderSettings.NavigationCellsOffset.x) - _width * _cellSize * 0.5f;
            _startY = navStartY + navCellSize * (navHeight / 2 + builderSettings.NavigationCellsOffset.y) - _height * _cellSize * 0.5f;

            foreach (IBuilderLayerDescription layer in builderLayers)
            {
                _layers.Add(layer, new BuilderGridLayer.BuilderGridLayer(builderSettings));
            }
        }

        // PORTED_RVA: 0x8c4c1b4
        public void GetCellIndexesByPosition(Vector2D position, out int x, out int y)
        {
            float dx = position.x - _startX;
            float dy = position.y - _startY;
            x = (int)(dx / _cellSize);
            y = (int)(dy / _cellSize);
            if (dx < 0f)
            {
                x--;
            }
            if (dy < 0f)
            {
                y--;
            }
        }

        // PORTED_RVA: 0x8c4c224
        public Vector2D GetCellPosition(int x, int y)
        {
            return new Vector2D(_startX + _cellSize * x, _startY + _cellSize * y);
        }

        // PORTED_RVA: 0x8c4c260
        public Vector2D GetCellCenterPosition(int x, int y)
        {
            return GetCellPosition(x, y) + new Vector2D(_cellSize, _cellSize) * 0.5f;
        }

        // PORTED_RVA: 0x8c4c328
        public bool IsLocked(int x, int y)
        {
            return !_unlockedCells.Contains(GetCellIndex(x, y));
        }

        // PORTED_RVA: 0x8c4c3fc
        public void Unlock(int x, int y)
        {
            _unlockedCells.Add(GetCellIndex(x, y));
        }

        // PORTED_RVA: 0x8c4c4b8
        public bool TryGetId(IBuilderLayerDescription layer, int x, int y, out int id)
        {
            return _layers[layer].TryGetId(x, y, out id);
        }

        // PORTED_RVA: 0x8c4c5fc
        public bool IsFree(IBuilderLayerDescription layer, Int2 position, Int2 size)
        {
            return IsFree(layer, position, size, -1);
        }

        // PORTED_RVA: 0x8c4c604
        public bool IsFree(IBuilderLayerDescription layer, Int2 position, Int2 size, int ignoreId)
        {
            return _layers[layer].IsFree(position.x, position.y, size.x, size.y, ignoreId);
        }

        // PORTED_RVA: 0x8c4c754
        public void Occupy(IBuilderLayerDescription layer, int id, Int2 position, Int2 size)
        {
            _layers[layer].Occupy(position.x, position.y, size.x, size.y, id);
        }

        // PORTED_RVA: 0x8c4c8a4
        public void Free(IBuilderLayerDescription layer, int id)
        {
            _layers[layer].Free(id);
        }

        // PORTED_RVA: 0x8c4c3f0
        private int GetCellIndex(int x, int y)
        {
            return x + _width * y;
        }
    }
}
