// PORTED_CLASS: LdoeClient.Models.Battle.ClientWorldEntities
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using LdoeClient.Controllers.Battle.ClientDebugger;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Utils;
using Models.AnalyticsAgent;
using Models.BattleAgent;
using Models.BattleSaveNotifier;
using Models.Entities;
using Models.EntitiesAgent;
using Models.EntityGroups;
using Models.Model.SelectedBattleAgent;
using Models.PvpInfo;
using Models.PvpKillsModel;

namespace LdoeClient.Models.Battle
{
    public class ClientWorldEntities : IClientWorldEntities, IListener
    {
        private readonly ClientClientWorldEntities _entities = new ClientClientWorldEntities();
        private readonly Dictionary<int, IUpdater<IEntity>> _updaters = new Dictionary<int, IUpdater<IEntity>>();
        private readonly IEntityContext _entityContext;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<IEntityDescription> _entitiesDescriptions;
        private readonly bool _isSimulated;
        private readonly IBinaryEntitiesLogModel _binaryEntitiesLogModel;
        private readonly IEntitiesAgent _entitiesAgent;
        private readonly IBattleWorldModel _worldModel;
        private IUpdater<IBattleCharacterEntity> _playerUpdater;

        // PORTED_RVA: 0x8a07418
        public event Action EventFirstUpdate;

        // PORTED_RVA: 0x8a07550
        public event AddUpdaterHandler Added;

        // PORTED_RVA: 0x8a07688
        public event Action<long, IEntity> Updated;

        // PORTED_RVA: 0x8a077e8
        public event RemoveUpdaterHandler Removed;

        // PORTED_RVA: 0x8a0984c
        public IEntitiesAgent EntitiesAgent
        {
            get
            {
                return _entitiesAgent;
            }
        }

        // PORTED_RVA: 0x8a09854
        public IBattleWorldModel WorldModel
        {
            get
            {
                return _worldModel;
            }
        }

        // PORTED_RVA: 0x8a07920
        public ClientWorldEntities(
            IEntityContext entityContext,
            INow now,
            bool isSimulated,
            IBinaryEntitiesLogModel binaryEntitiesLogModel,
            IBattleModel battleModel,
            IPlayerUidProvider uidProvider,
            IBadWordsModel badWordsModel)
        {
            _entityContext = entityContext;
            _entitiesDescriptions = entityContext.References.Get<IEntityDescription>("entities");
            _binaryEntitiesLogModel = binaryEntitiesLogModel;
            _isSimulated = isSimulated;
            BattleWorldEntity battleWorldEntity = new BattleWorldEntity("battle_world", _entitiesDescriptions["battle_world"], entityContext);
            _worldModel = new BattleWorldModel(battleWorldEntity, entityContext.References, now, isSimulated, battleModel, uidProvider, badWordsModel);
            _entitiesAgent = new EntitiesAgent(_entities);
        }

        // PORTED_RVA: 0x8a07d4c
        public void AddCharacterEntity(long ts, string entityId, int index, IValue value, bool isFirstUpdate, bool binaryRepresentation)
        {
            AddUpdateEntity(ts, entityId, index, "battle_character", value, isFirstUpdate, binaryRepresentation);
        }

