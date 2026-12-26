// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DroneCharger.DroneChargerDialogDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.PlayerDrone;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.DroneCharger
{
    public class DroneChargerDialogDescription : Description
    {
        // PORTED_RVA: 0x50f08e8
        public string SkipSyncPriceActionId { get; }

        // PORTED_RVA: 0x50f08f0
        public string ConfirmSkipDialogContentId { get; }

        // PORTED_RVA: 0x50f08f8
        public string SkipTimerPlaceAnalytics { get; }

        // PORTED_RVA: 0x50f0900
        public string InventoryForDrone { get; }

        // PORTED_RVA: 0x50f0908
        public IAmount MinDurabilityForReturn { get; }

        // PORTED_RVA: 0x50f0910
        public IAmount UnchargedSegmentColorStateAmount { get; }

        // PORTED_RVA: 0x50f0918
        public IAmount ChargingSegmentColorStateAmount { get; }

        // PORTED_RVA: 0x50f0920
        public IAmount ChargedSegmentColorStateAmount { get; }

        // PORTED_RVA: 0x50f0928
        public string WithoutDroneTipTerm { get; }

        // PORTED_RVA: 0x50f0930
        public string ChargeDroneTipTerm { get; }

        // PORTED_RVA: 0x50f0938
        public string FullChargeDroneTipTerm { get; }

        // PORTED_RVA: 0x50eedfc
        public DroneChargerDialogDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SkipSyncPriceActionId = descrNode.GetString("skip_sync_price_action_id", string.Empty);
            ConfirmSkipDialogContentId = descrNode.GetString("confirm_skip_dialog_content_id", string.Empty);
            SkipTimerPlaceAnalytics = descrNode.GetString("skip_timer_place_analytics", string.Empty);
            InventoryForDrone = descrNode.GetString("inventory_for_drone", string.Empty);
            MinDurabilityForReturn = BuildTypedDescription<IAmount>(descrNode.GetValue("min_durability_for_return", 0));
            IDictionary<string, object> segmentColorStateAmounts = descrNode.GetNode("segment_color_state_amounts");
            UnchargedSegmentColorStateAmount = BuildTypedDescription<IAmount>(segmentColorStateAmounts.GetValue("uncharged_state_amount", 0));
            ChargingSegmentColorStateAmount = BuildTypedDescription<IAmount>(segmentColorStateAmounts.GetValue("charging_state_amount", 0));
            ChargedSegmentColorStateAmount = BuildTypedDescription<IAmount>(segmentColorStateAmounts.GetValue("charged_state_amount", 0));
            WithoutDroneTipTerm = descrNode.GetString("without_drone_tip_term", string.Empty);
            ChargeDroneTipTerm = descrNode.GetString("charge_drone_tip_term", string.Empty);
            FullChargeDroneTipTerm = descrNode.GetString("full_charge_drone_tip_term", string.Empty);
        }

        // PORTED_RVA: 0x50eda74
        public bool IsCharged(PlayerDroneModel drone, IDurabilityInventoryStack durabilityStack)
        {
            return CalcCurrentDurability(drone, durabilityStack) >= durabilityStack.GetMaximumDurability();
        }

        // PORTED_RVA: 0x50edb34
        public int CalcCurrentDurability(PlayerDroneModel drone, IDurabilityInventoryStack durabilityStack)
        {
            return durabilityStack.Durability + drone.CalculateAccumulatedCharge(durabilityStack);
        }

        // PORTED_RVA: 0x50edbf8
        public double CalcCurrentSegmentChargeTime(PlayerDroneModel drone, IDurabilityInventoryStack durabilityStack)
        {
            return drone.GetChargeDuration() - drone.GetOneSegmentChargeDuration() * drone.CalculateAccumulatedCharge(durabilityStack);
        }

        // PORTED_RVA: 0x50edc60
        public double CalcCurrentSegmentChargeProgress(PlayerDroneModel drone, IDurabilityInventoryStack durabilityStack)
        {
            return Mathf.Clamp01((float)(CalcCurrentSegmentChargeTime(drone, durabilityStack) / drone.GetOneSegmentChargeDuration()));
        }
    }
}
