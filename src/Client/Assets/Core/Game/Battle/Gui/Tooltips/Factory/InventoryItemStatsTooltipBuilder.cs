// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.Factory.InventoryItemStatsTooltipBuilder
namespace Assets.Core.Game.Battle.Gui.Tooltips.Factory
{
    public class InventoryItemStatsTooltipBuilder
    {
        // PORTED_RVA: 0x4c8e2e8
        public string Build(global::Models.Model.InventoryItem.IInventoryItemDescription item)
        {
            global::System.Text.StringBuilder builder = new global::System.Text.StringBuilder();
            global::Models.Model.StatsDescription.IStatsDescription stats = item.Stats;
            AddArmorStat(builder, stats);
            AddRadArmorStat(builder, stats);
            AddSpeedStat(builder, stats);
            AddSpellStat(builder, stats);
            return builder.ToString();
        }

        // PORTED_RVA: 0x4c8e3f8
        private void AddArmorStat(global::System.Text.StringBuilder builder, global::Models.Model.StatsDescription.IStatsDescription stat)
        {
            if (stat.Armor != 0)
            {
                builder.AppendLine(string.Format(global::I2.Loc.LocalizationManager.GetTermTranslation("inventory_stack_tooltip_armor"), stat.Armor));
            }
        }

        // PORTED_RVA: 0x4c8e5ac
        private void AddRadArmorStat(global::System.Text.StringBuilder builder, global::Models.Model.StatsDescription.IStatsDescription stat)
        {
            if (stat.RadArmor != 0)
            {
                builder.AppendLine(string.Format(global::I2.Loc.LocalizationManager.GetTermTranslation("inventory_stack_tooltip_rad_armor"), stat.RadArmor));
            }
        }

        // PORTED_RVA: 0x4c8e768
        private void AddSpeedStat(global::System.Text.StringBuilder builder, global::Models.Model.StatsDescription.IStatsDescription stat)
        {
            if (stat.Speed > float.Epsilon)
            {
                builder.AppendLine(string.Format(global::I2.Loc.LocalizationManager.GetTermTranslation("inventory_stack_tooltip_move_speed"), stat.Speed * 100f));
            }
        }

        // PORTED_RVA: 0x4c8e930
        private void AddSpellStat(global::System.Text.StringBuilder builder, global::Models.Model.StatsDescription.IStatsDescription stat)
        {
            global::Models.Model.Spell.ISpellDescription baseSpell = stat.BaseSpell;
            if (baseSpell == null)
            {
                return;
            }

            long precastTime = baseSpell.PrecastTime;
            long castTickTime = baseSpell.CastTickTime;
            int castTicksCount = baseSpell.CastTicksCount;
            long postcastTime = baseSpell.PostcastTime;
            long cooldown = baseSpell.Cooldown;
            long duration = global::System.Math.Max(postcastTime + castTickTime * castTicksCount, cooldown);
            int ticksCount = baseSpell.CastTicksCount;
            string damageTerm = global::I2.Loc.LocalizationManager.GetTermTranslation("inventory_stack_tooltip_damage");
            int damage = baseSpell.SpellEffects.Count > 0 ? baseSpell.SpellEffects[0].Damage : 0;
            builder.AppendLine(string.Format(damageTerm, damage));
            string speedTerm = global::I2.Loc.LocalizationManager.GetTermTranslation("inventory_stack_tooltip_attack_speed");
            double attackSpeed = global::System.Math.Round((double)(1000f / (duration + precastTime) * ticksCount), 1, global::System.MidpointRounding.AwayFromZero);
            builder.AppendLine(string.Format(speedTerm, attackSpeed));
        }

        // PORTED_RVA: 0x4c8f04c
        public InventoryItemStatsTooltipBuilder()
        {
        }
    }
}
