// PORTED_CLASS: Assets.Core.Models.Builder.Building.BuildingCommunications.Description.VoidCommunicationBuildingDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building.BuildingCommunications.CommunicationExtensions;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Builder.Building.BuildingCommunications.Description
{
    public class VoidCommunicationBuildingDescription : TypedDescription, ICommunicationBuildingDescription, ITyped
    {
        private static ICommunicationBuildingDescription _instance;
        private static readonly IList<ICommunicationExtensionController> _emptyExtensions;

        // PORTED_RVA: 0x5f29bd0
        public static ICommunicationBuildingDescription Instance => _instance ??= new VoidCommunicationBuildingDescription();

        // PORTED_RVA: 0x5f29d18
        public string CommunicationId => string.Empty;

        // PORTED_RVA: 0x5f29d30
        public string SupplyId => string.Empty;

        // PORTED_RVA: 0x5f29d48
        public IReward DisconnectReward { get; }

        // PORTED_RVA: 0x5f29d50
        public IReward ConnectReward { get; }

        // PORTED_RVA: 0x5f29d58
        public bool DefaultState { get; }

        // PORTED_RVA: 0x5f29d60
        public IAmount ConsumptionAmount { get; }

        // PORTED_RVA: 0x5f29d68
        public IAmount ProduceAmount { get; }

        // PORTED_RVA: 0x5f29c68
        private VoidCommunicationBuildingDescription()
            : base(string.Empty, EmptyRaw.Default)
        {
            DisconnectReward = new EmptyReward(EmptyRaw.Default);
            ConnectReward = new EmptyReward(EmptyRaw.Default);
            ConsumptionAmount = new SimpleAmount(0);
            ProduceAmount = new SimpleAmount(0);
        }

        // PORTED_RVA: 0x5f29d70
        private VoidCommunicationBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DisconnectReward = new EmptyReward(EmptyRaw.Default);
            ConnectReward = new EmptyReward(EmptyRaw.Default);
            ConsumptionAmount = new SimpleAmount(0);
            ProduceAmount = new SimpleAmount(0);
        }

        // PORTED_RVA: 0x5f29f24
        public ICollection<ICommunicationExtensionController> BuildExtensions(IBuilding building, IBuildingCommunication communication)
        {
            return _emptyExtensions;
        }

        // PORTED_RVA: 0x5f29f7c
        static VoidCommunicationBuildingDescription()
        {
            _emptyExtensions = new List<ICommunicationExtensionController>(0);
        }
    }
}
