// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.YesNoDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Content;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using Models.Unit;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class YesNoDialog : YesNowNotifyDialog
    {
        [Space]
        public RectTransform LayoutTransform;
        public ContentSizeFitter ContentSize;

        [Space]
        public CustomText CaptionLabel;
        public CustomText DescriptionLabel;
        public CustomText ConfirmLabel;

        private IReward _confirmReward;
        private Awaiter<(bool, object)> _awaiter = new Awaiter<(bool, object)>();

        // PORTED_RVA: 0x4f1ec60
        protected override void OnSetupParams()
        {
            base.OnSetupParams();
            Setup(
                GetParam<string>("name"),
                GetParam<string>("description"),
                GetParam<string>("button_label"));
        }

        // PORTED_RVA: 0x4f1f140
        public void Setup(string caption, string description, string confirm, bool enableCancelButton = true)
        {
            CaptionLabel.text = LocalizationManager.GetTermTranslation(caption, true);
            DescriptionLabel.text = LocalizationManager.GetTermTranslation(description, true);
            SetConfirmTerm(confirm);
            CancelButton.gameObject.SetActive(enableCancelButton);
        }

        // PORTED_RVA: 0x4f1f264
        private void SetConfirmTerm(string term)
        {
            Localize localize = ConfirmLabel.GetComponent<Localize>();
            if (localize != null)
            {
                localize.SetTerm(term);
            }
            else
            {
                ConfirmLabel.text = LocalizationManager.GetTermTranslation(term, true);
            }
        }

        // PORTED_RVA: 0x4f1f3a4
        public void Setup(string contentId)
        {
            ContentView contentView = _manager.References.ContentViews[contentId];
            Setup(
                contentView.Name,
                contentView.Description,
                contentView.ParamsNode.GetString("button_label", string.Empty),
                contentView.ParamsNode.GetBool("enable_cancel_button", true));
            _awaiter = new Awaiter<(bool, object)>();
        }

        // PORTED_RVA: 0x4f1f4fc
        public void SetupByText(string caption, string description, string confirm, bool enableCancelButton = true)
        {
            CaptionLabel.text = caption;
            DescriptionLabel.text = description;
            ConfirmLabel.text = confirm;
            CancelButton.gameObject.SetActive(enableCancelButton);
        }

        // PORTED_RVA: 0x4f1f580
        private void OnDialogConfirmed(bool confirmed)
        {
            if (confirmed)
            {
                _confirmReward.Award(_manager.Player, _manager.EntityContext.Arguments);
            }
        }

        // PORTED_RVA: 0x4f1f678
        protected override void OnShow()
        {
            ContentSize.enabled = true;
            ContentSize.SetLayoutHorizontal();
            LayoutRebuilder.ForceRebuildLayoutImmediate(LayoutTransform);
            IDictionary<string, object> rewardNode = GetParam("confirm_reward", Consts.EmptyNode);
            string type = rewardNode.GetString("type", string.Empty);
            _confirmReward = FactoryManager.Factory.Build<IReward>(type, rewardNode);
            AddOnConfirm(OnDialogConfirmed);
            base.OnShow();
        }

        // PORTED_RVA: 0x4f1f900
        protected override void OnConfirmButtonClick()
        {
            base.OnConfirmButtonClick();
            _awaiter.Complete((true, Unit.unit));
        }

        // PORTED_RVA: 0x4f1f9d0
        protected override void OnBackgroundButtonClick()
        {
            base.OnBackgroundButtonClick();
            _awaiter.Complete((false, Unit.unit));
        }

        // PORTED_RVA: 0x4f1faa0
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return _awaiter;
        }

        // PORTED_RVA: 0x4f1eb54
        protected override void OnDispose()
        {
            base.OnDispose();
            _awaiter.Complete((false, Unit.unit));
        }

        // PORTED_RVA: 0x4f1f0b8
        public YesNoDialog()
        {
        }
    }
}
