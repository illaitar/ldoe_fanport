// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.Factory.WeaponPerkTooltipBuilder
namespace Assets.Core.Game.Battle.Gui.Tooltips.Factory
{
    public class WeaponPerkTooltipBuilder
    {
        private readonly global::Client.Models.References.References _references;
        private readonly global::Assets.Core.Manager.LoadManager _loadManager;

        // PORTED_RVA: 0x4c91a80
        public WeaponPerkTooltipBuilder(global::Client.Models.References.References references, global::Assets.Core.Manager.LoadManager loadManager)
        {
            _references = references;
            _loadManager = loadManager;
        }

        // PORTED_RVA: 0x4c91ac4
        public global::System.ValueTuple<global::UnityEngine.Sprite, string> Build(global::Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStack weaponStack, global::Assets.Core.Models.Users.Player player, global::Assets.Core.Models.Arguments.IArguments args)
        {
            string perkId = weaponStack.GetPerkId(player, args);
            if (!string.IsNullOrEmpty(perkId))
            {
                global::Assets.Core.Models.PlayerPerks.Views.PlayerPerkView perkView = _references.PlayerPerkViews.Perks[perkId];
                return new global::System.ValueTuple<global::UnityEngine.Sprite, string>(
                    _loadManager.GetSprite(perkView.Icon),
                    global::I2.Loc.LocalizationManager.GetTermTranslation(perkView.Caption));
            }

            return default;
        }
    }
}
