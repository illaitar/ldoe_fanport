// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.CatRewardCell
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.RewardInfo;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class CatRewardCell : RewardCell
    {
        [SerializeField]
        private CustomText _variantsText;

        // PORTED_RVA: 0x5163830
        protected override void OnDraw()
        {
            base.OnDraw();
            _variantsText.text = _info.Description;
        }

        // PORTED_RVA: 0x5163868
        public CatRewardCell()
        {
        }
    }
}
