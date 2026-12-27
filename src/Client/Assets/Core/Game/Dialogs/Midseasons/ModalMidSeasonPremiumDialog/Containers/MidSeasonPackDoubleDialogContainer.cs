// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.ModalMidSeasonPremiumDialog.Containers.MidSeasonPackDoubleDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.Containers.Packs.Dialogs;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Midseasons.ModalMidSeasonPremiumDialog.Containers
{
    public class MidSeasonPackDoubleDialogContainer : ShopPackDoubleDialogContainer, IMidSeasonStoredRewardsLogicContainer
    {
        [SerializeField]
        private MidSeasonStoredRewardsController _midSeasonStoredRewardsController;

        public MidSeasonStoredRewardsController StoredRewardsController
        {
            // PORTED_RVA: 0x4fc4bf0
            get => _midSeasonStoredRewardsController;
        }

        // PORTED_RVA: 0x4fc4bf8
        public MidSeasonPackDoubleDialogContainer()
        {
        }
    }
}
