// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.ModalMidSeasonPremiumDialog.Logics.MidSeasonStoredRewardsLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Midseasons.ModalMidSeasonPremiumDialog.Containers;
using Assets.Core.Game.Shop.PackLogic;
using Assets.Core.Manager;
using Assets.Core.Models.Shop.Model;

namespace Assets.Core.Game.Dialogs.Midseasons.ModalMidSeasonPremiumDialog.Logics
{
    public class MidSeasonStoredRewardsLogic : ShopPackLogic<MidSeasonPremiumDialogDescription, IMidSeasonStoredRewardsLogicContainer>
    {
        // PORTED_RVA: 0x4fc4a18
        public MidSeasonStoredRewardsLogic(
            GameManager manager,
            MidSeasonPremiumDialogDescription logicViewDescription,
            IMidSeasonStoredRewardsLogicContainer logicContainer,
            IShopPackModel packModel)
            : base(manager, logicViewDescription, logicContainer, packModel)
        {
        }

        // PORTED_RVA: 0x4fc4a90
        protected override void OnInit()
        {
            _logicContainer.StoredRewardsController.Init(_manager, _logicViewDescription);
        }

        // PORTED_RVA: 0x4fc4b3c
        public override void Update()
        {
        }

        // PORTED_RVA: 0x4fc4b40
        protected override void OnDispose()
        {
            _logicContainer.StoredRewardsController.Dispose();
        }
    }
}
