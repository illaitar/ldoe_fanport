// PORTED_CLASS: Assets.Core.Models.Builder.Building.BuildingCommunications.Description.CommunicationBuildingDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building.BuildingCommunications.CommunicationExtensions;
using Assets.Core.Models.Builder.Building.BuildingCommunications.CommunicationExtensions.Descriptions;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Builder.Building.BuildingCommunications.Description
{
    public class CommunicationBuildingDescription : TypedDescription, ICommunicationBuildingDescription, ITyped
    {
        private static readonly IList<ICommunicationExtensionDescription> _emptyExtensionDescriptions;
        private static readonly IList<ICommunicationExtensionController> _emptyExtensions;
        private readonly IList<ICommunicationExtensionDescription> _communicationExtensions;

        // PORTED_RVA: 0x5f28b94
        public string SupplyId { get; }

        // PORTED_RVA: 0x5f28b9c
        public IReward DisconnectReward { get; }

        // PORTED_RVA: 0x5f28ba4
        public IReward ConnectReward { get; }

        // PORTED_RVA: 0x5f28bac
        public bool DefaultState { get; }

        // PORTED_RVA: 0x5f28bb4
        protected CommunicationBuildingDescription(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("supply", string.Empty), descrNode)
        {
            SupplyId = Id;
            DisconnectReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("disconnect_reward"));
            ConnectReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("connect_reward"));
            DefaultState = descrNode.GetBool("default_state", false);
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("extensions");
            _communicationExtensions = nodeList.Count == 0
                ? _emptyExtensionDescriptions
                : CreateTypedDescriptionListWithId<ICommunicationExtensionDescription>(nodeList);
        }

        // PORTED_RVA: 0x5f28d38
        public ICollection<ICommunicationExtensionController> BuildExtensions(IBuilding building, IBuildingCommunication communication)
        {
            if (_communicationExtensions.Count == 0)
            {
                return _emptyExtensions;
            }

            List<ICommunicationExtensionController> list = new List<ICommunicationExtensionController>(_communicationExtensions.Count);
            foreach (ICommunicationExtensionDescription extensionDescription in _communicationExtensions)
            {
                list.Add(extensionDescription.BuildExtension(building, communication));
            }

            return list;
        }

        // PORTED_RVA: 0x5f29088
        static CommunicationBuildingDescription()
        {
            _emptyExtensionDescriptions = new List<ICommunicationExtensionDescription>();
            _emptyExtensions = new List<ICommunicationExtensionController>();
        }
    }
}
