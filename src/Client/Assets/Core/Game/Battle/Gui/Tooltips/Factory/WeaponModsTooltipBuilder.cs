// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.Factory.WeaponModsTooltipBuilder
namespace Assets.Core.Game.Battle.Gui.Tooltips.Factory
{
    public class WeaponModsTooltipBuilder
    {
        private readonly global::Client.Models.References.References _references;
        private readonly global::Assets.Core.Manager.LoadManager _loadManager;

        // PORTED_RVA: 0x4c914f0
        public WeaponModsTooltipBuilder(global::Client.Models.References.References references, global::Assets.Core.Manager.LoadManager loadManager)
        {
            _references = references;
            _loadManager = loadManager;
        }

        // PORTED_RVA: 0x4c91534
        public global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.Sprite, string, global::UnityEngine.Color>> Build(global::Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStack weaponStack)
        {
            global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.Sprite, string, global::UnityEngine.Color>> result = new global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.Sprite, string, global::UnityEngine.Color>>();
            global::Assets.Core.Models.WeaponModules.View.WeaponModulesView moduleViews = _references.WeaponModuleView;
            global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Gui.Tooltip.WeaponModuleRarityViewDescription> rarityDescriptions = _references.WeaponModulesTooltipRarityViewDescription.ViewDescriptions;
            foreach (global::System.Collections.Generic.KeyValuePair<string, global::Assets.Core.Models.WeaponSlots.WeaponSlot> pair in weaponStack.Slots)
            {
                global::Assets.Core.Models.WeaponModules.WeaponModuleDescription module = pair.Value.CurrentModule;
                string moduleId = module.Id;
                if (moduleViews.ContainsKey(moduleId))
                {
                    global::Assets.Core.Models.WeaponModules.View.WeaponModuleView moduleView = moduleViews[moduleId];
                    if (!moduleView.AvoidToDraw)
                    {
                        global::UnityEngine.Sprite icon = _loadManager.GetSprite(moduleView.Icon);
                        string caption = global::I2.Loc.LocalizationManager.GetTermTranslation(moduleView.Caption);
                        global::UnityEngine.Color fontColor = rarityDescriptions[moduleView.Rarity].FontColor;
                        result.Add(new global::System.ValueTuple<global::UnityEngine.Sprite, string, global::UnityEngine.Color>(icon, caption, fontColor));
                    }
                }
            }

            return result;
        }
    }
}
