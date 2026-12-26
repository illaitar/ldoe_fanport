// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerFactory
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Kefir.Blackboard;
using LocalPackages.Producer.Common.Descriptions;

namespace LocalPackages.Producer.Runtime
{
    internal sealed class ProducerFactory
    {
        private readonly IReadOnlyDictionary<string, IProducerDescription> _descriptions;
        private readonly IEntityContext _entityContext;
        private readonly Producer.ProducerTaskFactory _taskFactory;
        private readonly IProducerClock _clock;
        private readonly GameEventsManager _gameEventsManager;

        // PORTED_RVA: 0x5d90f94
        public ProducerFactory(
            IReadOnlyDictionary<string, IProducerDescription> descriptions,
            IEntityContext entityContext,
            Producer.ProducerTaskFactory taskFactory,
            IProducerClock clock,
            GameEventsManager gameEventsManager)
        {
            _descriptions = descriptions;
            _entityContext = entityContext;
            _taskFactory = taskFactory;
            _clock = clock;
            _gameEventsManager = gameEventsManager;
        }

        // PORTED_RVA: 0x5d91024
        public IEnumerable<string> AutostartIds()
        {
            foreach (IProducerDescription description in _descriptions.Values)
            {
                if (description.Autostart)
                {
                    yield return description.Id;
                }
            }
        }

        // PORTED_RVA: 0x5d910d8
        public IReadOnlyList<string> SavedCheckpointIds(ProducerScope scope)
        {
            List<string> result = new List<string>();
            if (scope == null)
            {
                return result;
            }

            ProducerCheckpointStore store;
            string expectedScope;
            if (scope.Owner is LocationModel location)
            {
                store = ProducerCheckpointStorage.FindForLocation(_entityContext?.Player, location);
                expectedScope = "location";
            }
            else
            {
                if (scope.Parent != null)
                {
                    return result;
                }

                store = ProducerCheckpointStorage.FindForPlayer(_entityContext?.Player);
                expectedScope = "player";
            }

            if (store == null || store.Error != null)
            {
                return result;
            }

            foreach (KeyValuePair<string, string> _ in store.InvalidRecords)
            {
            }

            foreach (KeyValuePair<string, ProducerCheckpointRecord> pair in store.Records)
            {
                if (!_descriptions.TryGetValue(pair.Key, out IProducerDescription description))
                {
                    continue;
                }

                if (!(description is IProducerPersistenceDescription persistenceDescription))
                {
                    continue;
                }

                if (persistenceDescription.Persistence?.Scope != expectedScope)
                {
                    continue;
                }

                try
                {
                    if (ProducerPersistenceDescription.FindIncompatibility(description, pair.Value) != null)
                    {
                        continue;
                    }
                }
                catch (Exception)
                {
                    continue;
                }

                result.Add(pair.Key);
            }

            return result;
        }

        // PORTED_RVA: 0x5d919f0
        public bool IsQuestGraph(string descriptionId)
        {
            if (string.IsNullOrEmpty(descriptionId) || _descriptions == null)
            {
                return false;
            }

            return _descriptions.TryGetValue(descriptionId, out IProducerDescription description) &&
                ProducerGraphKinds.IsQuest(description);
        }

        // PORTED_RVA: 0x5d91ad8
        public bool TryCreate(string descriptionId, ProducerStartArgs args, out Producer producer, out ProducerFailure failure)
        {
            producer = null;
            if (_descriptions == null || !_descriptions.TryGetValue(descriptionId, out IProducerDescription description))
            {
                failure = new ProducerFailure(
                    ProducerFailureCodes.DescriptionNotFound,
                    "Start",
                    null,
                    "Продюсер не найден: " + descriptionId);
                return false;
            }

            if (_entityContext == null)
            {
                failure = new ProducerFailure(
                    ProducerFailureCodes.EntityContextMissing,
                    "Start",
                    null,
                    "EntityContext равен null");
                return false;
            }

            if (!TryValidateOverrides(descriptionId, description, args, out IDictionary<string, object> normalized, out failure))
            {
                return false;
            }

            List<BlackboardVariable> shared = SharedVariables(description, args.SharedBlackboard);
            if (!TryValidateShared(descriptionId, description, shared, normalized, out failure))
            {
                return false;
            }

            try
            {
                producer = new Producer(description, _entityContext, normalized, _taskFactory, _clock, _gameEventsManager);
                producer.SetOwnerUid(args.OwnerUid);
                producer.SetObjectiveBinding(args.ObjectiveBinding);
                foreach (BlackboardVariable variable in shared)
                {
                    producer.Context.ShareVariable(variable);
                }

                if (args.HasOwner)
                {
                    producer.Context.EntityTracker.Track("owner", args.OwnerUid);
                }

                failure = default;
                return true;
            }
            catch (Exception ex)
            {
                producer = null;
                failure = new ProducerFailure(
                    ProducerFailureCodes.ManagerStartException,
                    "Start",
                    null,
                    "Продюсер '" + descriptionId + "' не смог запуститься",
                    ex.ToString());
                return false;
            }
        }

