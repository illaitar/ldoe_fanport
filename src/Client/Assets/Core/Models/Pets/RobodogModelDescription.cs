// PORTED_CLASS: Assets.Core.Models.Pets.RobodogModelDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Pets
{
    public sealed class RobodogModelDescription : global::Assets.Core.Models.Description.Description
    {
        public readonly RobodogSpawnDescription SpawnDescription;
        public readonly List<string> ChargingStationFurnitureIds;
        public readonly IAmount EnergyLossPerInterval;
        public readonly IAmount EnergyChargePerSec;
        public readonly IAmount DragBoxDurabilityLossPerSec;
        public readonly IAmount InventoryDurabilityLossPerSec;
        public readonly string FollowHintTerm;
        public readonly string DragBoxHintTerm;
        public readonly string AtvStorageFullHintTerm;
        public readonly string MotorcycleStorageFullHintTerm;
        public readonly string NeedChargeHintTerm;
        public readonly List<string> DragSounds;
        public readonly string OutOfEnergySound;

        // PORTED_RVA: 0x5cb8398
        public RobodogModelDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            SpawnDescription = new RobodogSpawnDescription(descrNode.GetNode("robodog"));
            ChargingStationFurnitureIds = descrNode.GetStringList("charging_station_furnitures");
            EnergyLossPerInterval = BuildTypedDescription<IAmount>(descrNode.GetNode("energy_loss_per_interval"));
            EnergyChargePerSec = BuildTypedDescription<IAmount>(descrNode.GetNode("energy_charge_per_sec"));
            DragBoxDurabilityLossPerSec = BuildTypedDescription<IAmount>(descrNode.GetNode("dragbox_durability_loss_per_sec"));
            InventoryDurabilityLossPerSec = BuildTypedDescription<IAmount>(descrNode.GetNode("inventory_durability_loss_per_sec"));
            FollowHintTerm = descrNode.GetString("follow_hint_term", "");
            DragBoxHintTerm = descrNode.GetString("dragbox_hint_term", "");
            AtvStorageFullHintTerm = descrNode.GetString("atv_storage_full_hint_term", "");
            MotorcycleStorageFullHintTerm = descrNode.GetString("motorcycle_storage_full_hint_term", "");
            NeedChargeHintTerm = descrNode.GetString("need_charge_hint_term", "");
            DragSounds = descrNode.GetStringList("drag_sounds");
            OutOfEnergySound = descrNode.GetString("out_of_energy_sound", "");
        }
    }
}
