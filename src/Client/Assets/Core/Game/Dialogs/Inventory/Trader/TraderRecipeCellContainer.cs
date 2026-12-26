// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Trader.TraderRecipeCellContainer
using Assets.Core.Game.Shop.RewardInfo;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Trader
{
    public class TraderRecipeCellContainer : RewardCellContainer
    {
        [SerializeField]
        private string _notEnouthTextTag = "<color=red>{0}</color>";
        [SerializeField]
        private string _enouthTextTag = "<color=green>{0}</color>";
        [SerializeField]
        private string _defaultTextTag = "<color=white>{0}</color>";

        // PORTED_RVA: 0x5094a5c
        public void SetCurrentRecipeAmount(int currentValue, int maxValue)
        {
            string tag = currentValue < maxValue ? _notEnouthTextTag : _enouthTextTag;
            _amount.text = string.Format("{0}/{1}", string.Format(tag, currentValue), maxValue);
        }

        // PORTED_RVA: 0x5094b40
        public TraderRecipeCellContainer()
        {
        }
    }
}
