// PORTED_CLASS: LdoeClient.Models.Builder.BuilderGridFurnitureModel
using System;
using System.Collections.Generic;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Entities;
using Models.Builder;
using Models.Model.BuilderFurnitureState;
using Models.Model.FurnitureDescription;

namespace LdoeClient.Models.Builder
{
    public class BuilderGridFurnitureModel
    {
        private readonly IBuilder _builder;
        private readonly IEntitiesModel _entitiesModel;
        private readonly Dictionary<string, IBuilderComponentModel> _furnitures;

        // PORTED_RVA: 0x89ea9e4
        public event Action Changed;

        // PORTED_RVA: 0x89eab1c
        public BuilderGridFurnitureModel(IBuilder builder, IEntitiesModel entitiesModel)
        {
            _furnitures = new Dictionary<string, IBuilderComponentModel>();
            _builder = builder;
            _entitiesModel = entitiesModel;
        }

        // PORTED_RVA: 0x89eabd4
        public void Init()
        {
            foreach (IBattleEntityContainer container in _entitiesModel.Containers)
            {
                AddContainer(container);
            }
        }

        // PORTED_RVA: 0x89eaeec
        private void AddContainer(IBattleEntityContainer container)
        {
            if (_builder.IsBuilderEntity(container.Description))
            {
                IFurnitureEntityModel furnitureEntity = container.Server<IFurnitureEntityModel>();
                AddFurniture(furnitureEntity.BuilderComponentModel);
            }
        }

        // PORTED_RVA: 0x89eb664
        private void RemoveContainer(IBattleEntityContainer container)
        {
            if (_builder.IsBuilderEntity(container.Description))
            {
                RemoveFurniture(container.Id);
            }
        }

        // PORTED_RVA: 0x89eb130
        private void AddFurniture(IBuilderComponentModel component)
        {
            AddListeners(component);
            _furnitures.Add(component.Id, component);
            IFurnitureDescription description = component.Description;
            IBuilderFurnitureStateDescription stateDescription = description.States[component.State];
            _builder.OccupyFurniture(description, Convert.ToInt32(component.Id), component.Position, stateDescription.Size, component.State);
            CallChanged();
        }

        // PORTED_RVA: 0x89eb80c
        private void RemoveFurniture(string entityId)
        {
            IBuilderComponentModel component = _furnitures[entityId];
            RemoveListeners(component);
            _furnitures.Remove(entityId);
            _builder.FreeFurniture(component.Description, Convert.ToInt32(entityId), component.State);
            CallChanged();
        }

        // PORTED_RVA: 0x89ebd9c
        private void OnFurniturePositionChanged(IBuilderComponentModel component)
        {
            UpdateFurniture(component);
        }

        // PORTED_RVA: 0x89ec218
        private void OnFurnitureStateChanged(IBuilderComponentModel component)
        {
            UpdateFurniture(component);
        }

        // PORTED_RVA: 0x89ebda0
        private void UpdateFurniture(IBuilderComponentModel component)
        {
            int id = Convert.ToInt32(component.Id);
            IFurnitureDescription description = component.Description;
            _builder.FreeFurniture(description, id, component.State);
            _builder.OccupyFurniture(description, id, component.Position, component.StateDescription.Size, component.State);
            CallChanged();
        }

        // PORTED_RVA: 0x89eba6c
        private void AddListeners(IBuilderComponentModel component)
        {
            component.PositionChanged += OnFurniturePositionChanged;
            component.StateChanged += OnFurnitureStateChanged;
        }

        // PORTED_RVA: 0x89ebc10
        private void RemoveListeners(IBuilderComponentModel component)
        {
            component.PositionChanged -= OnFurniturePositionChanged;
            component.StateChanged -= OnFurnitureStateChanged;
        }

        // PORTED_RVA: 0x89ec21c
        private void OnContainerAdded(IBattleEntityContainer container)
        {
            AddContainer(container);
        }

        // PORTED_RVA: 0x89ec220
        private void OnContainerRemoved(IBattleEntityContainer container)
        {
            RemoveContainer(container);
        }

        // PORTED_RVA: 0x89ebbf4
        private void CallChanged()
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x89ec224
        public void AddListeners()
        {
            _entitiesModel.ContainerAdded += OnContainerAdded;
            _entitiesModel.ContainerRemoved += OnContainerRemoved;
        }

        // PORTED_RVA: 0x89ec3b4
        public void RemoveListeners()
        {
            _entitiesModel.ContainerAdded -= OnContainerAdded;
            _entitiesModel.ContainerRemoved -= OnContainerRemoved;
        }

        // PORTED_RVA: 0x89ec548
        public void Dispose()
        {
            foreach (IBuilderComponentModel component in _furnitures.Values)
            {
                RemoveListeners(component);
            }
            _furnitures.Clear();
        }
    }
}