        // PORTED_RVA: 0x8a07de8
        public void AddUpdateEntity(long ts, string entityId, int index, string descriptionId, IValue value, bool isFirstUpdate, bool binaryRepresentation)
        {
            bool isNew = !_updaters.TryGetValue(index, out IUpdater<IEntity> updater);
            if (isNew)
            {
                if (entityId == _playerUpdater.Entity.Id)
                {
                    updater = _isSimulated
                        ? new EmptyUpdater<IBattleCharacterEntity>(_playerUpdater.Entity)
                        : _playerUpdater;
                }
                else
                {
                    IEntity entity = _entityContext.Factories
                        .Get<IEntity, Tuple<string, IEntityDescription, IEntityContext>>()
                        .Build(new Tuple<string, IEntityDescription, IEntityContext>(entityId, _entitiesDescriptions[descriptionId], _entityContext));
                    string replicationGroup;
                    if (entity.Description.Id == "battle_character")
                    {
                        SetBattleAgent(entity);
                        replicationGroup = "client_other";
                    }
                    else
                    {
                        replicationGroup = "regular";
                    }

                    updater = GetUpdater(entity, replicationGroup, _binaryEntitiesLogModel, _isSimulated, binaryRepresentation);
                }

                _entities.Add(updater.Entity, index);
                _updaters.Add(index, updater);
            }

            updater.From(ts, value);
            if (isNew)
            {
                CallAdded(updater, isFirstUpdate);
            }
            else
            {
                CallUpdated(ts, updater.Entity);
            }
        }

        // PORTED_RVA: 0x8a0862c
        private void SetBattleAgent(IEntity entity)
        {
            BattleAgent battleAgent = new BattleAgent(
                _worldModel.Random,
                _worldModel.LocationDescription,
                _worldModel.ProceduralLocationDescription,
                new EntityGroups(),
                _worldModel.BattleDescription,
                new EmptyAnalyticsAgent(),
                new EmptyPvpKillsModel(),
                _worldModel.ServerCharacters,
                new EmptyPvpInfo(),
                new BattleSaveNotifier());
            entity.Get<ISelectedBattleAgent>("battle_agent").Value = battleAgent;
        }

        // PORTED_RVA: 0x8a08af4
        private IUpdater<IEntity> GetUpdater(
            IEntity entityToUpdate,
            string replicationGroup,
            IBinaryEntitiesLogModel logModel,
            bool isSimulated,
            bool binaryRepresentation)
        {
            if (entityToUpdate is IBattleCharacterEntity battleCharacter)
            {
                return new BinaryEntityUpdater<IBattleCharacterEntity>(battleCharacter, replicationGroup, logModel, isSimulated, binaryRepresentation);
            }

            if (entityToUpdate is IEnemyEntity enemy)
            {
                return new BinaryEntityUpdater<IEnemyEntity>(enemy, replicationGroup, logModel, isSimulated, binaryRepresentation);
            }

            if (entityToUpdate is ILootContainerEntity lootContainer)
            {
                return new BinaryEntityUpdater<ILootContainerEntity>(lootContainer, replicationGroup, logModel, isSimulated, binaryRepresentation);
            }

            if (entityToUpdate is IChestContainerEntity chestContainer)
            {
                return new BinaryEntityUpdater<IChestContainerEntity>(chestContainer, replicationGroup, logModel, isSimulated, binaryRepresentation);
            }

            if (entityToUpdate is ICarAlarmContainerEntity carAlarmContainer)
            {
                return new BinaryEntityUpdater<ICarAlarmContainerEntity>(carAlarmContainer, replicationGroup, logModel, isSimulated, binaryRepresentation);
            }

            if (entityToUpdate is IContainerDoorZombieBossEntity containerDoorZombieBoss)
            {
                return new BinaryEntityUpdater<IContainerDoorZombieBossEntity>(containerDoorZombieBoss, replicationGroup, logModel, isSimulated, binaryRepresentation);
            }

            if (entityToUpdate is IClanChestEntity clanChest)
            {
                return new BinaryEntityUpdater<IClanChestEntity>(clanChest, replicationGroup, logModel, isSimulated, binaryRepresentation);
            }

            if (entityToUpdate is IResourceItemEntity resourceItem)
            {
                return new BinaryEntityUpdater<IResourceItemEntity>(resourceItem, replicationGroup, logModel, isSimulated, binaryRepresentation);
            }

            if (entityToUpdate is IResourceNodeEntity resourceNode)
            {
                return new BinaryEntityUpdater<IResourceNodeEntity>(resourceNode, replicationGroup, logModel, isSimulated, binaryRepresentation);
            }

            if (entityToUpdate is IShowerEntity shower)
            {
                return new BinaryEntityUpdater<IShowerEntity>(shower, replicationGroup, logModel, isSimulated, binaryRepresentation);
            }

            if (entityToUpdate is IBikeEntity bike)
            {
                return new BinaryEntityUpdater<IBikeEntity>(bike, replicationGroup, logModel, isSimulated, binaryRepresentation);
            }

            if (entityToUpdate is IFurnitureEntity furniture)
            {
                return new BinaryEntityUpdater<IFurnitureEntity>(furniture, replicationGroup, logModel, isSimulated, binaryRepresentation);
            }

            if (entityToUpdate is IPvpChestEntity pvpChest)
            {
                return new BinaryEntityUpdater<IPvpChestEntity>(pvpChest, replicationGroup, logModel, isSimulated, binaryRepresentation);
            }

            if (entityToUpdate is WorldObjectEntity worldObject)
            {
                return new BinaryEntityUpdater<WorldObjectEntity>(worldObject, replicationGroup, logModel, isSimulated, binaryRepresentation);
            }

            if (entityToUpdate is PoisonZoneEntity poisonZone)
            {
                return new BinaryEntityUpdater<PoisonZoneEntity>(poisonZone, replicationGroup, logModel, isSimulated, binaryRepresentation);
            }

            ClientLogger.LogErrorFormat(LogChannel.ERROR, "Unknown entity id: {0}", entityToUpdate.Description.Id);
            return new BinaryEntityUpdater<IEntity>(entityToUpdate, replicationGroup, logModel, isSimulated, binaryRepresentation);
        }

