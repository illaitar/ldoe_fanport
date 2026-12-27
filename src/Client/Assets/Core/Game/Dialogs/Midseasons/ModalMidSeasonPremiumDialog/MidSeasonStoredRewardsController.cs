// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.ModalMidSeasonPremiumDialog.MidSeasonStoredRewardsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Dialogs.Midseasons.CellsControllers;
using Assets.Core.Game.Dialogs.Midseasons.ModalMidSeasonPremiumDialog.Containers;
using Assets.Core.Game.Dialogs.Midseasons.ModalMidSeasonPremiumDialog.Logics;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Midseasons.ModalMidSeasonPremiumDialog
{
    public class MidSeasonStoredRewardsController : ControllerBase
    {
        [SerializeField]
        private MidSeasonStoredRewardsContainer _container;
        private int _storedRewardsCount;

        // PORTED_RVA: 0x4fc2f18
        public void Init(GameManager manager, MidSeasonPremiumDialogDescription description)
        {
            CalcData(manager, description);
            InitCurrencies(manager, description);
            InitRewards(manager, description);
            InitScroll();
            AddListeners();
        }

        // PORTED_RVA: 0x4fc2f68
        private void CalcData(GameManager manager, MidSeasonPremiumDialogDescription description)
        {
            int occupied = manager.Player.PlayerInventories.Get(description.PlayerInventoryForStorageRewardsId).OccupiedCellsCount();
            _storedRewardsCount = Mathf.Clamp(occupied, 0, _container.StoredRewards.Count);
        }

        // PORTED_RVA: 0x4fc3080
        private void InitCurrencies(GameManager manager, MidSeasonPremiumDialogDescription description)
        {
            int index = 0;
            foreach (string currencyId in description.StoredCurrenciesIds)
            {
                if (index >= _container.StoredCurrencies.Count)
                {
                    break;
                }

                IResource currency = manager.Player.Resources[currencyId];
                _container.StoredCurrencies[index].Init(manager, string.Empty, currency);
                index++;
            }

            while (index < _container.StoredCurrencies.Count)
            {
                _container.StoredCurrencies[index].Init(manager, string.Empty, Array.Empty<object>());
                index++;
            }
        }

        // PORTED_RVA: 0x4fc3498
        private void InitRewards(GameManager manager, MidSeasonPremiumDialogDescription description)
        {
            int index = 0;
            foreach (IInventoryStack stack in manager.Player.PlayerInventories.Get(description.PlayerInventoryForStorageRewardsId).Stacks)
            {
                if (index >= _container.StoredRewards.Count)
                {
                    break;
                }

                _container.StoredRewards[index].Init(manager, string.Empty, stack, manager.References.WeaponModulesTooltipRarityViewDescription);
                index++;
            }

            while (index < _container.StoredRewards.Count)
            {
                _container.StoredRewards[index].Init(manager, string.Empty, Array.Empty<object>());
                index++;
            }
        }

        // PORTED_RVA: 0x4fc3a68
        private void InitScroll()
        {
            bool showScroll = _storedRewardsCount >= _container.MinCountRewardsForScroll;
            _container.LeftButtonGO.SetSafeActive(showScroll);
            _container.RightButtonGO.SetSafeActive(showScroll);
            _container.ScrollRect.enabled = showScroll;
        }

        // PORTED_RVA: 0x4fc3ae0
        private void AddListeners()
        {
            _container.LeftButton.onClick.AddListener(MoveScrollToLeft);
            _container.RightButton.onClick.AddListener(MoveScrollToRight);
        }

        // PORTED_RVA: 0x4fc3bd8
        private void MoveScrollToLeft()
        {
            float step = _container.CountItemsInOneScroll * (1f / _storedRewardsCount);
            float currentPos = _container.ScrollRect.horizontalNormalizedPosition;
            _container.ScrollAnimation.Duration = currentPos - step >= 0f
                ? _container.ScrollDuration
                : (currentPos / step) * _container.ScrollDuration;
            _container.ScrollAnimation.Stop();
            _container.ScrollAnimation.From = _container.ScrollRect.horizontalNormalizedPosition;
            _container.ScrollAnimation.To = _container.ScrollAnimation.From - step;
            _container.ScrollAnimation.Play();
        }

        // PORTED_RVA: 0x4fc3ce4
        private void MoveScrollToRight()
        {
            float step = _container.CountItemsInOneScroll * (1f / _storedRewardsCount);
            float currentPos = _container.ScrollRect.horizontalNormalizedPosition;
            _container.ScrollAnimation.Duration = currentPos + step <= 1f
                ? _container.ScrollDuration
                : ((1f - currentPos) / step) * _container.ScrollDuration;
            _container.ScrollAnimation.Stop();
            _container.ScrollAnimation.From = _container.ScrollRect.horizontalNormalizedPosition;
            _container.ScrollAnimation.To = _container.ScrollAnimation.From + step;
            _container.ScrollAnimation.Play();
        }

        // PORTED_RVA: 0x4fc3df8
        private void RemoveListeners()
        {
            _container.LeftButton.onClick.RemoveListener(MoveScrollToLeft);
            _container.RightButton.onClick.RemoveListener(MoveScrollToRight);
        }

        // PORTED_RVA: 0x4fc3ef0
        public override void Dispose()
        {
            RemoveListeners();
            _container.ScrollAnimation.Stop();
            foreach (SimpleCellRewardController currency in _container.StoredCurrencies)
            {
                currency.Dispose();
            }

            foreach (SimpleCellRewardController reward in _container.StoredRewards)
            {
                reward.Dispose();
            }
        }

        // PORTED_RVA: 0x4fc4118
        public MidSeasonStoredRewardsController()
        {
        }
    }
}
