// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BuilderTurret.BuilderTurretViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.BuilderTurret
{
    public class BuilderTurretViewDescription
    {
        public string UpgradeCaptionText { get; private set; }
        public string MaxFuelAmountId { get; private set; }
        public string AdditionalAttackText { get; private set; }
        public string AdditionalDurabilityText { get; private set; }
        public BuilderTurretCellViewDescription FuelCell { get; private set; }
        public BuilderTurretCellViewDescription RepareCell { get; private set; }

        // PORTED_RVA: 0x5153748
        public BuilderTurretViewDescription(IDictionary<string, object> descrNode)
        {
            UpgradeCaptionText = descrNode.GetString("upgrade_caption_text", string.Empty);
            MaxFuelAmountId = descrNode.GetString("max_fuel_amount_id", string.Empty);
            AdditionalAttackText = descrNode.GetString("additional_attack_text", string.Empty);
            AdditionalDurabilityText = descrNode.GetString("additional_durability_text", string.Empty);
            FuelCell = new BuilderTurretCellViewDescription(descrNode.GetNode("fuel_cell"));
            RepareCell = new BuilderTurretCellViewDescription(descrNode.GetNode("repare_cell"));
        }
    }
}
