// PORTED_CLASS: LdoeClient.Models.Builder.BuilderGridModel
using System;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Ecs.Collection;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Fields.Base;
using Models.Builder;
using Models.Maths;
using Models.Model.BuilderLayerDescription;
using Models.Model.BuilderLimit;
using Models.Model.FurnitureDescription;

namespace LdoeClient.Models.Builder
{
    public class BuilderGridModel : IBuilderGridModel, IListener
    {
#pragma warning disable 0649
        private Action Changed;
#pragma warning restore 0649
        private readonly IBuilder _builder;
        private readonly IEntitiesModel _entitiesModel;
        private readonly IModels<IBuilderLimit> _furnitureLimits;
        private readonly BuilderGridFurnitureModel _builderGridFurnitureModel;
        private readonly BuilderGridCharacterModel _builderGridCharacterModel;
        private readonly IBuilderLayerDescription _carpetsLayerDescription;
        private readonly IBuilderLayerDescription _furnitureLayerDescription;

        // PORTED_RVA: 0x89ec8e8
        public float StartX => _builder.StartX;

        // PORTED_RVA: 0x89ec98c
        public float StartY => _builder.StartY;

        // PORTED_RVA: 0x89eca30
        public float CellSize => _builder.CellSize;

        // PORTED_RVA: 0x89ed544
        public BuilderGridValue LocationGridValue =>
            new BuilderGridValue(_builder.Width, _builder.Height, _builder.CellSize, _builder.StartX, _builder.StartY);

        // PORTED_RVA: 0x89ec6b8
        public BuilderGridModel(
            IBuilder builder,
            IEntitiesModel entitiesModel,
            IModels<IBuilderLimit> furnitureLimits,
            IReadOnlyCollection<IBuilderLayerDescription> builderLayerDescriptions)
        {
            _builder = builder;
            _entitiesModel = entitiesModel;
            _furnitureLimits = furnitureLimits;
            _builderGridFurnitureModel = new BuilderGridFurnitureModel(builder, entitiesModel);
            _builderGridCharacterModel = new BuilderGridCharacterModel(builder, entitiesModel);
            _carpetsLayerDescription = builderLayerDescriptions["carpets"];
            _furnitureLayerDescription = builderLayerDescriptions["furniture"];
        }

        // PORTED_RVA: 0x89ecad4
        public bool CheckGridBuildFurniture(IFurnitureDescription furniture, int x, int y, int state)
        {
            return _builder.CheckGridBuildFurniture(furniture, x, y, state);
        }

        // PORTED_RVA: 0x89ecba8
        public bool CheckGridBuildFurniture(IFurnitureDescription furniture, Int2 position, Int2 size, int entityId)
        {
            if (!CheckObjectUnlock(position, size))
            {
                return false;
            }
            if (!furniture.OccupyGrid)
            {
                return true;
            }
            return _builder.IsFreeBuilderGridCell(furniture.Layer, position, size, entityId);
        }

        // PORTED_RVA: 0x89ecea8
        public bool CheckGridBuildBattleCharacter(int x, int y, Int2 size)
        {
            return _builderGridCharacterModel.IsFree(x, y, size);
        }

        // PORTED_RVA: 0x89ecec8
        public void GetCellIndexesByPosition(Vector2D position, out int x, out int y)
        {
            _builder.GetCellIndexesByPosition(position, out x, out y);
        }

        // PORTED_RVA: 0x89ecf9c
        public Vector2D GetCellCenterPosition(int x, int y)
        {
            return _builder.GetCellCenterPosition(x, y);
        }

        // PORTED_RVA: 0x89ed058
        public bool IsFreeBuilderGridCell(IBuilderLayerDescription layer, int x, int y)
        {
            return _builder.IsFreeBuilderGridCell(layer, x, y);
        }

