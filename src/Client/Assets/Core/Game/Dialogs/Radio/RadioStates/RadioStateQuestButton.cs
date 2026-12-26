// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioStates.RadioStateQuestButton
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountContainer;
using Extensions;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Radio.RadioStates
{
    public class RadioStateQuestButton
    {
        private readonly GameManager _manager;
        private readonly Arguments _arguments;
        private readonly RadioDialogQuestContainer _questContainer;
        private readonly RadioStateViewDescription _viewDescription;
        private readonly Action _clickCallback;
        private readonly IAmount _timerAmount;
        private bool _isInitialized;

        // PORTED_RVA: 0x4ed4de4
        public RadioStateQuestButton(string signalId, RectTransform rootTransform, GameManager manager, Arguments arguments, RadioStateViewDescription viewDescription, Action clickCallback)
        {
            _manager = manager;
            _arguments = arguments;
            _viewDescription = viewDescription;
            _clickCallback = clickCallback;
            GameObject prefab = LoadPrefab(manager, _viewDescription.QuestButtonPrefab);
            _questContainer = UnityEngine.Object.Instantiate(prefab, rootTransform).GetComponent<RadioDialogQuestContainer>();
            _questContainer.SetSignalUIId(signalId);
            _viewDescription = viewDescription;
            _clickCallback = clickCallback;
            _timerAmount = ResolveTimerAmount();
        }

        // PORTED_RVA: 0x4ed4fc4
        public void SetVisible(bool isVisible)
        {
            if (isVisible)
            {
                Show();
            }
            else
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4ed5060
        public void SetSelection(bool isSelected)
        {
            _questContainer.Selection.ApplyStateToTarget(isSelected ? 1 : 0);
        }

        // PORTED_RVA: 0x4ed4fa0
        public void Tick()
        {
            if (_timerAmount != null && _isInitialized)
            {
                RenderTimer();
            }
        }

        // PORTED_RVA: 0x4ed5938
        private void Show()
        {
            _questContainer.Root.SetSafeActive(true);
            if (!_isInitialized)
            {
                Init();
            }
        }

        // PORTED_RVA: 0x4ed598c
        private void Hide()
        {
            _questContainer.Root.SetSafeActive(false);
            if (_isInitialized)
            {
                Dispose();
            }
        }

        // PORTED_RVA: 0x4ed5b58
        private void Init()
        {
            _isInitialized = true;
            _questContainer.Button.onClick.AddListener(OnQuestButtonClicked);
            _questContainer.Caption.text = LocalizationManager.GetTermTranslation(_viewDescription.QuestButtonCaption, true);
            if (_questContainer.Description != null && !string.IsNullOrEmpty(_viewDescription.QuestButtonDescription))
            {
                _questContainer.Description.SetTerm(_viewDescription.QuestButtonDescription);
            }

            if (_questContainer.TimerGroup != null)
            {
                _questContainer.TimerGroup.SetSafeActive(_timerAmount != null);
            }

            RenderTimer();
        }

        // PORTED_RVA: 0x4ed59d0
        private void RenderTimer()
        {
            if (_timerAmount != null && _questContainer.TimeText != null)
            {
                _questContainer.TimeText.text = TextHelper.ParsTime(_timerAmount.Generate(_manager.Player, _arguments));
            }
        }

        // PORTED_RVA: 0x4ed57cc
        private IAmount ResolveTimerAmount()
        {
            string id = _viewDescription.QuestButtonTimerAmountId;
            if (string.IsNullOrEmpty(id) || _questContainer.TimeText == null)
            {
                return null;
            }

            return _manager.References.Amounts.TryGetValue(id, out IAmountContainer container)
                ? container.Amount
                : null;
        }

        // PORTED_RVA: 0x4ed56dc
        private static GameObject LoadPrefab(GameManager manager, string prefabId)
        {
            var loader = manager.LoadManager.GetLoader(LoaderType.Dialogs);
            GameObject go = loader.Get<GameObject>(prefabId);
            if (go != null)
            {
                return go;
            }

            return loader.Get<GameObject>(RadioStateViewDescription.DefaultQuestButtonPrefab);
        }

        // PORTED_RVA: 0x4ed5de0
        private void OnQuestButtonClicked()
        {
            _clickCallback();
        }

        // PORTED_RVA: 0x4ed5d48
        private void Dispose()
        {
            _isInitialized = false;
            _questContainer.Button.onClick.RemoveListener(OnQuestButtonClicked);
        }
    }
}
