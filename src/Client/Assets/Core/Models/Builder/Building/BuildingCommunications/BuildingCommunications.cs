// PORTED_CLASS: Assets.Core.Models.Builder.Building.BuildingCommunications.BuildingCommunications
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Builder.Building.BuildingCommunications.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Builder.Building.BuildingCommunications
{
    public class BuildingCommunications : IBuildingCommunications, IModel, ISerializableObject
    {
        private readonly IBuilding _building;
        private readonly EntityContext _context;
        private bool _isInited;
        private readonly Dictionary<string, BuildingCommunication> _communications = new Dictionary<string, BuildingCommunication>();
        private readonly HashSet<BuildingCommunication> _consumersCommunications = new HashSet<BuildingCommunication>();
        private readonly HashSet<BuildingCommunication> _producersCommunications = new HashSet<BuildingCommunication>();
        private readonly Dictionary<string, double> _consumptionTable = new Dictionary<string, double>();
        private readonly Dictionary<string, double> _producersTable = new Dictionary<string, double>();

        // PORTED_RVA: 0x5f02d38
        public event Action<BuildingCommunications> Changed;

        // PORTED_RVA: 0x5f02e70
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5f02e78
        public bool IsConsumptionEnabled { get; private set; }

        // PORTED_RVA: 0x5f02e88
        public bool IsProducingEnabled { get; private set; }

        // PORTED_RVA: 0x5f02e98
        public bool IsEmpty => _communications.Count == 0;

        // PORTED_RVA: 0x5f02ef4
        public bool IsConsumer => _consumersCommunications.Count != 0;

        // PORTED_RVA: 0x5f02f44
        public bool IsProducer => _producersCommunications.Count != 0;

        // PORTED_RVA: 0x5f02f94
        public ICommunicationsBuildingDescription Description { get; }

        // PORTED_RVA: 0x5f02f9c
        public BuildingCommunications(
            IBuilding building,
            EntityContext context,
            ICommunicationsBuildingDescription description,
            IDictionary<string, object> initNode)
        {
            _building = building;
            _context = context;
            Description = description;
            foreach (ICommunicationBuildingDescription communicationDescription in Description.CommunicationDescriptions.Values)
            {
                IDictionary<string, object> commNode = initNode.TryGetNode(communicationDescription.SupplyId);
                BuildingCommunication communication = new BuildingCommunication(building, context, communicationDescription, commNode);
                communication.Changed += OnCommunicationChanged;
                _communications.Add(communication.Id, communication);
                if (communicationDescription is ConsumerCommunicationBuildingDescription)
                {
                    _consumersCommunications.Add(communication);
                }
                else
                {
                    _producersCommunications.Add(communication);
                }
            }

            UpdateState();
        }

        // PORTED_RVA: 0x5f038d0
        public void Init()
        {
            if (_isInited)
            {
                return;
            }

            InitExtensions();
            _isInited = true;
        }

        // PORTED_RVA: 0x5f03a6c
        private void OnCommunicationChanged(IBuildingCommunication communication)
        {
            UpdateState();
            CallChanged();
        }

        // PORTED_RVA: 0x5f03ac0
        public bool SetToDefault()
        {
            bool changed = false;
            foreach (BuildingCommunication communication in _communications.Values)
            {
                changed |= communication.SetToDefault();
            }

            return changed;
        }

        // PORTED_RVA: 0x5f03c20
        public bool HasProducer(string pipesChainSupplyId)
        {
            return _producersCommunications.Count != 0 && _producersCommunications.Any(producer => producer.Description.SupplyId == pipesChainSupplyId);
        }

        // PORTED_RVA: 0x5f03d34
        public bool HasConsumer(string pipesChainSupplyId)
        {
            return _consumersCommunications.Count != 0 && _consumersCommunications.Any(consumer => consumer.Description.SupplyId == pipesChainSupplyId);
        }

        // PORTED_RVA: 0x5f03e48
        public bool EnableConsumersCommunication(string supplyId)
        {
            return EnableCommunication(supplyId, typeof(ConsumerCommunicationBuildingDescription));
        }

        // PORTED_RVA: 0x5f03fa4
        public bool DisableConsumersCommunication(string supplyId)
        {
            return DisableCommunication(supplyId, typeof(ConsumerCommunicationBuildingDescription));
        }

        // PORTED_RVA: 0x5f04100
        public bool EnableSourceCommunication(string supplyId)
        {
            return EnableCommunication(supplyId, typeof(ProducerCommunicationBuildingDescription));
        }

        // PORTED_RVA: 0x5f04180
        public bool DisableSourceCommunication(string supplyId)
        {
            return DisableCommunication(supplyId, typeof(ProducerCommunicationBuildingDescription));
        }

        // PORTED_RVA: 0x5f04200
        public bool SetSourceCommunicationOverload(string supplyId, int overloadAmount)
        {
            return _communications.TryGetValue(supplyId, out BuildingCommunication communication)
                && communication.Description.GetType() == typeof(ProducerCommunicationBuildingDescription)
                && communication.SetCommunicationOverload(overloadAmount);
        }

        // PORTED_RVA: 0x5f03ec8
        private bool EnableCommunication(string supplyId, Type communicationType)
        {
            return _communications.TryGetValue(supplyId, out BuildingCommunication communication)
                && communication.Description.GetType() == communicationType
                && communication.Enable();
        }

        // PORTED_RVA: 0x5f04024
        private bool DisableCommunication(string supplyId, Type communicationType)
        {
            return _communications.TryGetValue(supplyId, out BuildingCommunication communication)
                && communication.Description.GetType() == communicationType
                && communication.Disable();
        }

        // PORTED_RVA: 0x5f036e8
        private void UpdateState()
        {
            IsConsumptionEnabled = _consumersCommunications.Count == 0 || _consumersCommunications.All(communication => communication.IsEnabled);
            IsProducingEnabled = _producersCommunications.Count != 0 && _producersCommunications.All(communication => communication.IsEnabled);
        }

        // PORTED_RVA: 0x5f04300
        public double GetProduceAmount(string pipesChainSupplyId)
        {
            double result = 0.0;
            if (IsConsumptionEnabled && _producersCommunications.Count != 0)
            {
                foreach (BuildingCommunication producer in _producersCommunications)
                {
                    if (producer.IsEnabled && producer.Description.SupplyId == pipesChainSupplyId)
                    {
                        result += producer.GetProduceAmount();
                    }
                }
            }

            return result;
        }

        // PORTED_RVA: 0x5f04540
        public double GetConsumeAmount(string pipesChainSupplyId)
        {
            double result = 0.0;
            if (_consumersCommunications.Count != 0)
            {
                foreach (BuildingCommunication consumer in _consumersCommunications)
                {
                    if (consumer.Description.SupplyId == pipesChainSupplyId)
                    {
                        result += consumer.GetConsumeAmount();
                    }
                }
            }

            return result;
        }

        // PORTED_RVA: 0x5f04758
        public Dictionary<string, double> GetConsumptionTable()
        {
            if (_consumptionTable.Count == 0 && _consumersCommunications.Count != 0)
            {
                foreach (BuildingCommunication consumer in _consumersCommunications)
                {
                    _consumptionTable[consumer.Description.SupplyId] = consumer.GetConsumeAmount();
                }
            }

            return _consumptionTable;
        }

        // PORTED_RVA: 0x5f049a8
        public Dictionary<string, double> GetProducersTable()
        {
            if (_producersCommunications.Count != 0)
            {
                foreach (BuildingCommunication producer in _producersCommunications)
                {
                    _producersTable[producer.Description.SupplyId] = producer.GetProduceAmount();
                }
            }

            return _producersTable;
        }

        // PORTED_RVA: 0x5f04bd0
        public IEnumerable<BuildingCommunication> GetDisabledConsumerCommunications()
        {
            if (!IsConsumer)
            {
                yield break;
            }

            foreach (BuildingCommunication consumer in _consumersCommunications)
            {
                if (!consumer.IsEnabled)
                {
                    yield return consumer;
                }
            }
        }

        // PORTED_RVA: 0x5f04c84
        public IEnumerable<BuildingCommunication> GetDisabledProducerCommunications()
        {
            if (!IsProducer)
            {
                yield break;
            }

            foreach (BuildingCommunication producer in _producersCommunications)
            {
                if (!producer.IsEnabled)
                {
                    yield return producer;
                }
            }
        }

        // PORTED_RVA: 0x5f038f8
        private void InitExtensions()
        {
            if (_communications.Count == 0)
            {
                return;
            }

            foreach (BuildingCommunication communication in _communications.Values)
            {
                communication.InitExtensions();
            }
        }

        // PORTED_RVA: 0x5f04cf8
        private void DisposeExtensions()
        {
            if (_communications.Count == 0)
            {
                return;
            }

            foreach (BuildingCommunication communication in _communications.Values)
            {
                communication.DisposeExtensions();
            }
        }

        // PORTED_RVA: 0x5f03aa0
        private void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x5f04e6c
        public void Dispose()
        {
            if (!_isInited)
            {
                return;
            }

            DisposeExtensions();
            Changed = null;
            _isInited = false;
        }

        // PORTED_RVA: 0x5f04e9c
        public IEnumerable<BuildingCommunication> GetCommunications()
        {
            foreach (BuildingCommunication communication in _producersCommunications.Union(_consumersCommunications))
            {
                yield return communication;
            }
        }

        // PORTED_RVA: 0x5f04f50
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool hasPrev = false;
            foreach (KeyValuePair<string, BuildingCommunication> pair in _communications)
            {
                if (hasPrev)
                {
                    writer.NextValue();
                }

                writer.WriteKeyValue(pair.Key, pair.Value);
                hasPrev = true;
            }

            writer.WriteDictionaryEnd();
        }
    }
}