        // PORTED_RVA: 0x5d92eb0
        private static List<BlackboardVariable> SharedVariables(IProducerDescription description, IProducerContext parent)
        {
            List<BlackboardVariable> result = new List<BlackboardVariable>();
            if (parent == null || description.Blackboard == null)
            {
                return result;
            }

            foreach (KeyValuePair<string, object> pair in description.Blackboard)
            {
                BlackboardVariable variable = parent.GetVariable(pair.Key);
                if (variable != null && pair.Value != null && variable.ValueType == pair.Value.GetType())
                {
                    result.Add(variable);
                }
            }

            return result;
        }

        // PORTED_RVA: 0x5d933fc
        private static bool TryValidateShared(
            string descriptionId,
            IProducerDescription description,
            List<BlackboardVariable> shared,
            IDictionary<string, object> overrides,
            out ProducerFailure failure)
        {
            failure = default;
            if (shared.Count > 0 &&
                description is IProducerPersistenceDescription persistenceDescription &&
                persistenceDescription.Persistence != null)
            {
                failure = new ProducerFailure(
                    ProducerFailureCodes.InvalidStartArguments,
                    "Start",
                    null,
                    "Продюсер '" + descriptionId + "' сохраняет прогресс, делить с ним blackboard родителя нельзя");
                return false;
            }

            if (overrides == null)
            {
                return true;
            }

            foreach (BlackboardVariable variable in shared)
            {
                if (overrides.ContainsKey(variable.Key))
                {
                    failure = new ProducerFailure(
                        ProducerFailureCodes.InvalidStartArguments,
                        "Start",
                        null,
                        "Продюсер '" + descriptionId + "': ключ '" + variable.Key + "' общий с родителем, переопределять его нельзя");
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x5d921a0
        private static bool TryValidateOverrides(
            string descriptionId,
            IProducerDescription description,
            ProducerStartArgs args,
            out IDictionary<string, object> normalized,
            out ProducerFailure failure)
        {
            normalized = null;
            failure = default;
            if (args.IsEmpty)
            {
                return true;
            }

            normalized = new Dictionary<string, object>(args.Overrides.Count);
            foreach (KeyValuePair<string, object> pair in args.Overrides)
            {
                if (description.Blackboard == null || !description.Blackboard.TryGetValue(pair.Key, out object defaultValue))
                {
                    failure = new ProducerFailure(
                        ProducerFailureCodes.InvalidStartArguments,
                        "Start",
                        null,
                        "Продюсер '" + descriptionId + "': ключ переопределения '" + pair.Key + "' не объявлен в blackboard");
                    normalized = null;
                    return false;
                }

                if (pair.Value == null)
                {
                    failure = new ProducerFailure(
                        ProducerFailureCodes.InvalidStartArguments,
                        "Start",
                        null,
                        "Продюсер '" + descriptionId + "': у ключа переопределения '" + pair.Key + "' значение null");
                    normalized = null;
                    return false;
                }

                if (defaultValue == null)
                {
                    failure = new ProducerFailure(
                        ProducerFailureCodes.InvalidStartArguments,
                        "Start",
                        null,
                        "Продюсер '" + descriptionId + "': у ключа переопределения '" + pair.Key + "' нет пригодного объявленного типа (дефолт в blackboard равен null)");
                    normalized = null;
                    return false;
                }

                if (!BlackboardConversion.TryConvert(pair.Value, defaultValue.GetType(), out object converted))
                {
                    failure = new ProducerFailure(
                        ProducerFailureCodes.InvalidStartArguments,
                        "Start",
                        null,
                        "Продюсер '" + descriptionId + "': у ключа переопределения '" + pair.Key + "' значение типа " +
                        pair.Value.GetType().Name + " не совпадает с объявленным типом " + defaultValue.GetType().Name);
                    normalized = null;
                    return false;
                }

                normalized[pair.Key] = converted;
            }

            return true;
        }
    }
}
