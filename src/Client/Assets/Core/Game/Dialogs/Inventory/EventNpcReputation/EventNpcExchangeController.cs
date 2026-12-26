// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EventNpcReputation.EventNpcExchangeController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.EventNpcReputation
{
    public class EventNpcExchangeController : ControllerBase
    {
        public EventNpcExchangeContainer Container;
        private GameManager _manager;
        private IExperienceResource _experience;
        private Player _player;
        private EventNpcReputationViewDescription _viewDescription;

        // PORTED_RVA: 0x50dbe04
        // PORTED_RVA: 0x50dbea0
        public event Action CloseDialog;

        // PORTED_RVA: 0x50dbf3c
        public void Init(GameManager manager, InventoryUiController inventoryUiController, EventNpcReputationViewDescription viewDescription)
        {
            if (InitedController)
            {
                return;
            }
            _manager = manager;
            _viewDescription = viewDescription;
            _player = _manager.Player;
            _experience = _player.Resources.Get<IExperienceResource>(_viewDescription.ResourceId);
            UpdateExperienceAmount();
            Container.StackDropController.Init(manager, inventoryUiController, _viewDescription.PricesStacksId);
            Container.SetTitleLabel(_viewDescription.TitleLabelTerm);
            for (int i = 0; i < Container.Hints.Length; i++)
            {
                Container.Hints[i].text = _viewDescription.Hints[i];
            }
            InitLimits();
            UpdateLevelLabel();
            AnimateProgress(
                true,
                _experience.ExperienceAmount,
                _experience.ExperienceAmount,
                Container.AnimatedBar.Progress.fillAmount,
                Container.Counter.CurrentValue);
            Attach();
            CallInited();
        }

        // PORTED_RVA: 0x50dc660
        private void UpdateLevelLabel()
        {
            Container.LevelLabel.text = string.Format(
                LocalizationManager.GetTermTranslation(_viewDescription.LevelLabelTerm),
                _experience.RecountedLevelIndex + 1);
        }

        // PORTED_RVA: 0x50dc2c8
        private void UpdateExperienceAmount()
        {
            Container.Counter.StringFormat = "{0:0}/" + GetCurrentMaximumExperience();
        }

        // PORTED_RVA: 0x50dcc1c
        private float GetCurrentMaximumExperience()
        {
            int levelIndex = _experience.RecountedLevelIndex;
            int minExp = _experience.GetExperienceAmount(levelIndex - 1);
            int maxExp = _experience.GetExperienceAmount(levelIndex);
            return maxExp - minExp;
        }

        // PORTED_RVA: 0x50dcdb0
        private float GetMaximumExperienceByLevelIndex(int currentLevelIndex)
        {
            int minExp = _experience.GetExperienceAmount(currentLevelIndex - 1);
            int maxExp = _experience.GetExperienceAmount(currentLevelIndex);
            return maxExp - minExp;
        }

        // PORTED_RVA: 0x50dcee0
        private float GetCurrentExperienceAmount()
        {
            int levelIndex = _experience.RecountedLevelIndex;
            int minExp = _experience.GetExperienceAmount(levelIndex - 1);
            double amount = _experience.GetAmount();
            int maxExp = _experience.GetExperienceAmount(levelIndex);
            return Mathf.Clamp((int)(amount - minExp), 0, maxExp - minExp);
        }

        // PORTED_RVA: 0x50dc364
        private void InitLimits()
        {
            int index = 0;
            foreach (EventNpcReputationExchangeCellViewDescription price in _viewDescription.Prices)
            {
                Container.ExchangeCells[index].Init(_manager, price);
                index++;
            }
        }

        // PORTED_RVA: 0x50dc7b8
        private void AnimateProgress(bool immediately, double oldValue, double newValue, float animateBarFrom, float counterFrom)
        {
            float currentExp = GetCurrentExperienceAmount();
            float currentMaxExp = GetCurrentMaximumExperience();
            int oldLevel = _experience.GetLevelIndex(oldValue);
            int newLevel = _experience.GetLevelIndex(newValue);
            Container.AnimatedBar.Stop();
            Container.AnimatedBar.From = animateBarFrom;
            Container.AnimatedBar.To = oldLevel < newLevel ? 1f : currentExp / currentMaxExp;
            Container.AnimatedBar.Play(immediately);
            Container.Counter.Stop();
            Container.Counter.From = counterFrom;
            if (oldLevel < newLevel)
            {
                Container.Counter.To = GetMaximumExperienceByLevelIndex(_experience.GetLevelIndex(oldValue));
                Container.Counter.AddOnFinish(OnAnimated);
            }
            else
            {
                Container.Counter.To = GetCurrentExperienceAmount();
            }
            Container.Counter.Play(immediately);
        }

        // PORTED_RVA: 0x50dd114
        private void OnAnimated(TweenAnimation obj)
        {
            UpdateExperienceAmount();
            UpdateLevelLabel();
            AnimateProgress(false, _experience.ExperienceAmount, _experience.ExperienceAmount, 0f, 0f);
        }

        // PORTED_RVA: 0x50dd254
        private void OnDropStack(IInventoryCell cell)
        {
            string limitId = string.Empty;
            foreach (EventNpcReputationExchangeCellViewDescription price in _viewDescription.Prices)
            {
                if (price.StackId == cell.Stack.Id)
                {
                    if (!price.IsDropable)
                    {
                        return;
                    }
                    limitId = price.LimitId;
                    break;
                }
            }
            LimitedResource limit = _manager.LocationsManager.Current.LocationModel.Resources.Get<LimitedResource>(limitId);
            double currentLimit = limit.GetAmount();
            int available = (int)(limit.Maximum - currentLimit);
            if (available < 1)
            {
                return;
            }
            int oldAmount = cell.Stack.GetAmount();
            _manager.References.StackToResourceExchanges[_viewDescription.ConverterGroupId][cell.Stack.GetDescription().Id].Make(_player, cell, available);
            int newAmount = cell.IsEmpty() ? 0 : cell.Stack.GetAmount();
            limit.SetAmount(currentLimit + (oldAmount - newAmount));
        }

        // PORTED_RVA: 0x50dcac4
        private void Attach()
        {
            _experience.OnExperienceAmountChanged += ExperienceOnAmountChanged;
            Container.StackDropController.OnDropStack += OnDropStack;
        }

        // PORTED_RVA: 0x50ddb70
        private void ExperienceOnAmountChanged(double oldvalue, double newvalue, double overdraft)
        {
            AnimateProgress(
                false,
                oldvalue,
                newvalue,
                Container.AnimatedBar.Progress.fillAmount,
                Container.Counter.CurrentValue);
        }

        // PORTED_RVA: 0x50ddbac
        private void Detach()
        {
            _experience.OnExperienceAmountChanged -= ExperienceOnAmountChanged;
            Container.StackDropController.OnDropStack -= OnDropStack;
        }

        // PORTED_RVA: 0x50ddd04
        private void DisposeLimits()
        {
            for (int i = 0; i < Container.ExchangeCells.Length; i++)
            {
                Container.ExchangeCells[i].Dispose();
            }
        }

        // PORTED_RVA: 0x50ddd70
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            Detach();
            Container.Counter.Stop();
            Container.AnimatedBar.Stop();
            DisposeLimits();
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x50dddf8
        public EventNpcExchangeController()
        {
        }
    }
}
