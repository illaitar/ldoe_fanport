// PORTED_CLASS: Assets.Core.Models.Builder.Building.BuildingCommunications.VoidBuildingCommunications
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Builder.Building.BuildingCommunications.Description;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.Builder.Building.BuildingCommunications
{
    public class VoidBuildingCommunications : IBuildingCommunications, IModel, ISerializableObject
    {
        private static VoidBuildingCommunications _instance;
        private readonly Dictionary<string, double> _emptyTable;

        // PORTED_RVA: 0x5f2851c
        public event Action<BuildingCommunications> Changed
        {
            add { }
            remove { }
        }

        // PORTED_RVA: 0x5f28524
        public static IBuildingCommunications Instance => _instance ??= new VoidBuildingCommunications();

        // PORTED_RVA: 0x5f28628
        public ICommunicationsBuildingDescription Description => VoidCommunicationsBuildingDescription.Instance;

        // PORTED_RVA: 0x5f286a4
        public bool IsConsumptionEnabled => false;

        // PORTED_RVA: 0x5f286ac
        public bool IsProducingEnabled => false;

        // PORTED_RVA: 0x5f286b4
        public bool IsEmpty => true;

        // PORTED_RVA: 0x5f286bc
        public bool IsConsumer => false;

        // PORTED_RVA: 0x5f286c4
        public bool IsProducer => false;

        // PORTED_RVA: 0x5f286cc
        public bool IsSerializable => false;

        // PORTED_RVA: 0x5f2859c
        private VoidBuildingCommunications()
        {
            _emptyTable = new Dictionary<string, double>(0);
        }

        // PORTED_RVA: 0x5f286d4
        public void Serialize(ISerializeWriter writer)
        {
            throw new NotImplementedException();
        }

        // PORTED_RVA: 0x5f2870c
        public void Init()
        {
        }

        // PORTED_RVA: 0x5f28710
        public bool HasProducer(string pipesChainSupplyId)
        {
            return false;
        }

        // PORTED_RVA: 0x5f28718
        public bool HasConsumer(string pipesChainSupplyId)
        {
            return false;
        }

        // PORTED_RVA: 0x5f28720
        public bool EnableConsumersCommunication(string supplyId)
        {
            return false;
        }

        // PORTED_RVA: 0x5f28728
        public bool DisableConsumersCommunication(string supplyId)
        {
            return false;
        }

        // PORTED_RVA: 0x5f28730
        public bool EnableSourceCommunication(string supplyId)
        {
            return false;
        }

        // PORTED_RVA: 0x5f28738
        public bool DisableSourceCommunication(string supplyId)
        {
            return false;
        }

        // PORTED_RVA: 0x5f28740
        public bool SetSourceCommunicationOverload(string supplyId, int overloadAmount)
        {
            return false;
        }

        // PORTED_RVA: 0x5f28748
        public double GetProduceAmount(string pipesChainSupplyId)
        {
            return 0.0;
        }

        // PORTED_RVA: 0x5f28750
        public double GetConsumeAmount(string pipesChainSupplyId)
        {
            return 0.0;
        }

        // PORTED_RVA: 0x5f28758
        public bool SetToDefault()
        {
            return false;
        }

        // PORTED_RVA: 0x5f28760
        public Dictionary<string, double> GetConsumptionTable()
        {
            return _emptyTable;
        }

        // PORTED_RVA: 0x5f28768
        public Dictionary<string, double> GetProducersTable()
        {
            return _emptyTable;
        }

        // PORTED_RVA: 0x5f28770
        public IEnumerable<BuildingCommunication> GetDisabledConsumerCommunications()
        {
            yield break;
        }

        // PORTED_RVA: 0x5f28810
        public IEnumerable<BuildingCommunication> GetDisabledProducerCommunications()
        {
            yield break;
        }

        // PORTED_RVA: 0x5f288b0
        public void Dispose()
        {
        }
    }
}
