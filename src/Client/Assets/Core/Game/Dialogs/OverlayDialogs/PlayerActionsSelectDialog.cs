// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.PlayerActionsSelectDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Models.Resources;
using Assets.Core.Sync.Controllers.Ui;
using Assets.Core.Sync.Controllers.Ui.Chat.Lines.Actions;
using Assets.Scripts.Views.UI;
using Framework.Legacy.Core.Awaiter;
using LdoeClient.Models.Chat.MessageValue.TagValues;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class PlayerActionsSelectDialog : ModalDialogController
    {
        [Header("---PlayerActionsSelectDialog---")]
        [SerializeField]
        private CustomText _header;
        [SerializeField]
        private UiGroupSelectView _radioGroupView;
        [SerializeField]
        private Button _cancelButton;
        private UiSelectTabsController _uiRadioGroupController;
        private Action _dialogClose;
        private IResource _health;
        private TagValue _tagValue;
        private InputModel _inputContext;

        // PORTED_RVA: 0x4f16070
        // PORTED_RVA: 0x4f16120
        public event Action<string, TagValue> Selected;

        // PORTED_RVA: 0x4f161d0
        protected override void OnInit()
        {
            _health = _manager.Player.Resources["health"];
            _uiRadioGroupController = new UiSelectTabsController(_manager.SoundManager, _radioGroupView);
            _cancelButton.onClick.AddListener(CallBackgroundButtonClick);
            _inputContext = _manager.InputController.InputModel;
        }

        // PORTED_RVA: 0x4f1639c
        protected override void OnConfirmButtonClick()
        {
            Selected?.Invoke(_uiRadioGroupController.CurrentActive, _tagValue);
            base.OnConfirmButtonClick();
        }

        // PORTED_RVA: 0x4f163f4
        public void Show(TagValue tagValue, List<IChatAction> actions)
        {
            _tagValue = tagValue;
            _header.text = TextHelper.NoParseBattleTag(tagValue.Name, tagValue.Index, "#8f9191");
            SetActiveItems(actions);
            _uiRadioGroupController.Activate();
            SetEnableItems(actions);
            _uiRadioGroupController.SelectFirstAllowable();
            Show();
        }

        // PORTED_RVA: 0x4f164fc
        private void SetActiveItems(List<IChatAction> actions)
        {
            foreach (IChatAction action in actions)
            {
                _uiRadioGroupController.SetActiveItem(action.Id, action.Active);
            }
        }

        // PORTED_RVA: 0x4f1673c
        private void SetEnableItems(List<IChatAction> actions)
        {
            foreach (IChatAction action in actions)
            {
                _uiRadioGroupController.SetEnableItem(action.Id, action.Enable);
            }
        }

        // PORTED_RVA: 0x4f1697c
        protected override void OnShow()
        {
            _inputContext.SetDisableBattleInput(true);
            _health.AmountChanged += OnHealthChanged;
        }

        // PORTED_RVA: 0x4f16a80
        protected override void OnHide()
        {
            _inputContext.SetDisableBattleInput(false);
            _health.AmountChanged -= OnHealthChanged;
            _uiRadioGroupController.Deactivate();
            _dialogClose?.Invoke();
        }

        // PORTED_RVA: 0x4f16bb4
        private void OnHealthChanged(IResource resource, double oldvalue, double newvalue)
        {
            if (newvalue <= 0d && IsShow)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4f16bd0
        protected override void OnNativeReturn()
        {
            if (IsShow)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4f16bd8
        public void SetEndAction(Action dialogClose)
        {
            _dialogClose = dialogClose;
        }

        // PORTED_RVA: 0x4f16be0
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f16c74
        public PlayerActionsSelectDialog()
        {
        }
    }
}
