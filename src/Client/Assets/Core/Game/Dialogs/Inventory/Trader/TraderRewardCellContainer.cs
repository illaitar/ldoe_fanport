// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Trader.TraderRewardCellContainer
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Trader
{
    public class TraderRewardCellContainer : RewardCellContainer
    {
        [Header("Mark")]
        [SerializeField]
        private StateGroup _markState;
        [Header("Lock")]
        [SerializeField]
        private StateGameObject _lockState;

        // PORTED_RVA: 0x5094c84
        public void SetMark(bool value)
        {
            _markState.State = value ? 1 : 0;
        }

        // PORTED_RVA: 0x5094ca4
        public void SetLock(bool value)
        {
            if (_lockState == null)
            {
                return;
            }
            _lockState.State = value ? 1 : 0;
        }

        // PORTED_RVA: 0x5094dc8
        public TraderRewardCellContainer()
        {
        }
    }
}
