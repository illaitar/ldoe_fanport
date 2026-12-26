// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseDragBoxChestLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.Manager;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.LootObjects.Views;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseDragBoxChestLocationActionView : UnlockLootObjectLocationActionView
    {
        // PORTED_RVA: 0x465dddc
        public UseDragBoxChestLocationActionView(GameManager manager, BattleController battleController, UnlockLootObjectLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x465dde0
        protected override void OnUnlocked()
        {
            if (!Action.UnlockModel.IsUnlocked)
            {
                BattleController.BattleUiController.Speech(BattleController.Characters[BattleController.Character].CachedTransform, NotifyHudType.Bad, NotifyHudPriority.Great, "ui_locked", 2f, 2f, true);
                return;
            }

            LocationChestController lootController = GetLootController();
            lootController.UpdateViewStateByLockCount(false);
            LootObjectView lootObjectView = Manager.References.LootObjectViews[lootController.LootModel.LootDescription.Id];
            Manager.SoundManager.PlaySound(lootObjectView.LootSounds[lootController.LootModel.PrefabIndex]);
        }
    }
}
