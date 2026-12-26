// PORTED_CLASS: Assets.Core.Game.Dialogs.Drones.DroneChargeDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Game.Dialogs.Drones
{
    public class DroneChargeDescription : Description
    {
        private readonly IReward _startDroneChargeReward;
        private readonly IReward _stopDroneChargeReward;
        private readonly IReward _skipDroneChargeReward;
        private readonly string _startChargeTsResourceId;

        // PORTED_RVA: 0x51f2934
        public IAmount ChargeTimeOfOneDuration { get; }

        // PORTED_RVA: 0x51f26d0
        public DroneChargeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ChargeTimeOfOneDuration = BuildTypedDescription<IAmount>(descrNode.GetValue("charge_time_of_one_duration", 0));
            _startDroneChargeReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("start_drone_charge_reward"));
            _stopDroneChargeReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("stop_drone_charge_reward"));
            _skipDroneChargeReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("skip_drone_charge_reward"));
            _startChargeTsResourceId = descrNode.GetString("start_charge_ts_resource_id", string.Empty);
        }

        // PORTED_RVA: 0x51f293c
        public void StartCharge(EntityContext context)
        {
            GetStartChargeResource(context).SetAmount(context.TsNow.Now);
            _startDroneChargeReward.Award(context.Player, context.Arguments);
        }

        // PORTED_RVA: 0x51f2be0
        public void StopCharge(EntityContext context, IDurabilityInventoryStack durabilityStack)
        {
            int accumulated = CalculateAccumulatedCharge(context, durabilityStack);
            durabilityStack.ChangeDurability(accumulated);
            _stopDroneChargeReward.Award(context.Player, context.Arguments);
        }

        // PORTED_RVA: 0x51f3050
        public void SkipDurationDroneCharge(EntityContext context, IDurabilityInventoryStack durabilityStack, int countDurationsForSkip)
        {
            int accumulated = CalculateAccumulatedCharge(context, durabilityStack);
            durabilityStack.ChangeDurability(accumulated + countDurationsForSkip);
            GetStartChargeResource(context).SetAmount(context.TsNow.Now);
            _skipDroneChargeReward.Award(context.Player, context.Arguments);
        }

        // PORTED_RVA: 0x51f2b20
        public IResource GetStartChargeResource(EntityContext context)
        {
            return context.Player.Resources[_startChargeTsResourceId];
        }

        // PORTED_RVA: 0x51f2d4c
        public int CalculateAccumulatedCharge(EntityContext context, IDurabilityInventoryStack droneStack)
        {
            double chargeTimeOfOneDuration = ChargeTimeOfOneDuration.Generate(context.Player, context.Arguments);
            double startChargeTs = GetStartChargeResource(context).GetAmount();
            double now = context.TsNow.Now;
            int maxDurability = droneStack.GetMaximumDurability();
            int currentDurability = droneStack.Durability;
            int elapsedDurations = (int)((now - startChargeTs) / chargeTimeOfOneDuration);
            if (elapsedDurations < 0)
            {
                return 0;
            }
            int remaining = maxDurability - currentDurability;
            return remaining <= elapsedDurations ? remaining : elapsedDurations;
        }
    }
}
