// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UnlockPetLootLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UnlockPetLootLocationActionView : UnlockLootObjectLocationActionView
    {
        // PORTED_RVA: 0x465b8e0
        public UnlockPetLootLocationActionView(GameManager manager, BattleController battleController, UnlockLootObjectLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x465b8e4
        protected override void PlayAnimation()
        {
        }

        // PORTED_RVA: 0x465b8e8
        protected override bool CheckAttachProgress()
        {
            return true;
        }
    }
}
