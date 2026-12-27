// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Premium.TrophyRoadPremiumDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.Containers.Packs.Dialogs;
using Assets.Core.Game.UI.State;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Premium
{
    public class TrophyRoadPremiumDialogContainer : ShopPackDialogContainer
    {
        private enum PremiumPurchasedState
        {
            None = 0,
            Base = 1,
            Plus = 2,
        }

        private enum PremiumLayoutState
        {
            Base = 0,
            Plus = 1,
        }

        [SerializeField]
        private StateElementBase _premiumLayoutState;
        [SerializeField]
        private StateElementBase _buyButtonsState;
        [Space]
        [SerializeField]
        private PremiumPassContainer _basePremiumBonusesContainer;
        [SerializeField]
        private PremiumPassContainer _plusPremiumBonusesContainer;
        [SerializeField]
        private PremiumRewardsContainer _premiumRewardsContainer;

        // PORTED_RVA: 0x4e12a18
        // PORTED_RVA: 0x4e12a20
        [field: SerializeField]
        public CanvasGroup CanvasGroup { get; private set; }

        // PORTED_RVA: 0x4e12a28
        public PremiumPassContainer BasePremiumBonusesContainer => _basePremiumBonusesContainer;

        // PORTED_RVA: 0x4e12a30
        public PremiumPassContainer PlusPremiumBonusesContainer => _plusPremiumBonusesContainer;

        // PORTED_RVA: 0x4e12a38
        public PremiumRewardsContainer PremiumRewardsContainer => _premiumRewardsContainer;

        // PORTED_RVA: 0x4e12448
        public void SetTitle(string term)
        {
            Name.text = LocalizationManager.GetTermTranslation(term);
        }

        // PORTED_RVA: 0x4e12828
        public void SetPremiumLayoutState(bool isPremium, bool isPremiumPlus)
        {
            if (!isPremium)
            {
                _buyButtonsState.State = (int)PremiumPurchasedState.None;
                _premiumLayoutState.State = (int)PremiumLayoutState.Base;
                return;
            }

            _buyButtonsState.State = (int)(isPremiumPlus ? PremiumPurchasedState.Plus : PremiumPurchasedState.Base);
            _premiumLayoutState.State = (int)(isPremiumPlus ? PremiumLayoutState.Plus : PremiumLayoutState.Base);
        }

        // PORTED_RVA: 0x4e12a40
        public TrophyRoadPremiumDialogContainer()
        {
        }
    }
}
