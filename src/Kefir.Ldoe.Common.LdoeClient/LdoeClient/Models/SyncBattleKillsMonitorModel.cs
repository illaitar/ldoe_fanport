// PORTED_CLASS: LdoeClient.Models.SyncBattleKillsMonitorModel
using System;
using System.Collections.Generic;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Entities;
using Models.BattleType;

namespace LdoeClient.Models
{
    public class SyncBattleKillsMonitorModel
    {
        private struct EnemyData
        {
            public readonly IBattleEntityContainer Container;
            public readonly IEnemyEntityModel SimulatedModel;

            // PORTED_RVA: 0x8949ac8
            public EnemyData(IBattleEntityContainer container, IEnemyEntityModel simulatedModel)
            {
                Container = container;
                SimulatedModel = simulatedModel;
            }
        }

        private readonly IBattleModel _battleModel;
        private readonly IBattleSessionModel _battleSessionModel;
        private readonly IEntitiesModel _entitiesModel;
        private readonly Dictionary<string, EnemyData> _registeredEnemies = new Dictionary<string, EnemyData>(100);

        // PORTED_RVA: 0x89492d4
        // PORTED_RVA: 0x8949384
        public event Action<string, BattleType> MobDied;

        // PORTED_RVA: 0x8949434
        public SyncBattleKillsMonitorModel(IBattleModel battleModel, IBattleSessionModel battleSessionModel, IEntitiesModel entitiesModel)
        {
            _battleModel = battleModel;
            _battleSessionModel = battleSessionModel;
            _entitiesModel = entitiesModel;
        }

        // PORTED_RVA: 0x8949504
        private void OnMobDied(string entityId)
        {
            if (_registeredEnemies.TryGetValue(entityId, out EnemyData enemyData))
            {
                MobDied?.Invoke(enemyData.Container.CharacterDescription.Id, _battleModel.CurrentBattleType);
            }
        }

        // PORTED_RVA: 0x8949700
        private void TryRegisterModel(IBattleEntityContainer container)
        {
            if (container.Description.Id != "enemy")
            {
                return;
            }

            IEnemyEntityModel simulatedModel = container.Simulated<IEnemyEntityModel>();
            if (simulatedModel != null)
            {
                _registeredEnemies.Add(container.Id, new EnemyData(container, simulatedModel));
                simulatedModel.HealthModel.Died += OnMobDied;
            }
        }

        // PORTED_RVA: 0x8949af8
        private void UnregisterModel(IBattleEntityContainer container)
        {
            if (_registeredEnemies.TryGetValue(container.Id, out EnemyData enemyData))
            {
                enemyData.SimulatedModel.HealthModel.Died -= OnMobDied;
            }

            _registeredEnemies.Remove(container.Id);
        }

        // PORTED_RVA: 0x8949da8
        private void RegisterContainer(IBattleEntityContainer container)
        {
            TryRegisterModel(container);
            container.SimulatedAdded += OnSimulatedEntityAdded;
            container.SimulatedRemoved += OnSimulatedEntityRemoved;
        }

        // PORTED_RVA: 0x8949f54
        private void UnregisterContainer(IBattleEntityContainer container)
        {
            UnregisterModel(container);
            container.SimulatedAdded -= OnSimulatedEntityAdded;
            container.SimulatedRemoved -= OnSimulatedEntityRemoved;
        }

        // PORTED_RVA: 0x894a100
        private void OnSimulatedEntityAdded(IBattleEntityContainer container, bool instantly)
        {
            TryRegisterModel(container);
        }

        // PORTED_RVA: 0x894a104
        private void OnSimulatedEntityRemoved(IBattleEntityContainer container, bool instantly)
        {
            UnregisterModel(container);
        }

        // PORTED_RVA: 0x894a108
        private void EntitiesModelOnContainerAdded(IBattleEntityContainer container)
        {
            RegisterContainer(container);
        }

        // PORTED_RVA: 0x894a10c
        private void EntitiesModelOnContainerRemoved(IBattleEntityContainer container)
        {
            UnregisterContainer(container);
        }

        // PORTED_RVA: 0x894a110
        private void OnBattleStarted()
        {
            foreach (IBattleEntityContainer container in _entitiesModel.Containers)
            {
                RegisterContainer(container);
            }

            _entitiesModel.ContainerAdded += EntitiesModelOnContainerAdded;
            _entitiesModel.ContainerRemoved += EntitiesModelOnContainerRemoved;
        }

        // PORTED_RVA: 0x894a578
        private void OnBattleClosed()
        {
            _entitiesModel.ContainerAdded -= EntitiesModelOnContainerAdded;
            foreach (KeyValuePair<string, EnemyData> pair in _registeredEnemies)
            {
                UnregisterContainer(pair.Value.Container);
            }

            _registeredEnemies.Clear();
        }

        // PORTED_RVA: 0x894a798
        public void AddListeners()
        {
            _battleModel.BattleStarted += OnBattleStarted;
            _battleSessionModel.CurrentBattleSessionClosed += OnBattleClosed;
        }

        // PORTED_RVA: 0x894a938
        public void RemoveListeners()
        {
            _battleModel.BattleStarted -= OnBattleStarted;
            _battleSessionModel.CurrentBattleSessionClosed -= OnBattleClosed;
        }
    }
}
