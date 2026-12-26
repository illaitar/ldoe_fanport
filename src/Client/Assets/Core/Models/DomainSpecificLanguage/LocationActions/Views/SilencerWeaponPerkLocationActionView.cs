// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.SilencerWeaponPerkLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.WeaponSlots;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class SilencerWeaponPerkLocationActionView : WeaponPerkLocationActionView
    {
        private readonly SilencerWeaponPerkLocationActionViewDescription _silencerViewDescription;

        // PORTED_RVA: 0x464ce48
        public SilencerWeaponPerkLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action) : base(manager, battleController, action)
        {
            _silencerViewDescription = (SilencerWeaponPerkLocationActionViewDescription)ViewDescription;
        }

        // PORTED_RVA: 0x464cf30
        protected override void PlayPerkSound()
        {
            WeaponSlot slot = ((WeaponInventoryStack)Action.Character.WeaponStack).GetSlot(_silencerViewDescription.SilencerSlotId);
            if (slot != null && slot.CurrentModule != null && slot.CurrentModule.Id.Equals(_silencerViewDescription.SilencerModuleId))
            {
                if (!string.IsNullOrEmpty(_silencerViewDescription.SilencerSound))
                {
                    PlaySound(_silencerViewDescription.SilencerSound);
                }
            }
            else if (!string.IsNullOrEmpty(_perkViewDescription.Sound))
            {
                PlaySound(_perkViewDescription.Sound);
            }
        }
    }
}
