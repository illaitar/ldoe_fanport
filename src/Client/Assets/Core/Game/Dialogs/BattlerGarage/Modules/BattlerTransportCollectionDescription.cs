// PORTED_CLASS: Assets.Core.Game.Dialogs.BattlerGarage.Modules.BattlerTransportCollectionDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.BattlerGarage.Modules
{
    public class BattlerTransportCollectionDescription : Description
    {
        public string CollectionId { get; }
        public IReward UpgradeReward { get; }

        // PORTED_RVA: 0x52b0698
        public BattlerTransportCollectionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CollectionId = descrNode.GetString("collection_id", "");
            UpgradeReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("upgrade_reward"));
        }
    }
}
