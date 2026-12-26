// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.GachaPreviewDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.Controllers.Gacha.DotaGacha;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class GachaPreviewDialog : OkNotifyDialog
    {
        [SerializeField]
        private List<GachaPreviewRewardCellController> _cells;

        [SerializeField]
        private ShopDotaGachaDiceController _dice;

        [SerializeField]
        private Localize TitleLocalize;

        private string _rewardInfoId;

        // PORTED_RVA: 0x4f10800
        public void Setup(string rewardInfoId)
        {
            _rewardInfoId = rewardInfoId;
        }

        // PORTED_RVA: 0x4f10808
        protected override void OnShow()
        {
            base.OnShow();
            IDictionary<string, object> node = _manager.References.ContentViews["gacha_preview_dialog"].ParamsNode.GetNode(_rewardInfoId);
            TitleLocalize.Term = node.GetString("title", "shop_dota_gacha_infinite_name");
            InitCells(node);
            GachaInit(node);
        }

        // PORTED_RVA: 0x4f10918
        private void InitCells(IDictionary<string, object> rawDescriptionNode)
        {
            IList<IDictionary<string, object>> cellsNodes = rawDescriptionNode.GetNodeList("cells");
            List<GachaPreviewRewardCellDescription> descriptions = new List<GachaPreviewRewardCellDescription>(cellsNodes.Count);
            foreach (IDictionary<string, object> cellNode in cellsNodes)
            {
                descriptions.Add(new GachaPreviewRewardCellDescription(cellNode));
            }

            for (int i = 0; i < descriptions.Count && i < _cells.Count; i++)
            {
                _cells[i].Init(_manager, descriptions[i]);
            }
        }

        // PORTED_RVA: 0x4f10d80
        private void GachaInit(IDictionary<string, object> rawDescriptionNode)
        {
            string dotaGachaViewId = rawDescriptionNode.GetString("dota_gacha_view_id", string.Empty);
            _dice.Init(_manager, _manager.References.ShopDotaGachasViewDescriptions[dotaGachaViewId]);
        }

        // PORTED_RVA: 0x4f11140
        protected override void OnHide()
        {
            base.OnHide();
            _dice.Dispose();
            foreach (GachaPreviewRewardCellController cell in _cells)
            {
                cell.Dispose();
            }
        }
    }
}