        // PORTED_RVA: 0x89ed11c
        public bool IsLockedBuilderGridCell(int x, int y)
        {
            return _builder.IsLockedBuilderGridCell(x, y);
        }

        // PORTED_RVA: 0x89ed1d8
        public bool CheckWallsBuildFurniture(IFurnitureDescription furniture, Int2 position, int state)
        {
            return _builder.CheckWallsBuildFurniture(furniture, position.x, position.y, state);
        }

        // PORTED_RVA: 0x89ed2a0
        public bool CheckWallsBuildFurniture(IFurnitureDescription furniture, Int2 position, int state, int entityId)
        {
            return _builder.CheckWallsBuildFurniture(furniture, position.x, position.y, state, entityId);
        }

        // PORTED_RVA: 0x89ed378
        public bool ContainsWallCollisionBetweenCells(int x1, int y1, int x2, int y2)
        {
            return _builder.ContainsWallCollisionBetweenCells(x1, y1, x2, y2);
        }

        // PORTED_RVA: 0x89ed44c
        public bool CheckGridBuildSpaceAvailable(Int2 position)
        {
            BuilderGridValue gridValue = LocationGridValue;
            return IsCellInsideGrid(gridValue, position) && !_builder.IsLockedBuilderGridCell(position.x, position.y);
        }

        // PORTED_RVA: 0x89ed7e0
        public bool CheckCollisionsBuildFurniture(IFurnitureDescription furniture, Int2 position, int state)
        {
            return _builder.CheckCollisionsBuildFurniture(furniture, position.x, position.y, state);
        }

        // PORTED_RVA: 0x89ed8a8
        public bool TryGetFurnitureEntityIndexByGridPosition(IBuilderLayerDescription layer, Int2 index, out IBattleEntityContainer container)
        {
            if (_builder.TryGetFurnitureEntityIndexByGridPosition(layer, index.x, index.y, out int entityIndex))
            {
                container = _entitiesModel.GetContainer(entityIndex.ToString());
                return true;
            }
            container = null;
            return false;
        }

        // PORTED_RVA: 0x89ed7b4
        private bool IsCellInsideGrid(BuilderGridValue value, Int2 position)
        {
            return position.x >= 0 && position.y >= 0 && position.x < value.Width && position.y < value.Height;
        }

        // PORTED_RVA: 0x89ecd84
        private bool CheckObjectUnlock(Int2 position, Int2 size)
        {
            for (int x = position.x; x < position.x + size.x; x++)
            {
                for (int y = position.y; y < position.y + size.y; y++)
                {
                    if (_builder.IsLockedBuilderGridCell(x, y))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        // PORTED_RVA: 0x89eda3c
        private void OnCharacterChanged()
        {
            CallChanged();
        }

        // PORTED_RVA: 0x89eda74
        private void OnFurnitureChanged()
        {
            CallChanged();
        }

        // PORTED_RVA: 0x89eda58
        private void CallChanged()
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x89edaa0
        public void AddListener()
        {
            _builderGridCharacterModel.Changed += OnCharacterChanged;
            _builderGridFurnitureModel.Changed += OnFurnitureChanged;
            _builderGridFurnitureModel.AddListeners();
            _builderGridCharacterModel.AddListeners();
        }

        // PORTED_RVA: 0x89edb88
        public void RemoveListener()
        {
            _builderGridFurnitureModel.RemoveListeners();
            _builderGridCharacterModel.RemoveListeners();
            _builderGridCharacterModel.Changed -= OnCharacterChanged;
            _builderGridFurnitureModel.Changed -= OnFurnitureChanged;
        }

        // PORTED_RVA: 0x89edc70
        public void Init()
        {
            _builderGridCharacterModel.Init();
            _builderGridFurnitureModel.Init();
        }

        // PORTED_RVA: 0x89edc98
        public void Dispose()
        {
            _builderGridCharacterModel.Dispose();
            _builderGridFurnitureModel.Dispose();
        }
    }
}
