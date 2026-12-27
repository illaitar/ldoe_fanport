// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.AutoPassingRewardDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.GoToLocation.States.Movements;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Location;
using Assets.Core.Models.RegionalEncounters;
using Assets.Core.Models.Resources;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.GoToLocation
{
    public class AutoPassingRewardDialog : ModalDialogController
    {
        [Space]
        public AutoPassingRewardDialogContainer Container;

        private IInventories _inventories;
        private double _dif;
        private double _difQuest;
        private IDictionary<string, double> _difLocationsCurrency;
        private IReward _inboxReward;
        private IResource _experience;
        private GlobalMapLocationDescription _locationDescription;
        private IServerCommandModel _commandModel;
        private bool _waitPay;
        private double _exp;
        private IClientCommand _lastCommand;
        private IAutoPassingViewModel _modelView;
        private string _rewardCellSound;

        // PORTED_RVA: 0x4ffed40
        protected override void OnInit()
        {
            base.OnInit();
            _inventories = _manager.Player.PlayerInventories.Get(_manager.Player.GlobalMapMovement.GlobalMapDescription.AutoPassingPlayerInventory);
            _commandModel = _manager.Player.ServerCommandModel;
            _rewardCellSound = _manager.References.ContentViews["location_autopassing_dialog"].ParamsNode.GetString("reward_cell_sound", string.Empty);
            Container.PayButton.onClick.AddListener(PayButtonClick);
        }

        // PORTED_RVA: 0x4ffef0c
        public void Setup(GlobalMapLocationDescription locationDescription, LocationAutoPassingModel locationAutoPassingModel)
        {
            _difLocationsCurrency = locationAutoPassingModel.DifLocationsCurrency;
            _difQuest = locationAutoPassingModel.QuestExperience;
            _dif = locationAutoPassingModel.Experience;
            _locationDescription = locationDescription;
            _modelView = new RegionalEncountersAutoPassingViewModel(_manager.Player, _locationDescription.Id);
            _inboxReward = _manager.References.Rewards["auto_passing_to_inbox"].Reward;
            _experience = _manager.Player.Resources["experience"];
            Container.SuppliesAmount.enabled = false;
            Container.EnergyIconGo.SetSafeActive(_modelView.IsEnergyResource);
            Container.OtherResourceIconGo.SetSafeActive(!_modelView.IsEnergyResource);
            InitCells();
            SetExperience();
            SetCurrency();
            UpdatePayButtonLabel();
            EnableUi(false);
            DetachCommandModel();
            AttachCommandModel();
        }

        // PORTED_RVA: 0x4fff2cc
        private void InitCells()
        {
            Dictionary<string, AutoPassingMergedCell> mergedCells = new Dictionary<string, AutoPassingMergedCell>();
            foreach (IInventory inventory in _inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (cell.IsEmpty())
                    {
                        continue;
                    }
                    string id = cell.Stack.Id;
                    if (!mergedCells.ContainsKey(id))
                    {
                        var description = cell.Stack.GetDescription();
                        AutoPassingCellType cellType;
                        if (description.ContentCategoryTag == "resources" || description.ContentCategoryTag == "spare_parts" || description.Tags.Contains("food"))
                        {
                            cellType = AutoPassingCellType.Simple;
                        }
                        else if (cell.Stack is IDurabilityInventoryStack)
                        {
                            cellType = AutoPassingCellType.ExtraRare;
                        }
                        else
                        {
                            cellType = AutoPassingCellType.Rare;
                        }
                        mergedCells[id] = new AutoPassingMergedCell(cellType);
                    }
                    mergedCells[id].AddCell(cell);
                }
            }

            int maxCells = Container.Cells.Length;
            int index = 0;
            foreach (KeyValuePair<string, AutoPassingMergedCell> pair in mergedCells)
            {
                if (index == maxCells)
                {
                    break;
                }
                Container.Cells[index].Init(_manager, pair.Key, pair.Value);
                index++;
            }

            if (_manager.References.Analytics.AggregatedAnalyticsLocations.Contains(_locationDescription.Id))
            {
                var exchanges = _manager.References.StackToResourceExchanges["exploration_event_exchange_dialog_converter"];
                foreach (KeyValuePair<string, AutoPassingMergedCell> pair in mergedCells.Where(x => exchanges.ContainsKey(x.Key)))
                {
                    _manager.AnalyticsManager.CustomTrack(true, true, "exploration_2", "event_item_get", pair.Key, pair.Value.Count, "auto");
                }
            }

            while (index < maxCells)
            {
                Container.Cells[index].Dispose();
                index++;
            }
        }

        // PORTED_RVA: 0x5000ea8
        private void EnableUi(bool state)
        {
            if (IsShow)
            {
                Container.Group.interactable = state;
            }
        }

        // PORTED_RVA: 0x5001234
        private HashSet<string> GetBlackList()
        {
            List<string> blackList = new List<string>();
            for (int i = 0; i < Container.Cells.Length; i++)
            {
                AutoPassingRewardCellController cellController = Container.Cells[i];
                if (!cellController.IsEmpty && !cellController.IsSelected)
                {
                    blackList.AddRange(cellController.Cell.CellIds);
                }
            }
            return new HashSet<string>(blackList);
        }

        // PORTED_RVA: 0x5001374
        private AutoPassingLocationViewDescription GetAutoPassingViewDescription()
        {
            _manager.References.AutopassingLocationViews.TryGetValue(_locationDescription.Id, out AutoPassingLocationViewDescription viewDescription);
            return viewDescription;
        }

        // PORTED_RVA: 0x5000104
        private void SetExperience()
        {
            string baseTerm = LocalizationManager.GetTermTranslation("ui_auto_reward_dialog_subheader");
            Container.ExperienceLabel.text = string.Format(baseTerm, _dif);
            if (_difQuest > 0.0)
            {
                string questTerm = LocalizationManager.GetTermTranslation("tournament_auto_pass_points_text");
                Container.ExperienceLabel.text = string.Concat(Container.ExperienceLabel.text, " ", string.Format(questTerm, _difQuest));
            }
        }

        // PORTED_RVA: 0x50002c0
        private void SetCurrency()
        {
            int index = 0;
            foreach (KeyValuePair<string, double> pair in _difLocationsCurrency)
            {
                if (index >= Container.Currencies.Length)
                {
                    break;
                }
                AutoPassingRewardDialogContainer.CurrencyInfo currencyInfo = Container.Currencies[index];
                currencyInfo.SetActive(pair.Value > 0.0);
                if (pair.Value > 0.0)
                {
                    if (_modelView.TryGetIconByCurrency(pair.Key, out string icon))
                    {
                        currencyInfo.Icon.sprite = _manager.LoadManager.GetSprite(icon);
                    }
                    currencyInfo.Label.text = string.Format("+{0}", pair.Value);
                }
                index++;
            }
            Container.SwitchOffResourcePanelFromIndex(index);
        }

        // PORTED_RVA: 0x500147c
        private void PayButtonClick()
        {
            if (!_modelView.Check())
            {
                return;
            }
            GetToInbox(GetBlackList());
            ApplyPendedResources();
            if (_modelView.CheckPrice())
            {
                Award();
                return;
            }
            if (_modelView.IsEnergyResource)
            {
                _modelView.BuyEnergyDialogShow(OnBuyDialogClose);
            }
            else
            {
                Hide();
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog(
                    "shop",
                    new Dictionary<string, object>
                    {
                        { "pack_id", _manager.References.ContentViews["auto_tokens_shop_pack"].Name },
                    });
            }
        }

        // PORTED_RVA: 0x5001f28
        private void UpdateRewards()
        {
            StopAllCoroutines();
            UpdatePayButtonLabel();
            InitCells();
            SetExperience();
            SetCurrency();
            Container.ExperienceAnimation.Stop();
            Container.ExperienceAnimation.Play(false);
            PlayCurrenciesAnimations();
            ApplyPendedResources();
            ApplyOpenReward();
            StartCoroutine(ShowAnimation(true));
        }

        // PORTED_RVA: 0x500077c
        private void UpdatePayButtonLabel()
        {
            _manager.ModelView.SecondsRate.OnTick -= SecondsRateOnTick;
            bool available = _modelView.Check();
            Container.PriceGo.SetSafeActive(available);
            Container.PayButton.interactable = available;
            Container.PriceAmount.text = _modelView.GetPrice().ToString();
            if (!_modelView.CheckRequirement() || _modelView.CheckAttempts())
            {
                Container.PayButtonLabel.text = LocalizationManager.GetTermTranslation("ui_auto_reward_dialog_repeat_button");
            }
            else
            {
                _manager.ModelView.SecondsRate.OnTick += SecondsRateOnTick;
                Container.PayButtonLabel.text = _modelView.GetAttemptsCooldownTime().Item2;
            }
            GlobalMapViewDescription mapView = _manager.References.GlobalMapsView[_manager.Player.GlobalMapMovement.GlobalMapDescription.Id];
            GlobalMapLocationViewDescription locationView = mapView.Locations[_locationDescription.Id];
            if (_modelView.IsEnergyResource || string.IsNullOrEmpty(locationView.ResourceAutoId))
            {
                return;
            }
            LimitedResource resource = _manager.Player.Resources.Get<LimitedResource>(locationView.ResourceAutoId);
            string attemptsTerm = LocalizationManager.GetTermTranslation("ui_auto_attempts");
            Container.SuppliesAmount.text = string.Format("{0} {1}/{2}", attemptsTerm, resource.GetAmount(), resource.Maximum);
            Container.SuppliesAmount.enabled = true;
        }

        // PORTED_RVA: 0x50022a0
        private void SecondsRateOnTick()
        {
            ValueTuple<bool, string> cooldown = _modelView.GetAttemptsCooldownTime();
            if (!cooldown.Item1)
            {
                _modelView.UpdateAuto();
                UpdatePayButtonLabel();
            }
            else
            {
                Container.PayButtonLabel.text = cooldown.Item2;
            }
        }

        // PORTED_RVA: 0x50023d4
        protected override void OnShow()
        {
            base.OnShow();
            ApplyPendedResources();
            ApplyOpenReward();
            int occupied = _inventories.OccupiedCellsCount();
            for (int i = 0; i < Container.Rows.Length; i++)
            {
                Container.Rows[i].SetSafeActive(i <= (occupied - 1) / 6);
            }
        }

        // PORTED_RVA: 0x5002508
        protected override void OnShown()
        {
            base.OnShown();
            StartCoroutine(ShowAnimation(false));
            Container.ExperienceAnimation.Play(false);
            PlayCurrenciesAnimations();
        }

        // PORTED_RVA: 0x5001fd0
        private void PlayCurrenciesAnimations()
        {
            int activeCount = 0;
            for (int i = 0; i < Container.Currencies.Length; i++)
            {
                AutoPassingRewardDialogContainer.CurrencyInfo currencyInfo = Container.Currencies[i];
                if (currencyInfo.IsActive)
                {
                    activeCount++;
                    currencyInfo.Animation.Delay = activeCount * 0.2f;
                    currencyInfo.Animation.Stop();
                    currencyInfo.Animation.Play(false);
                }
            }
        }

        // PORTED_RVA: 0x5002220
        private IEnumerator ShowAnimation(bool delay)
        {
            EnableUi(false);
            if (delay)
            {
                yield return new WaitForSeconds(0.15f);
            }
            for (int i = 0; i < Container.Cells.Length; i++)
            {
                AutoPassingRewardCellController cell = Container.Cells[i];
                cell.Animate();
                if (!cell.IsEmpty)
                {
                    _manager.SoundManager.PlaySound(_rewardCellSound);
                    yield return new WaitForSeconds(0.15f);
                }
            }
            EnableUi(true);
        }

        // PORTED_RVA: 0x5001d98
        private void Award()
        {
            _exp = _experience.GetAmount();
            _waitPay = true;
            _modelView.MakeAutoPassAction("experience", _manager.Player.SingleChallenges.Challenge.Quest?.ResourceId ?? string.Empty);
        }

        // PORTED_RVA: 0x5001820
        private void GetToInbox(HashSet<string> blackList)
        {
            Arguments args = new Arguments();
            args.AddObject("black_list", blackList);
            _inboxReward.Award(_manager.Player, args);
            _inventories.ClearCells();
        }

        // PORTED_RVA: 0x50025a8
        private void OnBuyDialogClose(bool result)
        {
            if (!result)
            {
                return;
            }
            if (_modelView.CheckRefillPrice())
            {
                _manager.SoundManager.PlaySound("sounds_other_coin");
                _commandModel.AddAction(new FillEnergyByCoinsCommand(_manager.Player));
                return;
            }
            Hide();
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog(
                "shop",
                new Dictionary<string, object>
                {
                    { "category", "money" },
                });
        }

        // PORTED_RVA: 0x5002848
        protected override void OnHide()
        {
            GetToInbox(GetBlackList());
            StopAllCoroutines();
            EnableUi(false);
            HideToolTip();
        }

        // PORTED_RVA: 0x50019b8
        private void ApplyPendedResources()
        {
            AutoPassingLocationViewDescription viewDescription = GetAutoPassingViewDescription();
            if (viewDescription == null)
            {
                return;
            }
            foreach (KeyValuePair<string, string> pair in viewDescription.ResourcesToApply)
            {
                _manager.Player.Resources[pair.Value].AcceptAddedAmount();
            }
        }

        // PORTED_RVA: 0x5002098
        private void ApplyOpenReward()
        {
            AutoPassingLocationViewDescription viewDescription = GetAutoPassingViewDescription();
            _manager.References.Rewards[viewDescription.OpenAutoPassingDialogRewardId].Reward.Award(_manager.Player, null);
        }

        // PORTED_RVA: 0x50028bc
        protected override void OnHidden()
        {
            InnerDispose();
            base.OnHidden();
        }

        // PORTED_RVA: 0x5002890
        private void HideToolTip()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x5002d6c
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x5002d7c
        private void OnActionAdded(IClientCommand command)
        {
            _lastCommand = command;
            _manager.Player.GlobalMapMovement.SetLock(true);
            if (IsShow)
            {
                Container.PayButton.interactable = false;
            }
        }

        // PORTED_RVA: 0x5002dcc
        private void OnActionClear()
        {
            _manager.Player.GlobalMapMovement.SetLock(false);
            _manager.Player.GlobalMapMovement.CallAutoPassingComplete();
            EnableUi(true);
            if (!_waitPay)
            {
                return;
            }
            _waitPay = false;
            if (_lastCommand.CurrentStatus != CommandStatus.Success)
            {
                return;
            }
            _dif = _experience.GetAmount() - _exp;
            UpdateRewards();
        }

        // PORTED_RVA: 0x5002f74
        public void Attach()
        {
        }

        // PORTED_RVA: 0x5001088
        private void AttachCommandModel()
        {
            _commandModel.OnActionAdded += OnActionAdded;
            _commandModel.OnActionClear += OnActionClear;
        }

        // PORTED_RVA: 0x5000ee0
        private void DetachCommandModel()
        {
            _commandModel.OnActionAdded -= OnActionAdded;
            _commandModel.OnActionClear -= OnActionClear;
        }

        // PORTED_RVA: 0x5002f78
        public void Detach()
        {
            if (Container != null && Container.PayButton != null)
            {
                Container.PayButton.onClick.RemoveListener(PayButtonClick);
            }
            _manager.ModelView.SecondsRate.OnTick -= SecondsRateOnTick;
            DetachCommandModel();
        }

        // PORTED_RVA: 0x50028e0
        private void InnerDispose()
        {
            StopAllCoroutines();
            Detach();
            Container.ExperienceAnimation.StopAndReset();
            foreach (AutoPassingRewardDialogContainer.CurrencyInfo currencyInfo in Container.Currencies.Where(x => x.Animation != null))
            {
                currencyInfo.Animation.StopAndReset();
            }
            Container.PayButton.onClick.RemoveListener(PayButtonClick);
            for (int i = 0; i < Container.Cells.Length; i++)
            {
                Container.Cells[i].Dispose();
            }
        }

        // PORTED_RVA: 0x5003018
        public override void Dispose()
        {
            InnerDispose();
            base.Dispose();
        }

        // PORTED_RVA: 0x5003034
        protected override IAwaiter<ValueTuple<bool, object>> GetResult()
        {
            return CompletedAwaiter.Default<ValueTuple<bool, object>>();
        }

        // PORTED_RVA: 0x5003080
        public AutoPassingRewardDialog()
        {
        }
    }
}
