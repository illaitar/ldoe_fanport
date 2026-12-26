// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioChooseDifficultyDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Models.Arguments;
using Client.UI.Common.Scroll;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.Radio
{
    public sealed class RadioChooseDifficultyDialog : ModalDialogController
    {
        private const int ChooseStateOff = 0;
        private const int ChooseStateNotChosen = 1;
        private const int ChooseStateChosen = 2;
        private const int LockVisibleState = 0;
        private const int LockHiddenState = 1;
        private const int FrameNotSelectedState = 0;
        private const int FrameSelectedState = 1;

        [SerializeField]
        private RadioChooseDifficultyDialogContainer _container;
        private RadioDefenceModel _model;
        private Arguments _arguments;
        private int _previewLevel;
        private Coroutine _scrollRoutine;

        // PORTED_RVA: 0x4ec9620
        public void Setup(RadioDefenceModel model, Arguments arguments)
        {
            _model = model;
            _arguments = arguments;
            _previewLevel = model.SelectedLevel;
        }

        // PORTED_RVA: 0x4ec9668
        protected override void OnShow()
        {
            base.OnShow();
            IsFastClose = true;
            AttachPanels();
            Refresh();
            ScheduleScrollToPreview();
        }

        // PORTED_RVA: 0x4ec9a20
        protected override void OnHide()
        {
            base.OnHide();
            StopScrollRoutine();
            DetachPanels();
        }

        // PORTED_RVA: 0x4ec9980
        private void ScheduleScrollToPreview()
        {
            StopScrollRoutine();
            _scrollRoutine = this.WaitForFrames(1, ScrollToPreview);
        }

        // PORTED_RVA: 0x4ec9a44
        private void StopScrollRoutine()
        {
            if (_scrollRoutine != null)
            {
                StopCoroutine(_scrollRoutine);
                _scrollRoutine = null;
            }
        }

        // PORTED_RVA: 0x4ec9be0
        private void ScrollToPreview()
        {
            _scrollRoutine = null;
            if (_container.DifficultyScroll != null && _container.ScrollAnimation != null && _previewLevel >= 0 && _previewLevel < _container.Panels.Count)
            {
                if (_container.Panels[_previewLevel].transform is RectTransform panelRect)
                {
                    LayoutRebuilder.ForceRebuildLayoutImmediate(_container.DifficultyScroll.content);
                    float targetPosition = GetPanelScrollPosition(_container.DifficultyScroll, panelRect);
                    _container.DifficultyScroll.AnimateHorizontalToPosition(targetPosition, _container.ScrollAnimation);
                }
            }
        }

        // PORTED_RVA: 0x4ec9d7c
        private static float GetPanelScrollPosition(ScrollRect scroll, RectTransform panel)
        {
            float viewportWidth = scroll.viewport.rect.width;
            float maxOffset = Mathf.Max(0f, scroll.content.rect.width - viewportWidth);
            float centerX = panel.anchoredPosition.x + (0.5f - panel.pivot.x) * panel.rect.width;
            float offset = Mathf.Clamp(centerX - viewportWidth * 0.5f, 0f, maxOffset);
            return -offset;
        }

        // PORTED_RVA: 0x4ec9e7c
        protected override void OnConfirmButtonClick()
        {
            if (_model != null)
            {
                if (!_model.IsUnlocked(_previewLevel))
                {
                    return;
                }

                _model.TrySelect(_previewLevel);
            }

            base.OnConfirmButtonClick();
        }

        // PORTED_RVA: 0x4ec9fec
        protected override void OnBackgroundButtonClick()
        {
            base.OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4eca00c
        protected override void OnNativeReturn()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4eca01c
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4ec969c
        private void AttachPanels()
        {
            DetachPanels();
            for (int i = 0; i < _container.Panels.Count; i++)
            {
                int level = i;
                _container.Panels[i].SelectButton.onClick.AddListener(delegate
                {
                    OnPanelClicked(level);
                });
            }
        }

        // PORTED_RVA: 0x4ec9a88
        private void DetachPanels()
        {
            for (int i = 0; i < _container.Panels.Count; i++)
            {
                _container.Panels[i].SelectButton.onClick.RemoveAllListeners();
            }
        }

        // PORTED_RVA: 0x4eca0b8
        private void OnPanelClicked(int level)
        {
            if (_model == null || _previewLevel == level)
            {
                return;
            }

            _previewLevel = level;
            PlayClickSound();
            Refresh();
        }

        // PORTED_RVA: 0x4ec97f8
        private void Refresh()
        {
            if (_model == null)
            {
                return;
            }

            var difficulties = _model.ViewDescription.Difficulties;
            int basePower = _model.BasePower;
            for (int i = 0; i < _container.Panels.Count; i++)
            {
                RadioDifficultyPanelContainer panel = _container.Panels[i];
                if (i < difficulties.Count)
                {
                    panel.Root.SetSafeActive(true);
                    DrawPanel(panel, i, basePower);
                }
                else
                {
                    panel.Root.SetSafeActive(false);
                }
            }

            RefreshBottomPanel();
        }

        // PORTED_RVA: 0x4eca144
        private void DrawPanel(RadioDifficultyPanelContainer panel, int level, int basePower)
        {
            RadioDifficultyLevelDrawer.Draw(panel.Level, _model, level, basePower);
            panel.FrameSelect.State = _previewLevel == level ? FrameSelectedState : FrameNotSelectedState;
            RadioDefenceRewards.Draw(_manager, panel.UnlockItemRewardGroup, panel.UnlockItemRewardCells, _model.GetFirstVictoryLoot(level), _arguments, _model.IsCompleted(level));
            RadioDefenceRewards.Draw(_manager, panel.InboxItemRewardGroup, panel.InboxItemRewardCells, _model.GetVictoryLoot(level), _arguments);
        }

        // PORTED_RVA: 0x4eca230
        private void RefreshBottomPanel()
        {
            bool unlocked = _model.IsUnlocked(_previewLevel);
            _container.LockContainer.State = unlocked ? LockHiddenState : LockVisibleState;
            _container.ChooseState.State = !unlocked
                ? ChooseStateOff
                : (_previewLevel == _model.SelectedLevel ? ChooseStateChosen : ChooseStateNotChosen);
        }

        // PORTED_RVA: 0x4eca810
        public RadioChooseDifficultyDialog()
        {
        }
    }
}
