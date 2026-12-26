// PORTED_CLASS: LdoeClient.Models.Battle.BattleEntities
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Engine;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using LdoeClient.Controllers.Battle.ClientDebugger;
using LdoeClient.Controllers.BattleReconciliation;
using LdoeClient.Controllers.SyncUnreliableUdpInputGenerator;
using LdoeClient.Controllers.Time;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Models.RequestParsers;
using LdoeClient.Timelines;
using LdoeClient.Utils;
using Models.AnalyticsAgent;
using Models.BattleAgent;
using Models.BattleInputController;
using Models.BattleSaveNotifier;
using Models.Entities;
using Models.EntityGroups;
using Models.Model.SelectedEntitiesAgent;
using Models.PvpInfo;
using Models.PvpKillsModel;

namespace LdoeClient.Models.Battle
{
    public class BattleEntities : IBattleEntities, IListener
    {
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<IEntityDescription> _entitiesDescriptions;
        private readonly IEntityContext _entityContext;
        private readonly IClientWorldEntities _serverEntities;
        private readonly IWorldEntitiesRequestParser _serverEntitiesRequestParser;
        private readonly ISetNow _setNow;
        private readonly IClientWorldEntities _simulatedEntities;
        private readonly IWorldEntitiesRequestParser _simulatedEntitiesRequestParser;
        private readonly int _serverTick;
        private readonly bool _binaryRepresentation;
        private readonly ITimeController _timeController;
        private readonly ITimelineDiff _timeline;
        private long _firstUpdateTime;
        private IBattleReconciliation _battleReconciliation;
        private readonly IBattleSyncUnreliableUdpInputGenerator _inputGenerator;
        private readonly IEngine _engine;
        private readonly IBinaryEntitiesLogModel _binaryEntitiesLogModel;

        // PORTED_RVA: 0x89fee8c
        public IClientWorldEntities SimulatedEntities => _simulatedEntities;

        // PORTED_RVA: 0x89fee94
        public IClientWorldEntities ServerEntities => _serverEntities;

        // PORTED_RVA: 0x89fee9c
        public IBattleReconciliation BattleReconciliation => _battleReconciliation;

        // PORTED_RVA: 0x89feea4
        public IBattleSyncUnreliableUdpInputGenerator InputGenerator => _inputGenerator;

        // PORTED_RVA: 0x89fd450
        public BattleEntities(
            IEntityContext entityContext,
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IEntityDescription> entitiesDescriptions,
            ITimeController timeController,
            IBattleSyncUnreliableUdpInputGenerator inputGenerator,
            IEngine engine,
            IBinaryEntitiesLogModel binaryEntitiesLogModel,
            ITimelineDiff timeline,
            IClientWorldEntities serverEntities,
            IClientWorldEntities simulatedEntities,
            IWorldEntitiesRequestParser serverParser,
            IWorldEntitiesRequestParser simulatedParser,
            int serverTick,
            bool binaryRepresentation)
        {
            _entityContext = entityContext;
            _entitiesDescriptions = entitiesDescriptions;
            _timeController = timeController;
            _setNow = timeController.BattleNow;
            _inputGenerator = inputGenerator;
            _engine = engine;
            _binaryEntitiesLogModel = binaryEntitiesLogModel;
            _timeline = timeline;
            _simulatedEntities = simulatedEntities;
            _serverEntities = serverEntities;
            _serverEntitiesRequestParser = serverParser;
            _simulatedEntitiesRequestParser = simulatedParser;
            _binaryRepresentation = binaryRepresentation;
            _serverTick = serverTick;
        }

        // PORTED_RVA: 0x89fd628
        public void InitData(
            long serverTime,
            IValue from,
            IValue update,
            IValue removed,
            IValue worldEntityValue,
            IValue worldFrom,
            IValue worldUpdate,
            IValue worldRemoved,
            bool binaryRepresentation)
        {
            _firstUpdateTime = serverTime;
            _serverEntitiesRequestParser.Init(serverTime, from, update, removed, worldEntityValue, worldFrom, worldUpdate, worldRemoved, binaryRepresentation);
            _timeline.Add(serverTime, from, update, removed, worldEntityValue, worldFrom, worldUpdate, worldRemoved);
            ClientLogger.LogFormat(
                "BattleEntities.InitData now={0} serverTime={1} from={2} update={3} removed={4}, worldEntityValue={5}, worldFrom={6}, worldUpdate={7}, worldRemoved={8}",
                _setNow.Get,
                serverTime,
                from,
                update,
                removed,
                worldEntityValue,
                worldFrom,
                worldUpdate,
                worldRemoved);
        }

