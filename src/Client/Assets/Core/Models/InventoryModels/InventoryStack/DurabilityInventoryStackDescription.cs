// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.DurabilityInventoryStackDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.WeaponModules.Adapter;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class DurabilityInventoryStackDescription : InventoryStackDescription
    {
        // PORTED_RVA: 0x5d7ba78
        public int MaxDurability { get; }

        // PORTED_RVA: 0x5d7ba80
        public bool Brokeable { get; }

        // PORTED_RVA: 0x5d7ba88
        public int MaxRechargeableCount { get; }

        // PORTED_RVA: 0x5d7ba90
        public bool IsRechargeable => MaxRechargeableCount > 0;

        // PORTED_RVA: 0x5d7baa0
        public IWeaponModulesAdapter ServerAdapter { get; }

        // PORTED_RVA: 0x5d7b46c
        public DurabilityInventoryStackDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Brokeable = descrNode.GetBool("brokeable", true);
            MaxDurability = descrNode.GetInt("max_durability", 0);
            MaxRechargeableCount = descrNode.GetInt("max_rechargeable_count", 0);
            ServerAdapter = BuildTypedDescription<IWeaponModulesAdapter>(descrNode.TryGetNode("server_adapter"));
        }

        // PORTED_RVA: 0x5d7c8a0
        public int GetRechargeableLeftCount(IDurabilityInventoryStack stack)
        {
            int recharges = stack.AdditionalData.GetInt("recharges", 0);
            return Math.Max(MaxRechargeableCount - recharges, 0);
        }

        // PORTED_RVA: 0x5d7c9b0
        public int Recharge(IDurabilityInventoryStack stack, int rechargeAmount, int decreaseMaxDurability)
        {
            int recharges = stack.AdditionalData.GetInt("recharges", 0) + 1;
            stack.AdditionalData["recharges"] = recharges;
            stack.ChangeDurability(rechargeAmount);
            stack.DecreaseMaxDurability(decreaseMaxDurability);
            return Math.Max(MaxRechargeableCount - recharges, 0);
        }
    }
}
