// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.OverheatWeaponInventoryStackDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class OverheatWeaponInventoryStackDescription : WeaponInventoryStackDescription
    {
        // PORTED_RVA: 0x5d7ff10
        public double RotorStartTime { get; }

        // PORTED_RVA: 0x5d7ff18
        public bool UseRotor { get; }

        // PORTED_RVA: 0x5d7ff20
        public double OverheatTime { get; }

        // PORTED_RVA: 0x5d7ff28
        public double CooldownTime { get; }

        // PORTED_RVA: 0x5d7ff30
        public double OverheatCooldownSpeedRatio { get; }

        // PORTED_RVA: 0x5d7ff38
        public OverheatWeaponInventoryStackDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            UseRotor = descrNode.GetBool("use_rotor", true);
            RotorStartTime = descrNode.GetDouble("rotor_start_time", 0.0);
            OverheatTime = descrNode.GetDouble("overheat_time", 0.0);
            CooldownTime = descrNode.GetDouble("cooldown_time", 1.0);
            OverheatCooldownSpeedRatio = OverheatTime / CooldownTime;
        }
    }
}
