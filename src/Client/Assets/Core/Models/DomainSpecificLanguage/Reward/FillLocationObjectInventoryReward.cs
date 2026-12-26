// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FillLocationObjectInventoryReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class FillLocationObjectInventoryReward : Reward
    {
        private readonly string _objectId;
        private readonly string _inventoryKind;
        private readonly IReward _reward;

        // PORTED_RVA: 0x46ef654
        public FillLocationObjectInventoryReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _objectId = descrNode.GetString("object_id", string.Empty);
            _inventoryKind = descrNode.GetString("inventory_kind", "default");
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }

        // PORTED_RVA: 0x46ef798
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (arguments?.GetObject("location") is LocationModel location)
            {
                ILocationObject locationObject = !string.IsNullOrEmpty(_objectId)
                    ? location.FindObjectWithInventory(_objectId)
                    : arguments.GetObject("location_object") as ILocationObject;
                if (locationObject != null)
                {
                    IInventories inventories = locationObject.GetInventory(location, _inventoryKind);
                    if (inventories != null)
                    {
                        Arguments.Arguments newArguments = new Arguments.Arguments(arguments);
                        newArguments.AddObject("inventories", inventories);
                        return _reward.Award(entity.Context.Player, newArguments);
                    }
                }
            }
            return new EmptyRewardResult(Type);
        }
    }
}
