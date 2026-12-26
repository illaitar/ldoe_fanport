// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.Factory.WeaponStatsTooltipBuilder
namespace Assets.Core.Game.Battle.Gui.Tooltips.Factory
{
    public class WeaponStatsTooltipBuilder
    {
        private readonly global::Client.Models.References.References _references;
        private readonly global::Assets.Core.Models.Users.Player _player;

        // PORTED_RVA: 0x4c91c0c
        public WeaponStatsTooltipBuilder(global::Client.Models.References.References references, global::Assets.Core.Models.Users.Player player)
        {
            _references = references;
            _player = player;
        }

        // PORTED_RVA: 0x4c91c50
        public string Build(global::Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStack weaponStack)
        {
            global::Assets.Core.Models.Items.WeaponItemDescription itemDescription = _player.References.Items.Get<global::Assets.Core.Models.Items.WeaponItemDescription>(weaponStack.Id);
            global::Assets.Core.Models.Weapon.WeaponDescription weaponDescription = _player.References.Weapons[itemDescription.WeaponId];
            global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView stackView = _player.References.InventoryStackViews[weaponStack.Id];
            global::Assets.Core.Models.WeaponStatAmount.IWeaponStatAmount attackSpeedAmount = _references.WeaponStatAmounts["attack_speed"];
            global::Assets.Core.Models.Characters.CharacterModel character = _player.Character;
            global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.WeaponStatAmount.View.IWeaponStatAmountView> statAmountViews = _references.WeaponStatAmountsView;
            int damage = global::Assets.Core.Models.Characters.StatsCalculatorHelper.GetWeaponDamageInt(character, weaponDescription, weaponStack, global::Assets.Core.Models.Characters.StatsCalculatorHelper.GetWeaponAttackArguments(character));
            float attackSpeed = AttackSpeedCalculate(weaponDescription, attackSpeedAmount, weaponStack);
            int rechargeCount = weaponStack.Description.GetRechargeableLeftCount(weaponStack);
            string damageTerm = global::I2.Loc.LocalizationManager.GetTermTranslation(statAmountViews["damage"].Name);
            string attackSpeedTerm = global::I2.Loc.LocalizationManager.GetTermTranslation(statAmountViews["attack_speed"].Name);
            string rechargeTerm = global::I2.Loc.LocalizationManager.GetTermTranslation(statAmountViews["recharge"].Name);

            global::System.Text.StringBuilder builder = new global::System.Text.StringBuilder();
            bool hasPreviousLine;
            if (stackView.ShowDamage)
            {
                builder.Append(string.Format("{0}: {1}", damageTerm, damage));
                if (stackView.ShowAttackSpeed)
                {
                    builder.AppendLine();
                    builder.Append(string.Format("{0}: {1:F1}", attackSpeedTerm, attackSpeed));
                }

                hasPreviousLine = true;
            }
            else if (stackView.ShowAttackSpeed)
            {
                builder.Append(string.Format("{0}: {1:F1}", attackSpeedTerm, attackSpeed));
                hasPreviousLine = true;
            }
            else
            {
                hasPreviousLine = false;
            }

            if (weaponStack.Description.IsRechargeable)
            {
                if (hasPreviousLine)
                {
                    builder.AppendLine();
                }

                builder.Append(string.Format("{0}: {1}", rechargeTerm, rechargeCount));
            }

            return builder.ToString();
        }

        // PORTED_RVA: 0x4c92440
        public global::System.ValueTuple<string, double> GetExpiringInfo(global::Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStack weaponStack)
        {
            global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView stackView = _player.References.InventoryStackViews[weaponStack.Id];
            if (!string.IsNullOrEmpty(stackView.ExpiringTerm))
            {
                if (weaponStack.Description.Behaviours.TryGetValue("expiring", out global::Assets.Core.Models.InventoryModels.InventoryStack.Behaviours.IInventoryStackBehaviourDescription behaviour)
                    && behaviour is global::Assets.Core.Models.InventoryModels.InventoryStack.Behaviours.ExpiringInventoryStackBehaviour expiringBehaviour)
                {
                    string expiringText = global::I2.Loc.LocalizationManager.GetTermTranslation(stackView.ExpiringTerm);
                    double expiringTs = expiringBehaviour.ExpiringTs.Generate(_player, _player.Context.Arguments);
                    return new global::System.ValueTuple<string, double>(expiringText, expiringTs);
                }
            }

            return new global::System.ValueTuple<string, double>(string.Empty, 0.0);
        }

        // PORTED_RVA: 0x4c92218
        private float AttackSpeedCalculate(global::Assets.Core.Models.Weapon.WeaponDescription weaponDescription, global::Assets.Core.Models.WeaponStatAmount.IWeaponStatAmount weaponSpeedAmount, global::Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStack weaponStack)
        {
            global::Assets.Core.Models.Resources.IResource modifier = _player.Character.Stats["attack_speed_modifier"];
            float speedStat = weaponSpeedAmount.Generate(_player, weaponDescription, weaponStack);
            double speedMod = modifier.GetAmount();
            return 1f / (weaponDescription.AttackDamageTime / (float)(speedMod * speedStat) + weaponDescription.AttackEndingTime / (float)(speedMod * speedStat));
        }
    }
}
