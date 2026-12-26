// PORTED_CLASS: LdoeClient.Models.Builder.BuilderGridCharacterModel
using System;
using System.Collections.Generic;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Entities;
using Models.Builder;
using Models.Maths;

namespace LdoeClient.Models.Builder
{
    public class BuilderGridCharacterModel
    {
        private readonly IBuilder _builder;
        private readonly IEntitiesModel _entitiesModel;
        private readonly Dictionary<string, IHealthBattleEntityModel> _battleCharacters;
        private readonly Dictionary<string, IBattleEntityContainer> _containers;
        private readonly BuilderBattleCharacterGridModel _builderBattleCharacterGridModel;

        // PORTED_RVA: 0x89e8b08
        public event Action Changed;

        // PORTED_RVA: 0x89e8c40
        public BuilderGridCharacterModel(IBuilder builder, IEntitiesModel entitiesModel)
        {
            _battleCharacters = new Dictionary<string, IHealthBattleEntityModel>();
            _containers = new Dictionary<string, IBattleEntityContainer>();
            _builder = builder;
            _entitiesModel = entitiesModel;
            _builderBattleCharacterGridModel = new BuilderBattleCharacterGridModel(_builder.Width, _builder.Height);
        }

        // PORTED_RVA: 0x89e8e74
        public void Init()
        {
            foreach (IBattleEntityContainer container in _entitiesModel.Containers)
            {
                AddContainer(container);
            }
        }

        // PORTED_RVA: 0x89e918c
        private void AddContainer(IBattleEntityContainer container)
        {
            if (container.Description.Id == "battle_character")
            {
                AddBattleCharacter(container);
            }
        }

        // PORTED_RVA: 0x89e98c4
        private void RemoveContainer(IBattleEntityContainer container)
        {
            if (container.Description.Id == "battle_character")
            {
                RemoveBattleCharacter(container);
            }
        }

        // PORTED_RVA: 0x89e92ec
        private void AddBattleCharacter(IBattleEntityContainer container)
        {
            IHealthBattleEntityModel battleCharacter = container.Server<IHealthBattleEntityModel>();
            if (!battleCharacter.HealthModel.IsLive)
            {
                return;
            }
            battleCharacter.HealthModel.Died += OnDied;
            IMoveModel moveModel = battleCharacter.MoveModel;
            moveModel.PositionChanged += OnBattleCharacterPositionChanged;
            _builder.GetCellIndexesByPosition(moveModel.Position, out int x, out int y);
            _builderBattleCharacterGridModel.Add(x, y);
            _battleCharacters.Add(container.Id, battleCharacter);
            _containers.Add(container.Id, container);
            CallChanged();
        }

        // PORTED_RVA: 0x89e9a24
        private void RemoveBattleCharacter(IBattleEntityContainer container)
        {
            if (!_containers.ContainsKey(container.Id))
            {
                return;
            }
            IHealthBattleEntityModel battleCharacter = _battleCharacters[container.Id];
            IMoveModel moveModel = battleCharacter.MoveModel;
            moveModel.PositionChanged -= OnBattleCharacterPositionChanged;
            battleCharacter.HealthModel.Died -= OnDied;
            _builder.GetCellIndexesByPosition(moveModel.Position, out int x, out int y);
            _builderBattleCharacterGridModel.Remove(x, y);
            _battleCharacters.Remove(container.Id);
            _containers.Remove(container.Id);
            CallChanged();
        }

        // PORTED_RVA: 0x89ea050
        private void OnBattleCharacterPositionChanged(Vector2D oldPosition, Vector2D newPosition)
        {
            _builder.GetCellIndexesByPosition(oldPosition, out int x, out int y);
            _builderBattleCharacterGridModel.Remove(x, y);
            _builder.GetCellIndexesByPosition(newPosition, out x, out y);
            _builderBattleCharacterGridModel.Add(x, y);
            CallChanged();
        }

        // PORTED_RVA: 0x89ea1e0
        private void OnDied(string id)
        {
            if (_containers.TryGetValue(id, out IBattleEntityContainer container))
            {
                RemoveBattleCharacter(container);
            }
        }

        // PORTED_RVA: 0x89ea25c
        public bool IsFree(int x, int y, Int2 size)
        {
            return _builderBattleCharacterGridModel.IsFree(x, y, size);
        }

        // PORTED_RVA: 0x89ea270
        private void OnContainerAdded(IBattleEntityContainer container)
        {
            AddContainer(container);
        }

        // PORTED_RVA: 0x89ea274
        private void OnContainerRemoved(IBattleEntityContainer container)
        {
            RemoveContainer(container);
        }

        // PORTED_RVA: 0x89ea034
        private void CallChanged()
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x89ea278
        public void AddListeners()
        {
            _entitiesModel.ContainerAdded += OnContainerAdded;
            _entitiesModel.ContainerRemoved += OnContainerRemoved;
        }

        // PORTED_RVA: 0x89ea408
        public void RemoveListeners()
        {
            _entitiesModel.ContainerAdded -= OnContainerAdded;
            _entitiesModel.ContainerRemoved -= OnContainerRemoved;
        }

        // PORTED_RVA: 0x89ea59c
        public void Dispose()
        {
            foreach (IHealthBattleEntityModel battleCharacter in _battleCharacters.Values)
            {
                battleCharacter.MoveModel.PositionChanged -= OnBattleCharacterPositionChanged;
                battleCharacter.HealthModel.Died -= OnDied;
            }
            _battleCharacters.Clear();
            _containers.Clear();
            _builderBattleCharacterGridModel.Clear();
        }
    }
}