        // PORTED_RVA: 0x8a09250
        public void UpdateEntity(long ts, int index, IValue value)
        {
            if (_updaters.TryGetValue(index, out IUpdater<IEntity> updater))
            {
                updater.Update(ts, value);
                CallUpdated(ts, updater.Entity);
            }
        }

        // PORTED_RVA: 0x8a093d4
        public void RemoveEntity(int index, bool instance)
        {
            if (_updaters.TryGetValue(index, out IUpdater<IEntity> updater))
            {
                IEntity entity = _entities[index];
                _entities.Remove(entity);
                _updaters.Remove(index);
                CallRemoved(updater, instance);
            }
        }

        // PORTED_RVA: 0x8a094d4
        public void SetPlayerUpdater(IUpdater<IBattleCharacterEntity> playerUpdater)
        {
            _playerUpdater = playerUpdater;
        }

        // PORTED_RVA: 0x8a094dc
        public void Clear()
        {
            foreach (IUpdater<IEntity> updater in _updaters.Values)
            {
                CallRemoved(updater, true);
            }

            _entities.Clear();
            _updaters.Clear();
            _worldModel.Clear();
        }

        // PORTED_RVA: 0x8a096ec
        public void CallEventFirstUpdate()
        {
            if (EventFirstUpdate != null)
            {
                EventFirstUpdate();
            }
        }

        // PORTED_RVA: 0x8a09214
        private void CallAdded(IUpdater<IEntity> updater, bool value)
        {
            if (Added != null)
            {
                Added(updater, value);
            }
        }

        // PORTED_RVA: 0x8a09234
        private void CallUpdated(long serverTime, IEntity entity)
        {
            if (Updated != null)
            {
                Updated(serverTime, entity);
            }
        }

        // PORTED_RVA: 0x8a094b4
        private void CallRemoved(IUpdater<IEntity> updater, bool isBattleEndClear)
        {
            if (Removed != null)
            {
                Removed(updater, isBattleEndClear);
            }
        }

        // PORTED_RVA: 0x8a09708
        public void AddListener()
        {
            _worldModel.AddListener();
        }

        // PORTED_RVA: 0x8a097a8
        public void RemoveListener()
        {
            _worldModel.RemoveListener();
        }
    }
}
