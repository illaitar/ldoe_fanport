// PORTED_CLASS: LdoeClient.Models.Builder.BuilderModel
using System;
using Framework.Legacy.Core.Collection;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Entities;
using Models.Maths;
using Models.Model.FurnitureDescription;

namespace LdoeClient.Models.Builder
{
    public class BuilderModel : IBuilderModel
    {
        private readonly IEntitiesModel _entitiesModel;
        private readonly IReadOnlyCollection<IFurnitureDescription> _furnitureDescriptions;
        private IBuilderObjectModel _builderObjectModel;
        private bool _isBuilderModeEnabled;
        private IBuilderGridModel _builderGridModel;
        private BuilderFillFurniture _builderFillFurniture;
        private Int2 _startDraftPosition;

        // PORTED_RVA: 0x89edd9c
        public event BuilderModeHandler ModeChanged;

        // PORTED_RVA: 0x89eded4
        public event Action<bool> BuilderObjectCreated;

        // PORTED_RVA: 0x89ee034
        public event Action<bool> BuilderObjectCleared;

        // PORTED_RVA: 0x89eee34
        public bool IsBuilderModeEnabled => _isBuilderModeEnabled;

        // PORTED_RVA: 0x89eee3c
        public IBuilderObjectModel BuilderObjectModel => _builderObjectModel;

        // PORTED_RVA: 0x89eee44
        public IBuilderGridModel BuilderGridModel => _builderGridModel;

        // PORTED_RVA: 0x89ee194
        public BuilderModel(IEntitiesModel entitiesModel, IReadOnlyCollection<IFurnitureDescription> furnitureDescriptions)
        {
            _entitiesModel = entitiesModel;
            _furnitureDescriptions = furnitureDescriptions;
        }

        // PORTED_RVA: 0x89ee1d8
        public void Init(IBuilderGridModel builderGridModel)
        {
            _builderGridModel = builderGridModel;
            _builderGridModel.Init();
            _builderGridModel.AddListener();
        }

        // PORTED_RVA: 0x89ee304
        public void SetDraftObjectModel(string furnitureId, Vector2D position)
        {
            _builderGridModel.GetCellIndexesByPosition(position, out int x, out int y);
            _startDraftPosition = new Int2(x, y);
            CreateBuilderDraftObjectModel(furnitureId, _startDraftPosition, 0);
        }

        // PORTED_RVA: 0x89ee62c
        public void SetEntityEditObjectModel(IFurnitureEntityModel entityModel, Int2 indexes, int state)
        {
            BuilderEntityEditObjectModel model = new BuilderEntityEditObjectModel(entityModel, indexes, state, _builderGridModel);
            model.AddListeners();
            SetBuilderObjectModel(model, true);
            _entitiesModel.ContainerRemoved += OnContainerRemoved;
        }

        // PORTED_RVA: 0x89ee7ec
        public void SetSlotEditObjectModel(IFurnitureEntityModel entityModel, Int2 indexes, int state)
        {
            BuilderSlotEditObjectModel model = new BuilderSlotEditObjectModel(entityModel, indexes, state, _builderGridModel);
            model.AddListeners();
            SetBuilderObjectModel(model, true);
            _entitiesModel.ContainerRemoved += OnContainerRemoved;
        }

        // PORTED_RVA: 0x89eeadc
        private void OnContainerRemoved(IBattleEntityContainer container)
        {
            if (((BuilderEditObjectModel)_builderObjectModel).EntityId == container.Id)
            {
                ClearBuilderObjectModel(true);
            }
        }

        // PORTED_RVA: 0x89ee408
        private void CreateBuilderDraftObjectModel(string furnitureId, Int2 indexes, int state)
        {
            IFurnitureDescription furnitureDescription = _furnitureDescriptions[furnitureId];
            BuilderDraftObjectModel draftObjectModel = new BuilderDraftObjectModel(furnitureDescription, indexes, state, _builderGridModel);
            SetBuilderObjectModel(draftObjectModel, false);
            _builderFillFurniture = new BuilderFillFurniture(_builderGridModel, _builderObjectModel);
            _builderFillFurniture.Start();
            _builderObjectModel.SetPivotCellIndexes(_builderFillFurniture.Indexes);
        }

        // PORTED_RVA: 0x89ee790
        private void SetBuilderObjectModel(IBuilderObjectModel objectModel, bool edit)
        {
            ClearBuilderObjectModel(false);
            _builderObjectModel = objectModel;
            BuilderObjectCreated?.Invoke(edit);
        }

        // PORTED_RVA: 0x89eec00
        public void ClearBuilderObjectModel(bool isRemoved)
        {
            if (_builderObjectModel == null)
            {
                return;
            }
            BuilderObjectCleared?.Invoke(isRemoved);
            if (_builderObjectModel is BuilderEditObjectModel)
            {
                _entitiesModel.ContainerRemoved -= OnContainerRemoved;
            }
            _builderObjectModel.RemoveListeners();
            _builderObjectModel = null;
        }

        // PORTED_RVA: 0x89eee00
        public void SetBuilderMode(bool enable)
        {
            if (_isBuilderModeEnabled != enable)
            {
                _isBuilderModeEnabled = enable;
                ModeChanged?.Invoke(enable);
            }
        }

        // PORTED_RVA: 0x89eee4c
        public void Clear()
        {
            if (_builderGridModel != null)
            {
                _builderGridModel.RemoveListener();
                _builderGridModel.Dispose();
                _builderGridModel = null;
            }
            ClearBuilderObjectModel(false);
            SetBuilderMode(false);
            _builderFillFurniture = null;
            _entitiesModel.ContainerRemoved -= OnContainerRemoved;
        }
    }
}
