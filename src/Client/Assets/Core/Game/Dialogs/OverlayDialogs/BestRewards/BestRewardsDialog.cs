// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.BestRewards.BestRewardsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.BestRewards
{
    public class BestRewardsDialog : ModalDialogController
    {
        [SerializeField]
        private CustomText _headerCaption;

        [SerializeField]
        private List<BestRewardItemController> _items;

        private IDictionary<string, object> _contentViewParamsNode;
        private BestRewardsViewDescription _viewDescription;

        // PORTED_RVA: 0x4fa86cc
        public void Setup(string id)
        {
            _contentViewParamsNode = _manager.References.ContentViews["best_rewards_dialog"].ParamsNode;
            _viewDescription = new BestRewardsViewDescription(_contentViewParamsNode.GetNode(id));
        }

        // PORTED_RVA: 0x4fa8be0
        protected override void OnShow()
        {
            base.OnShow();
            _headerCaption.text = LocalizationManager.GetTermTranslation(_viewDescription.HeaderCaption, true);
            for (int i = 0; i < _items.Count; i++)
            {
                _items[i].Init(_manager, _viewDescription.Items[i]);
            }
        }

        // PORTED_RVA: 0x4fa8d40
        protected override void OnHidden()
        {
            base.OnHidden();
            DisposeItems();
        }

        // PORTED_RVA: 0x4fa8d5c
        private void DisposeItems()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                _items[i].Dispose();
            }
        }

        // PORTED_RVA: 0x4fa8dec
        protected override void OnConfirmButtonClick()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4fa8dfc
        protected override void OnNativeReturn()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4fa8e0c
        protected override void OnDispose()
        {
            base.OnDispose();
            DisposeItems();
        }

        // PORTED_RVA: 0x4fa8e28
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4fa8ebc
        public BestRewardsDialog()
        {
        }
    }
}
