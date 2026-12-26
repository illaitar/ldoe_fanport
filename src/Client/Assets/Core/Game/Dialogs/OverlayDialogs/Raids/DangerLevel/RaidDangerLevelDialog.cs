// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Raids.DangerLevel.RaidDangerLevelDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Content;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Framework.Legacy.Ecs.Resource;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Raids.DangerLevel
{
    public class RaidDangerLevelDialog : YesNowNotifyDialog
    {
        [Space]
        public RectTransform LayoutTransform;
        public ContentSizeFitter ContentSize;
        [Space]
        public CustomText SkipAmountLabel;
        public CustomText ResourceAmountLabel;
        public CustomText TimeLabel;
        [Space]
        public List<Image> DangerLevels;
        [Space]
        public Color ActiveColor;
        public Color InactiveColor;
        private IResource _skipResource;
        private ISyncPriceAction _skipAction;
        private IServerCommandModel _commandModel;

        // PORTED_RVA: 0x4f74854
        protected override void OnInit()
        {
            base.OnInit();
            _commandModel = _manager.Player.ServerCommandModel;
            Attach();
            UpdateConfirmButton();
        }

        // PORTED_RVA: 0x4f74b00
        protected override void OnShow()
        {
            base.OnShow();
            ContentView contentView = _manager.References.ContentViews["raid_danger_level"];
            string resourceId = contentView.ParamsNode.GetString("resource_id", string.Empty);
            string actionId = contentView.ParamsNode.GetString("action_id", string.Empty);
            string skipPriceAmountId = contentView.ParamsNode.GetString("skip_price_amount_id", string.Empty);
            _skipAction = _manager.References.SyncActions[actionId];
            var resource = _manager.Player.Resources[resourceId];
            for (int i = 0; i < DangerLevels.Count; i++)
            {
                DangerLevels[i].SetPreparedColor(resource.GetAmount() > i ? ActiveColor : InactiveColor);
            }

            IAmount skipPriceAmount = _manager.References.Amounts[skipPriceAmountId].Amount;
            SkipAmountLabel.text = skipPriceAmount.Generate(_manager.Player).ToString();
            _skipResource = _manager.Player.Context.SyncModels.UserModel.Resources["coins"];
            _skipResource.AmountChanged += OnSkipResourceAmountChanged;
            ResourceAmountLabel.text = _skipResource.Amount.ToString();
            UpdateLayout();
        }

        // PORTED_RVA: 0x4f7535c
        public void SetTime(double seconds)
        {
            TimeLabel.SetText(TextHelper.ParsTimeFull(seconds));
        }

        // PORTED_RVA: 0x4f753dc
        protected override void OnHide()
        {
            if (_skipResource != null)
            {
                _skipResource.AmountChanged -= OnSkipResourceAmountChanged;
            }
        }

        // PORTED_RVA: 0x4f752d0
        private void UpdateLayout()
        {
            ContentSize.enabled = true;
            ContentSize.SetLayoutVertical();
            LayoutRebuilder.ForceRebuildLayoutImmediate(LayoutTransform);
        }

        // PORTED_RVA: 0x4f754d8
        private void OnSkipResourceAmountChanged(IResource resource, long oldValue, long newValue)
        {
            ResourceAmountLabel.text = newValue.ToString();
        }

        // PORTED_RVA: 0x4f75518
        protected override void OnConfirmButtonClick()
        {
            if (_skipAction.Check(_manager.Player))
            {
                _skipAction.Make("raid_danger_level", _manager.Player);
                base.OnConfirmButtonClick();
            }
            else if (!_skipAction.CheckPrice(_manager.Player))
            {
                _manager.SoundManager.PlaySound("sounds_interface_main_click");
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog(
                    "shop",
                    new Dictionary<string, object> { { "category", "money" } });
                Hide();
            }
        }

        // PORTED_RVA: 0x4f7584c
        public void CloseDialog()
        {
            Hide();
        }

        // PORTED_RVA: 0x4f748a0
        private void Attach()
        {
            _commandModel.OnActionAdded += OnActionAdded;
            _commandModel.OnActionClear += OnActionClear;
        }

        // PORTED_RVA: 0x4f7585c
        private void Detach()
        {
            _commandModel.OnActionAdded -= OnActionAdded;
            _commandModel.OnActionClear -= OnActionClear;
        }

        // PORTED_RVA: 0x4f75a04
        private void OnActionAdded(IClientCommand command)
        {
            UpdateConfirmButton();
        }

        // PORTED_RVA: 0x4f75a08
        private void OnActionClear()
        {
            UpdateConfirmButton();
        }

        // PORTED_RVA: 0x4f74a44
        private void UpdateConfirmButton()
        {
            ConfirmButton.interactable = _commandModel.IsEmpty;
        }

        // PORTED_RVA: 0x4f75a0c
        public override void Dispose()
        {
            Detach();
            if (_skipResource != null)
            {
                _skipResource.AmountChanged -= OnSkipResourceAmountChanged;
            }

            base.Dispose();
        }

        // PORTED_RVA: 0x4f75b10
        public RaidDangerLevelDialog()
        {
        }
    }
}
