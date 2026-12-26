// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.Factory.TooltipParamsFactory
namespace Assets.Core.Game.Battle.Gui.Tooltips.Factory
{
    public class TooltipParamsFactory
    {
        private readonly global::Assets.Core.Manager.GameManager _gameManager;
        private readonly global::Client.Models.References.References _references;
        private readonly global::Assets.Core.Manager.LoadManager _loadManager;
        private readonly global::Assets.Core.Models.Users.Player _player;
        private readonly global::Assets.Core.Game.Battle.Gui.Tooltips.Factory.WeaponStatsTooltipBuilder _singleStatsBuilder;
        private readonly global::Assets.Core.Game.Battle.Gui.Tooltips.Factory.WeaponModsTooltipBuilder _singleModsBuilder;
        private readonly global::Assets.Core.Game.Battle.Gui.Tooltips.Factory.WeaponPerkTooltipBuilder _singlePerkBuilder;
        private readonly global::Assets.Core.Game.Battle.Gui.Tooltips.Factory.InventoryItemStatsTooltipBuilder _itemStatsBuilder;
        private readonly global::Assets.Core.Game.Battle.Gui.Tooltips.Factory.InventoryItemGearScoreTooltipBuilder _itemGearScoreBuilder;
        private readonly global::Assets.Core.Game.Battle.Gui.Tooltips.Factory.InventoryItemSetTooltipBuilder _itemSetBuilder;
        private const string StatLinePrepareTextFormat = "\n{0}";
        private const string StatLineTextFormat = "\n{0}: {1}";

        // PORTED_RVA: 0x4c8f054
        public TooltipParamsFactory(global::Assets.Core.Manager.GameManager gameManager)
        {
            _gameManager = gameManager;
            _references = gameManager.References;
            _loadManager = gameManager.LoadManager;
            _player = gameManager.Player;
            _singleModsBuilder = new global::Assets.Core.Game.Battle.Gui.Tooltips.Factory.WeaponModsTooltipBuilder(_references, _loadManager);
            _singlePerkBuilder = new global::Assets.Core.Game.Battle.Gui.Tooltips.Factory.WeaponPerkTooltipBuilder(_references, _loadManager);
            _singleStatsBuilder = new global::Assets.Core.Game.Battle.Gui.Tooltips.Factory.WeaponStatsTooltipBuilder(_references, gameManager.Player);
            _itemStatsBuilder = new global::Assets.Core.Game.Battle.Gui.Tooltips.Factory.InventoryItemStatsTooltipBuilder();
            _itemGearScoreBuilder = new global::Assets.Core.Game.Battle.Gui.Tooltips.Factory.InventoryItemGearScoreTooltipBuilder();
            _itemSetBuilder = new global::Assets.Core.Game.Battle.Gui.Tooltips.Factory.InventoryItemSetTooltipBuilder(_references);
        }

        // PORTED_RVA: 0x4c8f2b8
        public global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams BuildSimpleTermParams(string captionTerm, string descriptionTerm, bool needMoveWhenOverlap = true)
        {
            return new global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams(captionTerm, descriptionTerm, needMoveWhenOverlap);
        }

        // PORTED_RVA: 0x4c8f328
        public global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams BuildParamsWithAdditionalDescription(string captionTerm, string descriptionTerm, string additionalTerm, bool needMoveWhenOverlap = true)
        {
            bool hasAdditional = !string.IsNullOrEmpty(additionalTerm);
            string caption = global::I2.Loc.LocalizationManager.GetTermTranslation(captionTerm);
            string description = global::I2.Loc.LocalizationManager.GetTermTranslation(descriptionTerm);
            string additional = hasAdditional ? global::I2.Loc.LocalizationManager.GetTermTranslation(additionalTerm) : string.Empty;
            return new global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams(caption, description, needMoveWhenOverlap, additional, hasAdditional);
        }

        // PORTED_RVA: 0x4c8f4b0
        public global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams BuildSimpleParams(string caption, string text)
        {
            return new global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams(caption, text, true);
        }

        // PORTED_RVA: 0x4c8f51c
        public global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams BuildExpiringParams(string caption, string text, string expiringText, double expiringTs)
        {
            return new global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams(caption, text, expiringText, expiringTs, false);
        }

