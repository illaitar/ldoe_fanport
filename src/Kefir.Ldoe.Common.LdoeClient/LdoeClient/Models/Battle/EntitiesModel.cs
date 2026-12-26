// PORTED_CLASS: LdoeClient.Models.Battle.EntitiesModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Factories;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Utils;

namespace LdoeClient.Models.Battle
{
    public class EntitiesModel : IEntitiesModel, IListener
    {
        private readonly IBattleEntities _battleEntities;
        private readonly Dictionary<string, IBattleEntityContainer> _containers = new Dictionary<string, IBattleEntityContainer>();
        private readonly IBattleEntityModelFactory _entityModelFactory;
        private string _playerIndex = string.Empty;
        private int _clientIncrementId;

        // PORTED_RVA: 0x8a0c910
        // PORTED_RVA: 0x8a0c9c0
        public event Action<IBattleEntityContainer> ContainerAdded;

        // PORTED_RVA: 0x8a0ca70
        // PORTED_RVA: 0x8a0cb20
        public event Action<IBattleEntityContainer> ContainerRemoved;

        // PORTED_RVA: 0x8a0cbd0
        // PORTED_RVA: 0x8a0cc6c
        public event Action Updated;

        // PORTED_RVA: 0x8a0eee8
        public IBattleEntityContainer PlayerContainer => _containers[_playerIndex];

        // PORTED_RVA: 0x8a0ef3c
        public bool IsPlayerContainerExist => _containers.ContainsKey(_playerIndex);

        // PORTED_RVA: 0x8a0ef90
        public IEnumerable<IBattleEntityContainer> Containers => _containers.Values;

        // PORTED_RVA: 0x8a0cd08
        public EntitiesModel(IBattleEntities battleEntities, IBattleEntityModelFactory entityModelFactory)
        {
            _battleEntities = battleEntities;
            _entityModelFactory = entityModelFactory;
        }

        // PORTED_RVA: 0x8a0cde4
        public void AddListener()
        {
            _battleEntities.ServerEntities.Added += OnServerAdded;
            _battleEntities.ServerEntities.Removed += OnServerRemoved;
            _battleEntities.SimulatedEntities.Added += OnSimulatedAdded;
            _battleEntities.SimulatedEntities.Removed += OnSimulatedRemoved;
        }

        // PORTED_RVA: 0x8a0d260
        public void RemoveListener()
        {
            _battleEntities.ServerEntities.Added -= OnServerAdded;
            _battleEntities.ServerEntities.Removed -= OnServerRemoved;
            _battleEntities.SimulatedEntities.Added -= OnSimulatedAdded;
            _battleEntities.SimulatedEntities.Removed -= OnSimulatedRemoved;
        }

        // PORTED_RVA: 0x8a0d6dc
        private void OnServerAdded(IUpdater<IEntity> updater, bool isFirstUpdate)
        {
            IBattleEntityContainer container = CreateContainer(updater, out bool isNewContainer);
            IBattleEntityModel model = CreateModel(updater, LogChannel.SER_MODEL);
            container.AddServerModel(model, isFirstUpdate);
            ClientLogger.LogFormat(LogChannel.BATTLE_MODELS, "EntitiesModel.OnServerAdded entityId={0} isNewContainer={1}", updater.Entity.Id, isNewContainer);
            if (isNewContainer)
            {
                _containers.Add(container.Id, container);
                ContainerAdded?.Invoke(container);
            }
        }

        // PORTED_RVA: 0x8a0da50
        private IBattleEntityContainer CreateContainer(IUpdater<IEntity> updater, out bool isNewContainer)
        {
            isNewContainer = false;
            if (!_containers.TryGetValue(updater.Entity.Id, out IBattleEntityContainer container))
            {
                isNewContainer = true;
                return new BattleEntityContainer();
            }

            return container;
        }

        // PORTED_RVA: 0x8a0dcc4
        private void OnServerRemoved(IUpdater<IEntity> updater, bool instance)
        {
            IBattleEntityContainer container = _containers[updater.Entity.Id];
            ClientLogger.LogFormat(LogChannel.BATTLE_MODELS, "EntitiesModel.OnServerRemoved entityId={0} InitCount={1}", updater.Entity.Id, container.InitCount);
            container.RemoveServerModel(instance);
        }

        // PORTED_RVA: 0x8a0e0a0
        private void OnSimulatedAdded(IUpdater<IEntity> updater, bool isFirstUpdate)
        {
            IBattleEntityContainer container = _containers[updater.Entity.Id];
            ClientLogger.LogFormat(LogChannel.BATTLE_MODELS, "EntitiesModel.OnSimulatedAdded entityId={0} InitCount={1}", updater.Entity.Id, container.InitCount);
            container.AddSimulatedModel(CreateModel(updater, LogChannel.SIM_MODEL), isFirstUpdate);
        }

        // PORTED_RVA: 0x8a0e49c
        private void OnSimulatedRemoved(IUpdater<IEntity> updater, bool instance)
        {
            IBattleEntityContainer container = _containers[updater.Entity.Id];
            container.RemoveSimulatedModel(instance);
            ClientLogger.LogFormat(LogChannel.BATTLE_MODELS, "EntitiesModel.OnSimulatedRemoved entityId={0} InitCount={1}", updater.Entity.Id, container.InitCount);
            if (container.InitCount == 0)
            {
                CallContainerRemoved(container);
                _containers.Remove(container.Id);
            }
        }

        // PORTED_RVA: 0x8a0dbf4
        private IBattleEntityModel CreateModel(IUpdater<IEntity> updater, LogChannel logChannel)
        {
            _clientIncrementId++;
            return _entityModelFactory.Create(_clientIncrementId, _playerIndex, updater, logChannel);
        }

        // PORTED_RVA: 0x8a0e99c
        public void Clear()
        {
            ClientLogger.LogFormat(LogChannel.BATTLE_MODELS, "EntitiesModel.Clear playerKey={0}", _playerIndex);
            foreach (IBattleEntityContainer container in _containers.Values)
            {
                container.Clear();
                CallContainerRemoved(container);
            }

            _containers.Clear();
        }

        // PORTED_RVA: 0x8a0ec3c
        public void SetPlayerEntityKey(string playerKey, bool inBattle)
        {
            ClientLogger.LogFormat(LogChannel.BATTLE_MODELS, "EntitiesModel.SetPlayerEntityKey playerKey={0} inBattle={1}", playerKey, inBattle);
            if (inBattle)
            {
                _playerIndex = playerKey;
                _battleEntities.SetPlayerKey(int.Parse(playerKey));
            }
        }

        // PORTED_RVA: 0x8a0ee08
        public bool IsPlayer(string entityId)
        {
            return entityId == _playerIndex;
        }

        // PORTED_RVA: 0x8a0e980
        private void CallContainerRemoved(IBattleEntityContainer container)
        {
            ContainerRemoved?.Invoke(container);
        }

        // PORTED_RVA: 0x8a0ee1c
        public IBattleEntityContainer GetContainer(string id)
        {
            return _containers[id];
        }

        // PORTED_RVA: 0x8a0ee74
        public bool ContainsKey(string id)
        {
            return _containers.ContainsKey(id);
        }

        // PORTED_RVA: 0x8a0eecc
        public void AfterUpdate()
        {
            Updated?.Invoke();
        }
    }
}
