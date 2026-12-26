// PORTED_CLASS: Assets.Core.Game.Dialogs.Mercenaries.Descriptions.BattlerTransportAvatarSpawnDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.LocationSpawnPosition;
using Extensions;

namespace Assets.Core.Game.Dialogs.Mercenaries.Descriptions
{
    public class BattlerTransportAvatarSpawnDescription : Description
    {
        public ILocationSpawnPosition Position { get; }
        public string Behaviour { get; }
        public float Rotation { get; }
        public List<string> Parties { get; }
        public IAmount Amount { get; }
        public IReward Reward { get; }
        public string LocationObjectId { get; }
        public Dictionary<string, string> TriggersAssociation { get; }

        // PORTED_RVA: 0x4fc6d10
        public BattlerTransportAvatarSpawnDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> positionNode = descrNode.GetNode("position");
            Position = FactoryManager.Factory.Build<ILocationSpawnPosition>(positionNode.GetString("type", ""), positionNode);
            Rotation = descrNode.GetFloat("rotation", 0f);
            Parties = descrNode.GetStringList("parties");
            Amount = BuildTypedDescription<IAmount>(descrNode.GetValue("amount", (object)1));
            Reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
            TriggersAssociation = descrNode.TryGetDictionary("triggers");
            Behaviour = descrNode.GetString("behaviour", "");
            LocationObjectId = descrNode.GetString("location_object_id", "");
        }
    }
}