        // PORTED_RVA: 0x4c8f5b0
        public global::Assets.Core.Game.Battle.Gui.Tooltips.TabTooltipParams BuildTabParams(string text, global::UnityEngine.Vector2 position, global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipConfig config)
        {
            return new global::Assets.Core.Game.Battle.Gui.Tooltips.TabTooltipParams(text, position, config);
        }

        // PORTED_RVA: 0x4c8f630
        public global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams BuildColoredParams(string caption, string text, global::UnityEngine.Color captionColor)
        {
            return new global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams(caption, text, captionColor);
        }

        // PORTED_RVA: 0x4c8f6c8
        private string GetDescriptionForStackView(global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView stackView)
        {
            if (stackView.HasDescriptionLabel)
            {
                return stackView.DescriptionLabel.GetLabel(_gameManager.Player, _gameManager.EntityContext.Arguments);
            }

            if (stackView.Descriptions == null)
            {
                return global::I2.Loc.LocalizationManager.GetTermTranslation(stackView.Description);
            }

            int count = stackView.Descriptions.Count;
            string result = string.Empty;
            for (int i = 0; i < count; i++)
            {
                string line = global::I2.Loc.LocalizationManager.GetTermTranslation(stackView.Descriptions[i]);
                result += line;
                if (i != count - 1)
                {
                    result += "\n";
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4c8f94c
        public global::Assets.Core.Game.Battle.Gui.Tooltips.WeaponTooltipParams BuildWeaponParams(global::Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStack weaponStack)
        {
            global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView stackView = _references.InventoryStackViews[weaponStack.Id];
            string perkId = weaponStack.GetPerkId(_player, _player.Context.Arguments);
            bool showPerkSeparator = !string.IsNullOrEmpty(perkId) && stackView.ShowPerk;
            global::System.ValueTuple<string, double> expiringInfo = _singleStatsBuilder.GetExpiringInfo(weaponStack);
            string caption = global::I2.Loc.LocalizationManager.GetTermTranslation(stackView.Name);
            string description = GetDescriptionForStackView(stackView);
            global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.Sprite, string, global::UnityEngine.Color>> mods = _singleModsBuilder.Build(weaponStack);
            global::System.ValueTuple<global::UnityEngine.Sprite, string> perk = _singlePerkBuilder.Build(weaponStack, _player, _player.Context.Arguments);
            string stats = _singleStatsBuilder.Build(weaponStack);
            return new global::Assets.Core.Game.Battle.Gui.Tooltips.WeaponTooltipParams(caption, description, mods, showPerkSeparator, perk, stats, expiringInfo.Item1, expiringInfo.Item2);
        }

        // PORTED_RVA: 0x4c8fb90
        public global::Assets.Core.Game.Battle.Gui.Tooltips.WeaponTooltipParams BuildWeaponParamsWithRewardInfo(global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo singleRewardInfo)
        {
            global::System.ValueTuple<string, double> expiringInfo = singleRewardInfo.InventoryStack is global::Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStack weaponStack
                ? _singleStatsBuilder.GetExpiringInfo(weaponStack)
                : new global::System.ValueTuple<string, double>(string.Empty, 0.0);

            string caption = global::I2.Loc.LocalizationManager.GetTermTranslation(singleRewardInfo.Name);
            string description = global::I2.Loc.LocalizationManager.GetTermTranslation(singleRewardInfo.Description);
            global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.Sprite, string, global::UnityEngine.Color>> weaponSlots = singleRewardInfo.GetWeaponSlots(_gameManager);
            return new global::Assets.Core.Game.Battle.Gui.Tooltips.WeaponTooltipParams(caption, description, weaponSlots, singleRewardInfo.HasPerk, singleRewardInfo.Perk, singleRewardInfo.Stats, expiringInfo.Item1, expiringInfo.Item2);
        }

        // PORTED_RVA: 0x4c8fd8c
        public global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams BuildStackParams(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView stackView = _references.InventoryStackViews[stack.Id];
            string caption = global::I2.Loc.LocalizationManager.GetTermTranslation(stackView.Name);
            string description = GetDescriptionForStackView(stackView);
            return new global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams(caption, description, true);
        }

        // PORTED_RVA: 0x4c8ff18
        public global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams BuildParams(global::Models.Model.InventoryItem.IInventoryItemDescription itemDescription)
        {
            global::Assets.Core.Models.Sync.SyncInventoryItemViewDescription viewDescription = _references.SyncInventoryItemViewDescriptions[itemDescription.Id];
            string caption = global::I2.Loc.LocalizationManager.GetTermTranslation(viewDescription.Name);
            string description = global::I2.Loc.LocalizationManager.GetTermTranslation(viewDescription.Description);
            string stats = _itemStatsBuilder.Build(itemDescription);
            string gearScore = _itemGearScoreBuilder.Build(itemDescription);
            string itemSet = _itemSetBuilder.Build(itemDescription);
            bool showSeparator = !string.IsNullOrEmpty(viewDescription.AdditionalDescription);
            return new global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams(caption, description, stats, gearScore, itemSet, showSeparator, viewDescription.ShowTooltipGs);
        }

        // PORTED_RVA: 0x4c90150
        public global::Assets.Core.Game.Battle.Gui.Tooltips.SpellItemTooltipParams BuildSpellItemParams(global::Models.Model.InventoryItem.IInventoryItemDescription itemDescription, global::Models.Model.Spell.ISpellDescription spellDescription)
        {
            global::Assets.Core.Sync.Controllers.Battle.Spells.SyncSpellViewDescription spellView = _references.SyncSpellViewDescriptions[spellDescription.Id];
            global::Assets.Core.Models.Sync.SyncInventoryItemViewDescription itemView = _references.SyncInventoryItemViewDescriptions[itemDescription.Id];
            string caption = global::I2.Loc.LocalizationManager.GetTermTranslation(itemView.Name);
            string description = global::I2.Loc.LocalizationManager.GetTermTranslation(itemView.Description);
            string stats = _itemStatsBuilder.Build(itemDescription);
            string gearScore = _itemGearScoreBuilder.Build(itemDescription);
            global::UnityEngine.Sprite spellIcon = _loadManager.GetSprite(spellView.Icon);
            string spellHeader = global::I2.Loc.LocalizationManager.GetTermTranslation(spellView.TooltipHeader);
            string spellBody = global::I2.Loc.LocalizationManager.GetTermTranslation(spellView.TooltipBody);
            return new global::Assets.Core.Game.Battle.Gui.Tooltips.SpellItemTooltipParams(caption, description, stats, gearScore, spellIcon, spellHeader, spellBody, itemView.ShowTooltipGs);
        }

        // PORTED_RVA: 0x4c90464
        public global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams BuildStackParams(string stackId)
        {
            global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView stackView = _references.InventoryStackViews[stackId];
            global::Assets.Core.Models.InventoryModels.InventoryStack.InventoryStackDescription stackDescription = _references.InventoryStacks[stackId];
            string caption = global::I2.Loc.LocalizationManager.GetTermTranslation(stackView.Name);
            string description = GetDescriptionForStackView(stackView) + HandleItemStats(stackId);
            if (!string.IsNullOrEmpty(stackView.ExpiringTerm))
            {
                if (stackDescription.Behaviours.TryGetValue("expiring", out global::Assets.Core.Models.InventoryModels.InventoryStack.Behaviours.IInventoryStackBehaviourDescription behaviour)
                    && behaviour is global::Assets.Core.Models.InventoryModels.InventoryStack.Behaviours.ExpiringInventoryStackBehaviour expiringBehaviour)
                {
                    double expiringTs = expiringBehaviour.ExpiringTs.Generate(_player, _player.Context.Arguments);
                    string expiringText = global::I2.Loc.LocalizationManager.GetTermTranslation(stackView.ExpiringTerm);
                    return new global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams(caption, description, expiringText, expiringTs, false);
                }
            }

            return new global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams(caption, description, true);
        }

        // PORTED_RVA: 0x4c90e78
        public global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams BuildChristmasToyStackParams(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView stackView = _references.InventoryStackViews[stack.GetDescription().Id];
            double ratingPoints = _references.ChristmasTreeToyRatingDescription.GetRatingPoints(_player, stack);
            string caption = global::I2.Loc.LocalizationManager.GetTermTranslation(stackView.Name);
            string description = GetDescriptionForStackView(stackView);
            string additional = string.Format(global::I2.Loc.LocalizationManager.GetTermTranslation("inventory_stack_view_new_year_toy_grade_description"), ratingPoints);
            return new global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams(caption, description, additional, false);
        }

        // PORTED_RVA: 0x4c910bc
        public global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams BuildChristmasToyParamsWithRewardInfo(global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo singleRewardInfo, double ratingPoints)
        {
            string caption = global::I2.Loc.LocalizationManager.GetTermTranslation(singleRewardInfo.Name);
            string description = global::I2.Loc.LocalizationManager.GetTermTranslation(singleRewardInfo.Description);
            string additional = string.Format(global::I2.Loc.LocalizationManager.GetTermTranslation("inventory_stack_view_new_year_toy_grade_description"), ratingPoints);
            return new global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams(caption, description, additional, false);
        }

        // PORTED_RVA: 0x4c9124c
        public global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams BuildGachaParams(global::Models.Model.Gacha.IGachaDescription gachaDescription)
        {
            global::Assets.Core.Models.Sync.SyncGachaViewDescription gachaView = _references.SyncGachaViewDescriptions[gachaDescription.Id];
            string caption = global::I2.Loc.LocalizationManager.GetTermTranslation(gachaView.Name);
            string description = global::I2.Loc.LocalizationManager.GetTermTranslation(gachaView.Description);
            return new global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams(caption, description, true);
        }

        // PORTED_RVA: 0x4c907a4
        private string HandleItemStats(string itemId)
        {
            if (!_references.Items.TryGetValue(itemId, out global::Assets.Core.Models.Items.ItemDescription itemDescription))
            {
                return string.Empty;
            }

            string result = string.Empty;
            if (itemDescription is global::Assets.Core.Models.Items.EquipItemDescription equipItem)
            {
                global::Assets.Core.Models.Equip.StatesEquipBehaviour statesBehaviour = GetStatesEquipBehaviour(equipItem);
                if (statesBehaviour == null)
                {
                    return string.Empty;
                }

                foreach (global::System.Collections.Generic.KeyValuePair<string, float> pair in statesBehaviour.AddModifiers)
                {
                    if (_references.StatsViewDescriptions.TryGetValue(pair.Key, out global::Assets.Core.Game.Shop.ResourceViewDescriptions.ResourceViewDescription resourceView))
                    {
                        global::Assets.Core.Game.Shop.RewardInfo.AmountFormat.IAmountFormatter formatter = string.IsNullOrEmpty(resourceView.AmountFormatter)
                            ? new global::Assets.Core.Game.Shop.RewardInfo.AmountFormat.SimpleAmountFormatter(pair.Value)
                            : global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Shop.RewardInfo.AmountFormat.IAmountFormatter>(resourceView.AmountFormatter, (double)pair.Value);

                        string statName = global::I2.Loc.LocalizationManager.GetTermTranslation(resourceView.Name);
                        result += string.Format(StatLineTextFormat, statName, formatter.GetFormattedAmount());
                    }
                }
            }

            if (!string.IsNullOrEmpty(result))
            {
                result = string.Format(StatLinePrepareTextFormat, result);
            }

            return result;
        }

        // PORTED_RVA: 0x4c913f0
        private static global::Assets.Core.Models.Equip.StatesEquipBehaviour GetStatesEquipBehaviour(global::Assets.Core.Models.Items.EquipItemDescription description)
        {
            global::Assets.Core.Models.Equip.IEquipBehaviour behaviour = description.EquipBehaviour;
            if (behaviour is global::Assets.Core.Models.Equip.CompositeEquipBehaviour composite)
            {
                return global::System.Linq.Enumerable.FirstOrDefault(global::System.Linq.Enumerable.OfType<global::Assets.Core.Models.Equip.StatesEquipBehaviour>(composite.Behaviours));
            }

            return behaviour as global::Assets.Core.Models.Equip.StatesEquipBehaviour;
        }
    }
}
