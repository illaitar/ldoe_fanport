// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseQuickSlotLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Core.Models.LocationActions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseQuickSlotLocationActionView : LocationActionView<UseQuickSlotLocationAction, LocationActionViewDescriptionBase>
    {
        // PORTED_RVA: 0x4662148
        public UseQuickSlotLocationActionView(GameManager manager, BattleController battleController, UseQuickSlotLocationAction action)
            : base(manager, battleController, action)
        {
            action.OnUse += OnUseSlot;
            action.OnEquip += OnEquipSlot;
        }

        // PORTED_RVA: 0x466225c
        private void OnUseSlot()
        {
            if (!string.IsNullOrEmpty(Action.InventoryStackView.SoundUse))
            {
                Manager.SoundManager.PlaySound(Action.InventoryStackView.SoundUse);
            }
        }

        // PORTED_RVA: 0x46622c0
        private void OnEquipSlot()
        {
            Manager.SoundManager.PlaySound("sounds_other_take_loot");
        }

        // PORTED_RVA: 0x466231c
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x4662320
        protected override void OnDispose()
        {
            Action.OnUse -= OnUseSlot;
            Action.OnEquip -= OnEquipSlot;
            base.OnDispose();
        }
    }
}