        // PORTED_RVA: 0x89fdab0
        public void UpdateData(
            long serverTime,
            IValue from,
            IValue update,
            IValue removed,
            IValue worldEntityValue,
            IValue worldFrom,
            IValue worldUpdate,
            IValue worldRemoved,
            bool binaryRepresentation)
        {
            if (_firstUpdateTime != serverTime)
            {
                _serverEntitiesRequestParser.Update(serverTime, from, update, removed, worldEntityValue, worldFrom, worldUpdate, worldRemoved, binaryRepresentation);
            }

            _timeline.Add(serverTime, from, update, removed, worldEntityValue, worldFrom, worldUpdate, worldRemoved);
        }

        // PORTED_RVA: 0x89fdc70
        public void MonoUpdate()
        {
            if (_timeline.Count < 1)
            {
                return;
            }

            Queue<TimelineDataDiff> queue = _timeline.ExtractDiffsBefore(_timeController.SimulationTime);
            int count = queue.Count;
            for (int i = 0; i < count; i++)
            {
                TimelineDataDiff diff = queue.Dequeue();
                if (_firstUpdateTime == diff.Ts)
                {
                    _simulatedEntitiesRequestParser.Init(
                        diff.Ts,
                        diff.From,
                        diff.Update,
                        diff.Removed,
                        diff.WorldEntityValue,
                        diff.WorldFrom,
                        diff.WorldUpdate,
                        diff.WorldRemoved,
                        _binaryRepresentation);
                }
                else
                {
                    _simulatedEntitiesRequestParser.Update(
                        diff.Ts,
                        diff.From,
                        diff.Update,
                        diff.Removed,
                        diff.WorldEntityValue,
                        diff.WorldFrom,
                        diff.WorldUpdate,
                        diff.WorldRemoved,
                        _binaryRepresentation);
                }
            }
        }

        // PORTED_RVA: 0x89fdfa4
        public void SetPlayerKey(int index)
        {
            string key = IndexToKey(index);
            IEntityDescription description = _entitiesDescriptions["battle_character"];
            IBattleCharacterEntity entity = (IBattleCharacterEntity)_entityContext.Factories
                .Get<IEntity, Tuple<string, IEntityDescription, IEntityContext>>()
                .Build(new Tuple<string, IEntityDescription, IEntityContext>(key, description, _entityContext));
            _battleReconciliation = new BattleReconciliation(
                entity,
                "client_self",
                _engine,
                _setNow,
                new BattleInputController(),
                _binaryEntitiesLogModel,
                _serverTick,
                _binaryRepresentation);
            PlayerUpdater<IBattleCharacterEntity> playerUpdater = new PlayerUpdater<IBattleCharacterEntity>(_battleReconciliation, entity);
            IBattleWorldModel worldModel = _serverEntities.WorldModel;
            entity.Get<ISelectedEntitiesAgent>("entities_agent").Value = _serverEntities.EntitiesAgent;
            entity.BattleAgent.Value = new BattleAgent(
                worldModel.Random,
                worldModel.LocationDescription,
                worldModel.ProceduralLocationDescription,
                new EntityGroups(),
                worldModel.BattleDescription,
                new EmptyAnalyticsAgent(),
                new EmptyPvpKillsModel(),
                worldModel.ServerCharacters,
                new EmptyPvpInfo(),
                new BattleSaveNotifier());
            _simulatedEntities.SetPlayerUpdater(playerUpdater);
            _serverEntities.SetPlayerUpdater(playerUpdater);
        }

        // PORTED_RVA: 0x89fead0
        public void Clear()
        {
            ClearTimeline();
            _serverEntities.Clear();
            _simulatedEntities.Clear();
        }

        // PORTED_RVA: 0x89febe0
        public void ClearTimeline()
        {
            _timeline.Clear();
        }

        // PORTED_RVA: 0x89fea78
        private string IndexToKey(int index)
        {
            return Convert.ToString(index);
        }

        // PORTED_RVA: 0x89fec84
        public void AddListener()
        {
            _serverEntities.AddListener();
            _simulatedEntities.AddListener();
        }

        // PORTED_RVA: 0x89fed84
        public void RemoveListener()
        {
            _serverEntities.RemoveListener();
            _simulatedEntities.RemoveListener();
        }
    }
}
