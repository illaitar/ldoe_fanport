// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ClearLocationObjectInventoryReward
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
    public class ClearLocationObjectInventoryReward : Reward
    {
        private readonly string _objectId;
        private readonly string _inventoryKind;

        // PORTED_RVA: 0x46da648
        public ClearLocationObjectInventoryReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _objectId = descrNode.GetString("object_id", string.Empty);
            _inventoryKind = descrNode.GetString("inventory_kind", "default");
        }

        // PORTED_RVA: 0x46da728
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (arguments?.GetObject("location") is LocationModel location)
            {
                ILocationObject target = !string.IsNullOrEmpty(_objectId)
                    ? location.FindObjectWithInventory(_objectId)
                    : arguments.GetObject("location_object") as ILocationObject;
                if (target != null)
                {
                    IInventories inventory = target.GetInventory(location, _inventoryKind);
                    if (inventory != null)
                    {
                        inventory.ClearCells();
                    }
                }
            }
            return new EmptyRewardResult(Type);
        }
    }
}
