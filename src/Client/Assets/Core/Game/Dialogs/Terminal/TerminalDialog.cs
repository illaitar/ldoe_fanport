// PORTED_CLASS: Assets.Core.Game.Dialogs.Terminal.TerminalDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Terminal.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.Actions;
using Assets.Core.Models.CodeLocations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Terminal
{
    public class TerminalDialog : DialogController, ISubmitHandler, IEventSystemHandler, ICancelHandler
    {
        private const int PassLength = 10;
        public TerminalDialogContainer _container;
        private float _cursorBlinkTimer;
        private float _deniedShowTimer;
        private AdsButtonController _adsButtonController;
        private IActionDescription _adsActionDescription;
        private SimpleCancellationToken _adsButtonClickCancellationToken;
        private int _textLength;

        // PORTED_RVA: 0x4dd4f08
        public override string DialogId => "terminal";

        // PORTED_RVA: 0x4dd4f48
        protected override void OnInit()
        {
            foreach (InputButtonController key in _container.InputKeys)
            {
                key.Init();
            }
            _adsButtonController = new AdsButtonController(Manager, _container.AdsButton, "open_bunker_alpha_by_ads");
            _adsButtonController.Activate();
            Manager.References.Actions.TryGetValue("open_bunker_alpha_by_ads", out _adsActionDescription);
            _container.InputText.text = string.Empty;
            _textLength = -1;
            Attach();
        }

        // PORTED_RVA: 0x4dd5230
        private void Attach()
        {
            foreach (InputButtonController key in _container.InputKeys)
            {
                key.OnButtonClick += OnKeyInputClick;
            }
            _container.CloseButton.onClick.AddListener(CloseDialog);
            _container.ConfirmButton.onClick.AddListener(OnConfirmClick);
            _container.KeyBackspaceButton.onClick.AddListener(OnKeyBackspaceClick);
            Manager.ModelView.SecondsRate.OnTick += OnSecondRateTick;
            _adsButtonController.Clicked += OnOpenByAdsButtonClicked;
        }

        // PORTED_RVA: 0x4dd5594
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x4dd55ac
        public void FixedUpdate()
        {
            if (!InitedController)
            {
                return;
            }
            _cursorBlinkTimer += Time.deltaTime;
            if (_cursorBlinkTimer > 1f)
            {
                _cursorBlinkTimer -= 1f;
            }
            _container.InputCursorImage.enabled = _cursorBlinkTimer > 0.5f;
            if (_textLength != _container.InputText.text.Length)
            {
                _textLength = _container.InputText.text.Length;
                float x = _textLength <= 0 ? 0f : _container.InputText.textBounds.extents.x * 2f;
                _container.InputCursorTransform.anchoredPosition = new Vector2(x, _container.InputCursorTransform.anchoredPosition.y);
            }
            _container.DeniedText.enabled = _deniedShowTimer > 0f;
            if (_deniedShowTimer > 0f)
            {
                _deniedShowTimer -= Time.deltaTime;
            }
        }

        // PORTED_RVA: 0x4dd56ec
        private void OnSecondRateTick()
        {
            UpdateAdsButton();
        }

        // PORTED_RVA: 0x4dd56f0
        private void UpdateAdsButton()
        {
            _adsButtonController.SetInteractable(CheckAdsAvailable());
        }

        // PORTED_RVA: 0x4dd5718
        private bool CheckAdsAvailable()
        {
            return _adsActionDescription != null && _adsActionDescription.Check(Player, Manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4dd580c
        private void OnKeyBackspaceClick()
        {
            if (_container.InputText.text.Length > 0)
            {
                _container.InputText.text = _container.InputText.text.Substring(0, Math.Max(0, _container.InputText.text.Length - 1));
                Manager.SoundManager.PlaySound("sounds_interface_key_beep");
            }
        }

        // PORTED_RVA: 0x4dd58a8
        private void OnKeyInputClick(string which)
        {
            if (_container.InputText.text.Length < PassLength)
            {
                _container.InputText.text += which;
                Manager.SoundManager.PlaySound("sounds_interface_key_beep");
            }
        }

        // PORTED_RVA: 0x4dd5948
        private bool CheckTextCode(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if (!char.IsNumber(text[i]))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x4dd59dc
        private List<int> ConvertCode(string text)
        {
            List<int> list = new List<int>();
            for (int i = 0; i < text.Length; i++)
            {
                list.Add((int)char.GetNumericValue(text[i]));
            }
            return list;
        }

        // PORTED_RVA: 0x4dd5b44
        private void OnConfirmClick()
        {
            CodeLocation codeLocation = GetParam<CodeLocation>("code_location");
            foreach (int _ in codeLocation.GetActualCode())
            {
            }
            if (_textLength == codeLocation.Description.CodeLength && CheckTextCode(_container.InputText.text))
            {
                List<int> code = ConvertCode(_container.InputText.text);
                if (!codeLocation.CheckUnlocked() && codeLocation.CheckCode(code))
                {
                    OpenBunker(codeLocation, code);
                    return;
                }
            }
            ClearTerminal();
        }

        // PORTED_RVA: 0x4dd5da0
        private void ClearTerminal()
        {
            _deniedShowTimer = 5f;
            _container.InputText.text = string.Empty;
            Manager.SoundManager.PlaySound("sounds_interface_access_denied");
        }

        // PORTED_RVA: 0x4dd5e30
        private void OpenBunker(CodeLocation codeLocation, List<int> code)
        {
            codeLocation.Enter(code, Player);
            Manager.AnalyticsManager.BunkerAStart();
            OnOpenBunker();
        }

        // PORTED_RVA: 0x4dd5e98
        private void OnOpenByAdsButtonClicked()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (!CheckAdsAvailable())
            {
                return;
            }
            _adsButtonClickCancellationToken = new SimpleCancellationToken();
            InnerAdsButtonClick(Manager, _adsActionDescription, GetParam<CodeLocation>("code_location"), _adsButtonClickCancellationToken);
        }

        // PORTED_RVA: 0x4dd5f98
        private async void InnerAdsButtonClick(GameManager manager, IActionDescription adsAction, CodeLocation codeLocation, SimpleCancellationToken cancellationToken)
        {
            (bool, global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.IRewardResult) result = await adsAction.MakeAsync(manager.Player);
            if (!cancellationToken.IsCancelled && result.Item1)
            {
                OnOpenBunker();
            }
        }

        // PORTED_RVA: 0x4dd608c
        private void OnOpenBunker()
        {
            Manager.SoundManager.PlaySound("sounds_other_access_garanted");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x4dd60f8
        protected override void OnShow()
        {
            _container.Root.SetActive(true);
            UpdateAdsButton();
        }

        // PORTED_RVA: 0x4dd612c
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x4dd6154
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4dd62a8
        private void Detach()
        {
            foreach (InputButtonController key in _container.InputKeys)
            {
                key.OnButtonClick -= OnKeyInputClick;
            }
            _container.CloseButton.onClick.RemoveListener(CloseDialog);
            _container.ConfirmButton.onClick.RemoveListener(OnConfirmClick);
            _container.KeyBackspaceButton.onClick.RemoveListener(OnKeyBackspaceClick);
            Manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
            _adsButtonController.Clicked -= OnOpenByAdsButtonClicked;
        }

        // PORTED_RVA: 0x4dd66a8
        protected override void OnDispose()
        {
            Detach();
            foreach (InputButtonController key in _container.InputKeys)
            {
                key.Dispose();
            }
            _adsButtonClickCancellationToken?.Cancel();
            _adsButtonController.Deactivate();
        }

        // PORTED_RVA: 0x4dd6820
        public void OnSubmit(BaseEventData eventData)
        {
            OnConfirmClick();
        }

        // PORTED_RVA: 0x4dd6830
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4dd6838
        public TerminalDialog()
        {
        }
    }
}
