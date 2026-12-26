// PORTED_CLASS: Assets.Core.Game.Dialogs.SkipButtonsHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Builder.Workbench;
using Extensions;
using Framework.Legacy.Core.AsyncBuilder;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public sealed class SkipButtonsHandler
    {
        private readonly GameManager _manager;
        private readonly IServerCommandModel _commandModel;
        private readonly IWorkbench _workbench;
        private readonly string _buildingId;
        private readonly string _locationId;
        private readonly Action _actionOnCloseShop;
        private readonly GameObject _skipButtonGo;
        private readonly Button _skipButton;
        private readonly AdsButtonController _adsButtonController;

        // PORTED_RVA: 0x4d35cd0
        public SkipButtonsHandler(GameManager manager, IServerCommandModel commandModel, IWorkbench workbench, string buildingId, string locationId, GameObject skipButtonGo = null, Button skipButton = null, AdsButtonContainer adsButtonContainer = null, Action actionOnCloseShop = null)
        {
            _manager = manager;
            _commandModel = commandModel;
            _workbench = workbench;
            _buildingId = buildingId;
            _locationId = locationId;
            _actionOnCloseShop = actionOnCloseShop;
            if (skipButtonGo != null && skipButton != null)
            {
                _skipButtonGo = skipButtonGo;
                _skipButton = skipButton;
                _skipButton.onClick.AddListener(OnSkipClick);
            }
            if (adsButtonContainer != null)
            {
                _adsButtonController = new AdsButtonController(_manager, adsButtonContainer, "skip_workbenches");
                _adsButtonController.Activate();
                _adsButtonController.Clicked += OnSkipByAdsButtonClick;
            }
        }

        // PORTED_RVA: 0x4d35f8c
        public async IAwaiter<WorkbenchSkipAvailabilityData> UpdateAsync()
        {
            WorkbenchSkipAvailabilityData skipData = await _workbench.CheckSkip();
            bool flag = IsSkipButtonInteractable(skipData);
            if (_skipButtonGo != null && _skipButton != null)
            {
                _skipButtonGo.SetSafeActive(_workbench.Working && _workbench.Description.SkipByCoinsPossibility);
                _skipButton.interactable = skipData.CanFinishRecipe && flag;
            }
            if (_adsButtonController != null)
            {
                _adsButtonController.SetVisibility(_workbench.Working && _workbench.Description.SkipByAdsPossibility);
                _adsButtonController.SetInteractable(skipData.SkipByAdsAvailable && skipData.CanFinishRecipe && !skipData.FreeSkipAvailable && flag);
            }
            return skipData;
        }

        // PORTED_RVA: 0x4d36054
        private bool IsSkipButtonInteractable(WorkbenchSkipAvailabilityData skipData)
        {
            return _commandModel.IsEmpty
                && _workbench.Working
                && _workbench.IsEnabled
                && !_workbench.IsSkipping
                && (skipData.FreeSkipAvailable || _workbench.SkipPriceAmount() > 0)
                && _workbench.Progress <= _workbench.GetRecipeTime();
        }

        // PORTED_RVA: 0x4d362ac
        private async void OnSkipClick()
        {
            if (!_commandModel.IsEmpty)
            {
                return;
            }

            if (_workbench.GetFreeSkipsCount() > 0)
            {
                _workbench.SkipForFree();
                SendSkipAnalytics(0);
                return;
            }

            WorkbenchSkipAvailabilityData workbenchSkipAvailabilityData = await _workbench.CheckSkip();
            if (!workbenchSkipAvailabilityData.PaidSkipAvailable.Item1)
            {
                var dictionary = new Dictionary<string, object>();
                dictionary.Add("category", "money");
                if (_actionOnCloseShop != null)
                {
                    dictionary.Add("action", _actionOnCloseShop);
                }
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", dictionary);
                return;
            }

            if (!workbenchSkipAvailabilityData.PaidSkipAvailable.Item2)
            {
                return;
            }

            int num = _workbench.SkipPriceAmount();
            SendSkipAnalytics(num);
            if (num != 0)
            {
                int subIndex = _workbench is MultiCatHouseWorkbench multiCatHouseWorkbench ? multiCatHouseWorkbench.WorkbenchIndex : -1;
                var command = new SkipWorkbenchCommand("skip_workbench", _workbench, _manager.Player, num, _locationId, _buildingId, subIndex);
                _commandModel.AddAction(command);
            }
            else if (_workbench.CheckAward())
            {
                await _workbench.Skip();
            }
        }

        // PORTED_RVA: 0x4d36354
        private async void OnSkipByAdsButtonClick()
        {
            if ((await _workbench.CheckSkip()).SkipByAdsAvailable)
            {
                _workbench.SkipByAds();
            }
        }

        // PORTED_RVA: 0x4d363fc
        private void SendSkipAnalytics(int skipPriceAmount)
        {
            var analyticsManager = _manager.AnalyticsManager;
            string analyticsCategory = _workbench.Description.AnalyticsCategory;
            string analyticsSkipAction = _workbench.Description.AnalyticsSkipAction;
            string id = _workbench.Description.Id;
            analyticsManager.CustomTrack(true, true, analyticsCategory, analyticsSkipAction, id, skipPriceAmount, "");
        }

        // PORTED_RVA: 0x4d36700
        public void Dispose()
        {
            if (_skipButton != null)
            {
                _skipButton.onClick.RemoveListener(OnSkipClick);
            }
            if (_adsButtonController != null)
            {
                _adsButtonController.Clicked -= OnSkipByAdsButtonClick;
                _adsButtonController.Deactivate();
            }
        }
    }
}
