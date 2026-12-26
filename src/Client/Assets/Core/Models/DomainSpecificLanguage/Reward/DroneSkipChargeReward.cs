// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.DroneSkipChargeReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.PlayerDrone;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class DroneSkipChargeReward : Reward
    {
        private readonly string _chargeInventoryId;
        private readonly IAmount _skipDurationsCount;

        // PORTED_RVA: 0x46e6be8
        public DroneSkipChargeReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _chargeInventoryId = descrNode.GetString("charge_inventory_id", "");
            _skipDurationsCount = BuildTyped<IAmount>(descrNode.GetValue("skip_durations_count", 1));
        }

        // PORTED_RVA: 0x46e6d74
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            PlayerDroneModel drone = entity.Context.Player.Drone;
            IInventories inventories = entity.Context.Player.PlayerInventories.Get(_chargeInventoryId);
            IInventoryCell cell = inventories.GetCellByStackId(drone.CurrentPlayerDroneDescription.DroneStack);
            if (cell != null && cell.Stack is IDurabilityInventoryStack droneStack)
            {
                drone.SkipDurationDroneCharge(droneStack, (int)_skipDurationsCount.Generate(entity, arguments));
            }
            return EmptyRewardResult.Instance;
        }
    }
}
