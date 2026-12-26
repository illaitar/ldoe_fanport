// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicPerksController
namespace Assets.Core.Game.Dialogs.Inventory.MechanicReputation
{
    public class MechanicPerksController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicPerksContainer Container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount _pointsAmount;
        private global::Assets.Core.Models.Randoms.IRandomModel _random;
        private global::Assets.Core.Models.PlayerPerks.PlayerPerkDescriptions _perks;
        private global::Assets.Core.Models.Transport.TransportModel _transportModel;
        private global::Assets.Core.Models.Actions.IActionDescription _upgradeAction;
        private global::Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices.ISyncPriceAction _refreshAction;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState> _selection;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<string> _perkSelection = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<string>();
        private global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationViewDescription _viewDescription;

        // PORTED_RVA: 0x50b620c
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState> selection, global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationViewDescription viewDescription)
        {
            if (InitedController)
            {
                return;
            }
            _manager = manager;
            _selection = selection;
            _viewDescription = viewDescription;
            _perks = _manager.References.TransportPerks[_viewDescription.TransportId];
            _pointsAmount = _manager.References.Amounts[_perks.PointsAmountId].Amount;
            _upgradeAction = _manager.References.Actions[_perks.GetPerkActionId];
            _refreshAction = _manager.References.SyncActions[_perks.RefreshSyncPriceActionId];
            _transportModel = _manager.Player.Transport.Get<global::Assets.Core.Models.Transport.TransportModel>(_viewDescription.TransportId);
            _random = _manager.Player.RandomModels[_perks.PerkRandomId];
            _random.DeactivateTempState(false);
            InitPerks();
            UpdateSkipButton();
            _perkSelection.Item = null;
            Attach();
            CallInited();
        }

        // PORTED_RVA: 0x50b65e8
        private void InitPerks()
        {
            var perkIds = global::Assets.Core.Game.Dialogs.PlayerPerks.PlayerPerksHelper.GetLevelUpPerkIds(_manager.Player, _transportModel.Perks, _random);
            int count = perkIds.Count;
            for (int i = 0; i < Container.Perks.Count; i++)
            {
                var perkController = Container.Perks[i];
                if (i < count)
                {
                    perkController.Init(_manager, _perkSelection, perkIds[i], _viewDescription.TransportId);
                }
                else
                {
                    perkController.Dispose();
                }
            }
        }

        // PORTED_RVA: 0x50b6ae4
        private void OnSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState> self, global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState oldItem, global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState newItem)
        {
            if (newItem == global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState.MechanicPerks)
            {
                _random.DeactivateTempState(false);
                var perkIds = global::Assets.Core.Game.Dialogs.PlayerPerks.PlayerPerksHelper.GetLevelUpPerkIds(_manager.Player, _transportModel.Perks, _random);
                if (perkIds.Count == 0)
                {
                    return;
                }
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Container.Root, true);
                for (int i = 0; i < perkIds.Count; i++)
                {
                    Container.Perks[i].Show(perkIds[i], i);
                }
                _perkSelection.Item = perkIds[0];
                UpdatePoints((int)_pointsAmount.Generate(_manager.Player));
                UpdateSkipButton();
            }
            else if (Container.Root.activeSelf)
            {
                Container.Root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x50b6ed8
        private void OnPerkSelect(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<string> self, string oldItem, string newItem)
        {
            Container.ConfirmButton.interactable = newItem != null;
            if (newItem == null)
            {
                Container.DescriptionLabel.text = string.Empty;
                return;
            }
            var perkView = _manager.References.TransportPerkViews[_viewDescription.TransportId].Perks[newItem];
            var perk = _transportModel.Perks[perkView.Id];
            string descKey;
            object[] descAmounts;
            if (perkView.Grades.TryGetValue((perk.CurrentGradeIndex + 1).ToString(), out var gradeView))
            {
                descKey = gradeView.Description;
                descAmounts = gradeView.DescriptionAmounts;
            }
            else
            {
                descKey = perkView.Description;
                descAmounts = perkView.DescriptionAmounts;
            }
            Container.DescriptionLabel.text = string.Format(global::I2.Loc.LocalizationManager.GetTranslation(descKey), descAmounts);
        }

        // PORTED_RVA: 0x50b70f8
        private void OnSkipButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (_refreshAction.Check(_manager.Player))
            {
                _refreshAction.Make(
                    _viewDescription.AnalyticsCategory + "_perk",
                    _manager.Player,
                    () =>
                    {
                        _random.DeactivateTempState(true);
                        var perkIds = global::Assets.Core.Game.Dialogs.PlayerPerks.PlayerPerksHelper.GetLevelUpPerkIds(_manager.Player, _transportModel.Perks, _random);
                        int count = perkIds.Count;
                        for (int i = 0; i < Container.Perks.Count; i++)
                        {
                            var controller = Container.Perks[i];
                            if (i < count)
                            {
                                controller.Show(perkIds[i], i);
                            }
                            else
                            {
                                controller.Dispose();
                            }
                        }
                        _perkSelection.Item = null;
                        UpdateSkipButton();
                        _manager.AnalyticsManager.CustomTrack(
                            true,
                            true,
                            _viewDescription.AnalyticsCategory,
                            "reroll_perk",
                            string.Empty,
                            _transportModel.TransportLevelIndex + 1,
                            _manager.LocationsManager.GetCurrentLocationId());
                    });
            }
            else
            {
                var param = new global::System.Collections.Generic.Dictionary<string, object>();
                param.Add("category", "money");
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", param);
            }
        }

        // PORTED_RVA: 0x50b673c
        private void UpdateSkipButton()
        {
            int availablePerksCount = global::Assets.Core.Game.Dialogs.PlayerPerks.PlayerPerksHelper.GetAvailablePerksCount(_transportModel.Perks);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Container.SkipButtonGO, availablePerksCount > 3);
            if (availablePerksCount > 3)
            {
                int priceAmount = (int)_refreshAction.SyncPrice.GetAmount(_manager.Player);
                Container.SkipPrice.text = priceAmount.ToString();
            }
        }

        // PORTED_RVA: 0x50b6dc8
        private void UpdatePoints(int amount)
        {
            Container.PointsCountLabel.text = string.Format(
                "{0} <color={1}>{2}</color>",
                global::I2.Loc.LocalizationManager.GetTranslation("ui_perk_cards_points_caption"),
                Container.PointsColor,
                amount);
        }

        // PORTED_RVA: 0x50b73ec
        private void OnConfirmButtonClick()
        {
            if (_perkSelection.Item == null)
            {
                return;
            }
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            var player = _manager.Player;
            double points = _pointsAmount.Generate(player);
            var perk = _transportModel.Perks[_perkSelection.Item];
            if (points <= 0d || perk.CurrentGradeIndex == perk.Description.Grades.Count - 1)
            {
                return;
            }
            perk.Upgrade(player);
            var additionalFields = new global::System.Collections.Generic.Dictionary<string, object>();
            additionalFields.Add("value_2", (_transportModel.TransportLevelIndex + 1).ToString());
            _manager.AnalyticsManager.CustomTrack(
                true,
                true,
                _viewDescription.AnalyticsCategory,
                "perk",
                perk.Description.Id,
                perk.CurrentGradeIndex + 1,
                _manager.LocationsManager.GetCurrentLocationId(),
                additionalFields);
            if (_transportModel.Resources.TryGetValue(perk.CurrentGrade.DynamicResource, out var res)
                && res is global::Assets.Core.Models.Resources.DynamicResource.DynamicResource dynamicRes)
            {
                dynamicRes.AddModifier(perk.CurrentGrade.DynamicResourceModifier);
            }
            _random.DeactivateTempState(true);
            if (_upgradeAction.Check(player))
            {
                _upgradeAction.Make(player);
            }
            double remainingPoints = _pointsAmount.Generate(player);
            UpdatePoints((int)remainingPoints);
            UpdateSkipButton();
            if (remainingPoints <= 0d)
            {
                BlockInteraction();
                return;
            }
            var perkIds = global::Assets.Core.Game.Dialogs.PlayerPerks.PlayerPerksHelper.GetLevelUpPerkIds(_manager.Player, _transportModel.Perks, _random);
            int count = perkIds.Count;
            if (count <= 0)
            {
                BlockInteraction();
                return;
            }
            int i = 0;
            foreach (var controller in Container.Perks)
            {
                if (i < count)
                {
                    controller.Show(perkIds[i], i);
                }
                else
                {
                    controller.Dispose();
                }
                i++;
            }
            _perkSelection.Item = null;
        }

        // PORTED_RVA: 0x50b7c2c
        private void BlockInteraction()
        {
            _perkSelection.Item = null;
            foreach (var controller in Container.Perks)
            {
                controller.Enabled(false);
            }
            _selection.Item = global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState.MechanicExchange;
        }

        // PORTED_RVA: 0x50b690c
        private void Attach()
        {
            _selection.Selected += OnSelected;
            _perkSelection.Selected += OnPerkSelect;
            Container.SkipButton.onClick.AddListener(OnSkipButtonClick);
            Container.ConfirmButton.onClick.AddListener(OnConfirmButtonClick);
        }

        // PORTED_RVA: 0x50b7dbc
        private void Detach()
        {
            _selection.Selected -= OnSelected;
            _perkSelection.Selected -= OnPerkSelect;
            Container.SkipButton.onClick.RemoveListener(OnSkipButtonClick);
            Container.ConfirmButton.onClick.RemoveListener(OnConfirmButtonClick);
        }

        // PORTED_RVA: 0x50b7f94
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            Detach();
            foreach (var controller in Container.Perks)
            {
                controller.Dispose();
            }
            CallDisposed();
        }

        // PORTED_RVA: 0x50b80f4
        public MechanicPerksController()
        {
        }
    }
}
