// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.BarracksDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class BarracksDialog : global::Assets.Core.Game.Dialogs.DialogController, global::UnityEngine.EventSystems.ICancelHandler, global::UnityEngine.EventSystems.IEventSystemHandler
    {
        public global::Assets.Core.Game.Dialogs.Barracks.BarracksDialogContainer Container;
        private global::Assets.Core.Game.Dialogs.Barracks.BarracksMercenaryViewModel _barracksMercenaryViewModel;
        private global::Assets.Core.Game.Dialogs.Barracks.BarracksMercenaryViewDescription _viewDescription;
        private global::Assets.Core.Game.Dialogs.Barracks.MercenaryResourceViewController _mercenaryResourceViewController;
        private global::Assets.Core.Any.IdentifiedInstanceCache<global::Assets.Core.Game.Dialogs.Expeditions.MercenariesViewDataCacheKey, global::Assets.Core.Game.Dialogs.Expeditions.MercenariesViewDataCacheValue> _mercenaryCache;
        private global::Assets.Core.Game.Dialogs.Barracks.MercenaryPoseViewController _mercenaryPoseViewController;
        private string _selectedMercenaryId;
        private string _titleIcon;
        private string _buildingLevelAmountId;
        private string _buildingLevelTerm;
        private string _dialogLabel;

        public override string DialogId
        {
            // PORTED_RVA: 0x52b591c
            get => "barracks";
        }

        // PORTED_RVA: 0x52b595c
        protected override void OnInit()
        {
            _barracksMercenaryViewModel = new global::Assets.Core.Game.Dialogs.Barracks.BarracksMercenaryViewModel(Manager);
            _viewDescription = _barracksMercenaryViewModel.ViewDescription;
            _mercenaryResourceViewController = new global::Assets.Core.Game.Dialogs.Barracks.MercenaryResourceViewController(Manager, Container.ResourceViewContainer, _barracksMercenaryViewModel);
            _mercenaryCache = global::Assets.Core.Game.Start.SingleSyncSwitchScreen.MercenaryViewHelper.GetCache();
            _mercenaryPoseViewController = new global::Assets.Core.Game.Dialogs.Barracks.MercenaryPoseViewController(Manager, Container.CharacterPlacer, _mercenaryCache);
            _mercenaryResourceViewController.Activate();
            _mercenaryPoseViewController.Activate();
            Container.BarracksMercenariesListPanelController.Init(Manager, _barracksMercenaryViewModel);
            Container.MercenaryFractionController.Init(Manager);
            Container.MercenaryRoleController.Init(Manager);
            Container.MercenaryShortStatController.Init(Manager);
            Container.MercenaryFullStatController.Init(Manager);
            foreach (var perk in Container.Perks)
            {
                perk.Init(Manager, OnPerkButtonClickHandler);
            }
            Attach();
        }

        // PORTED_RVA: 0x52b643c
        private void OnStateChanged(int state)
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
        }

        // PORTED_RVA: 0x52b6498
        private void FillContent()
        {
            Container.FullStatButton.gameObject.SetActive(true);
            Container.MercenaryFullStatController.gameObject.SetActive(false);
            _barracksMercenaryViewModel.MercenarySelection.Item = global::System.Linq.Enumerable.First(Manager.References.NewMercenariesDescription.Mercenaries).Value;
        }

        // PORTED_RVA: 0x52b6588
        private void UpdateMercenaryModelRarityBackground(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription description)
        {
            Container.RarityState.State = description.Rarity;
        }

        // PORTED_RVA: 0x52b65b8
        private void OnContractsUpdated()
        {
            var selected = _barracksMercenaryViewModel.MercenarySelection.Item;
            if (selected == null)
            {
                return;
            }
            UpdateEvolves(Player.NewMercenaries.GetMercenary(selected.Id));
        }

        // PORTED_RVA: 0x52b67ac
        private void NewMercenariesOnCollectionUpdated()
        {
            Container.BarracksMercenariesListPanelController.Reload();
            var desc = Manager.References.NewMercenariesDescription.Mercenaries[_selectedMercenaryId];
            UpdateCurrentMercenary(desc);
        }

        // PORTED_RVA: 0x52b6938
        protected override global::UnityEngine.GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x52b6950
        private void MercenarySelectionOnSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription> self, global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription olditem, global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription selectedMercenaryDescription)
        {
            UpdateCurrentMercenary(selectedMercenaryDescription);
            UpdateMercenaryPerks(selectedMercenaryDescription);
            UpdateFractionsView(selectedMercenaryDescription);
            UpdateRolesView(selectedMercenaryDescription);
            UpdateMercenaryModelRarityBackground(selectedMercenaryDescription);
            Container.MercenaryFullStatsStateGroup.State = 0;
        }

        // PORTED_RVA: 0x52b6894
        private void UpdateCurrentMercenary(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription selectedMercenaryDescription)
        {
            _selectedMercenaryId = selectedMercenaryDescription.Id;
            var mercenary = Player.NewMercenaries.GetMercenary(_selectedMercenaryId);
            UpdateMercenaryStats(selectedMercenaryDescription);
            UpdatePoseView(mercenary, selectedMercenaryDescription);
            UpdateAvailability(mercenary);
            UpdateGearScore(mercenary, selectedMercenaryDescription);
            UpdateEvolves(mercenary);
        }

        // PORTED_RVA: 0x52b778c
        protected override void OnShow()
        {
            SetActiveCameraDrag(false);
            Container.Root.SetActive(true);
            UpdateParams();
            FillContent();
            Container.ModelRenderer.StartRender(false, Manager.RenderTexturePool);
            UpdateDialogTitle();
            _viewDescription.OnShowReward.Award(Player, Manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x52b78e4
        private void UpdateParams()
        {
            _titleIcon = GetParam<string>("title_icon");
            _buildingLevelAmountId = GetParam<string>("building_level_amount_id");
            _buildingLevelTerm = GetParam<string>("building_level_term");
            _dialogLabel = GetParam<string>("dialog_label");
        }

        // PORTED_RVA: 0x52b7a10
        private void UpdateDialogTitle()
        {
            double buildingLevel = Manager.References.Amounts[_buildingLevelAmountId].Amount.Generate(Player);
            string text = string.Format(global::I2.Loc.LocalizationManager.GetTermTranslation(_buildingLevelTerm), buildingLevel.ToString());
            Container.DialogTitleIcon.sprite = Manager.LoadManager.GetSprite(_titleIcon);
            Container.DialogTitleLabel.mTerm = _dialogLabel;
            Container.BuildingLevelLabel.text = text;
        }

        // PORTED_RVA: 0x52b7c84
        protected override void OnHide()
        {
            Container.ModelRenderer.InterruptRender();
            Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x52b7cc8
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x52b7cd0
        private void OnUpgradeClickHandler()
        {
            var mercenary = Manager.EntityContext.SyncModels.UserEntities.UserEntity.Mercenaries.GetMercenary(_selectedMercenaryId);
            if (mercenary.IsLeft)
            {
                return;
            }
            var param = new global::System.Collections.Generic.Dictionary<string, object>
            {
                { "selected_mercenary", mercenary.AsRight },
                { "dialog_label", _dialogLabel },
                { "building_level_amount_id", _buildingLevelAmountId },
                { "title_icon", _titleIcon },
                { "building_level_term", _buildingLevelTerm },
                { "barrack_view_description", _viewDescription },
            };
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new global::Assets.Core.Manager.ModelViews.DialogParams("mercenary_level_up_dialog", param));
            Manager.ModelView.DialogsModel.OverlayDialogs.AddOnHideCurrent(OnHideLevelUpDialog);
        }

        // PORTED_RVA: 0x52b8228
        private void OnHideLevelUpDialog(global::Assets.Core.Game.Dialogs.ModalDialogModel obj)
        {
            Manager.ModelView.DialogsModel.OverlayDialogs.RemoveOnHideCurrent(OnHideLevelUpDialog);
            foreach (var perk in Container.Perks)
            {
                perk.UpdateViewState();
            }
        }

        // PORTED_RVA: 0x52b84fc
        private void OnHireButtonClickHandler()
        {
            var param = new global::System.Collections.Generic.Dictionary<string, object>
            {
                { "pack_id", _viewDescription.ShopPackIdToBuyMercenary },
                {
                    "action",
                    (global::System.Action)(() =>
                    {
                        var barracksParam = new global::System.Collections.Generic.Dictionary<string, object>
                        {
                            { "dialog_label", _dialogLabel },
                            { "building_level_amount_id", _buildingLevelAmountId },
                            { "title_icon", _titleIcon },
                            { "building_level_term", _buildingLevelTerm },
                        };
                        Manager.ModelView.DialogsModel.ShowDialogAsync(new global::Assets.Core.Manager.ModelViews.DialogParams("barracks", barracksParam));
                    })
                },
            };
            Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", param);
        }

        // PORTED_RVA: 0x52b8670
        private void ShowHireButtonState(bool value)
        {
            Container.HireButton.gameObject.SetActive(value);
            Container.UpgradeButton.gameObject.SetActive(!value);
        }

        // PORTED_RVA: 0x52b69c4
        private void UpdateMercenaryPerks(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription mercenaryDescription)
        {
            foreach (var perk in Container.Perks)
            {
                perk.Clear();
            }
            for (int i = 0; i < mercenaryDescription.Perks.Count && i < Container.Perks.Count; i++)
            {
                Container.Perks[i].Setup(mercenaryDescription.Perks[i]);
            }
        }

        // PORTED_RVA: 0x52b6e10
        private void UpdateMercenaryStats(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription mercenaryDescription)
        {
            Container.CurrentMercenaryNameLabel.text = global::I2.Loc.LocalizationManager.GetTermTranslation(mercenaryDescription.Name);
            Container.MercenaryFullStatController.Clear();
            Container.MercenaryFullStatController.UpdateView(mercenaryDescription);
            Container.MercenaryShortStatController.Clear();
            Container.MercenaryShortStatController.ShowMercenaryStats(mercenaryDescription);
        }

        // PORTED_RVA: 0x52b6f2c
        private void UpdatePoseView(global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Models.Model.Mercenaries.Mercenary.IMercenary> selectedMercenary, global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription mercenaryDescription)
        {
            _mercenaryPoseViewController.Release();
            _mercenaryPoseViewController.PlaceCharacter(selectedMercenary, mercenaryDescription);
            Container.CharacterPlacer.gameObject.SetLayerRecursive(global::UnityEngine.LayerMask.NameToLayer("UIRenderTexture"));
            if (!Container.Root.activeInHierarchy)
            {
                return;
            }
            Container.ModelRenderer.StartRender(false, Manager.RenderTexturePool);
        }

        // PORTED_RVA: 0x52b6bd8
        private void UpdateFractionsView(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription mercenaryDescription)
        {
            Container.MercenaryFractionController.Clear();
            var fractions = Manager.References.NewMercenariesDescription.Fractions;
            var mercDesc = Manager.References.NewMercenariesDescription.Mercenaries[mercenaryDescription.Id];
            foreach (string fractionId in mercDesc.Fractions)
            {
                Container.MercenaryFractionController.SetFraction(fractions[fractionId]);
            }
        }

        // PORTED_RVA: 0x52b6d18
        private void UpdateRolesView(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription mercenaryDescription)
        {
            Container.MercenaryRoleController.Clear();
            var roles = Manager.References.NewMercenariesDescription.Roles;
            var mercDesc = Manager.References.NewMercenariesDescription.Mercenaries[mercenaryDescription.Id];
            Container.MercenaryRoleController.SetRole(roles[mercDesc.Role]);
        }

        // PORTED_RVA: 0x52b702c
        private void UpdateAvailability(global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Models.Model.Mercenaries.Mercenary.IMercenary> getMercenary)
        {
            if (getMercenary.IsLeft)
            {
                ShowHireButtonState(true);
                Container.ActiveButtonsState.State = 0;
                Container.MessageLabelState.State = 1;
                Container.MessageTextLabel.text = global::I2.Loc.LocalizationManager.GetTermTranslation(_viewDescription.UnavailableMercenaryLabel);
                Container.MercenaryExpController.SetDefault(_viewDescription.LevelTerm);
                return;
            }
            ShowHireButtonState(false);
            var mercenary = getMercenary.AsRight;
            bool isMaxLevel = mercenary.ExperienceResource.IsOnMaximum;
            bool isMaxGrade = mercenary.Grade.Value == mercenary.Description.Grades.Length - 1;
            Container.ActiveButtonsState.State = (isMaxLevel && isMaxGrade) ? 1 : 0;
            Container.UpgradeButtonState.State = isMaxLevel ? 0 : 1;
            Container.MessageLabelState.State = 0;
            Container.MercenaryExpController.UpdateViewByExp(mercenary.ExperienceResource, _viewDescription.LevelTerm);
        }

        // PORTED_RVA: 0x52b6648
        private void UpdateEvolves(global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Models.Model.Mercenaries.Mercenary.IMercenary> mercenary)
        {
            if (mercenary.IsLeft)
            {
                Container.MercenaryGearScoreController.ClearEvolveStates();
                return;
            }
            Container.MercenaryGearScoreController.UpdateEvolveWithMercenary(mercenary.AsRight, Player.NewMercenaries);
        }

        // PORTED_RVA: 0x52b7504
        private void UpdateGearScore(global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Models.Model.Mercenaries.Mercenary.IMercenary> mercenary, global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription selectedMercenaryDescription)
        {
            if (mercenary.IsRight)
            {
                Container.MercenaryGearScoreController.UpdateGearScoreWithMercenary(mercenary.AsRight);
                return;
            }
            if (global::Models.Model.Mercenaries.Mercenary.Description.MercenaryDescription.Enum.TryFromId(selectedMercenaryDescription.Id, out var desc))
            {
                float gearScore = desc.Gs.GetGearScore(0);
                Container.MercenaryGearScoreController.UpdateGearScoreWithValue(gearScore.ToString(global::System.Globalization.CultureInfo.InvariantCulture));
            }
        }

        // PORTED_RVA: 0x52b9bfc
        public void OnCancel(global::UnityEngine.EventSystems.BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x52b9c04
        private void OnPerkButtonClickHandler()
        {
            Container.MercenaryFullStatsStateGroup.State = 1;
            if (Container.MercenaryInfoState.State == 1)
            {
                Manager.SoundManager.PlaySound("sounds_interface_main_click");
            }
            Container.MercenaryInfoState.State = 1;
        }

        // PORTED_RVA: 0x52b9cc4
        private void OnFullStatButtonClickHandler()
        {
            Container.MercenaryFullStatsStateGroup.State = 1;
            if (Container.MercenaryInfoState.State == 0)
            {
                Manager.SoundManager.PlaySound("sounds_interface_main_click");
            }
            Container.MercenaryInfoState.State = 0;
        }

        // PORTED_RVA: 0x52b9d80
        private void OnFullStatCloseButtonClickHandler()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            Container.MercenaryFullStatsStateGroup.State = 0;
        }

        // PORTED_RVA: 0x52b6094
        private void Attach()
        {
            Container.CloseButton.onClick.AddListener(CloseDialog);
            Container.HireButton.onClick.AddListener(OnHireButtonClickHandler);
            Container.UpgradeButton.onClick.AddListener(OnUpgradeClickHandler);
            Container.FullStatButton.onClick.AddListener(OnFullStatButtonClickHandler);
            Container.FullStatCloseButton.onClick.AddListener(OnFullStatCloseButtonClickHandler);
            Player.NewMercenaries.CollectionUpdated += NewMercenariesOnCollectionUpdated;
            Player.NewMercenaries.ContractsUpdated += OnContractsUpdated;
            _barracksMercenaryViewModel.MercenarySelection.Selected += MercenarySelectionOnSelected;
            Container.MercenaryInfoState.StateChanged += OnStateChanged;
        }

        // PORTED_RVA: 0x52b9dfc
        private void Detach()
        {
            Container.CloseButton.onClick.RemoveListener(CloseDialog);
            Container.HireButton.onClick.RemoveListener(OnHireButtonClickHandler);
            Container.UpgradeButton.onClick.RemoveListener(OnUpgradeClickHandler);
            Container.FullStatButton.onClick.RemoveListener(OnFullStatButtonClickHandler);
            Container.FullStatCloseButton.onClick.RemoveListener(OnFullStatCloseButtonClickHandler);
            Player.NewMercenaries.CollectionUpdated -= NewMercenariesOnCollectionUpdated;
            Player.NewMercenaries.ContractsUpdated -= OnContractsUpdated;
            _barracksMercenaryViewModel.MercenarySelection.Selected -= MercenarySelectionOnSelected;
            Manager.ModelView.DialogsModel.OverlayDialogs.RemoveOnHideCurrent(OnHideLevelUpDialog);
            Container.MercenaryInfoState.StateChanged -= OnStateChanged;
        }

        // PORTED_RVA: 0x52ba218
        protected override void OnDispose()
        {
            Detach();
            Container.ModelRenderer.InterruptRender();
            _mercenaryPoseViewController.Deactivate();
            _mercenaryCache.Dispose();
            _mercenaryResourceViewController.Deactivate();
            Container.BarracksMercenariesListPanelController.Dispose();
            Container.MercenaryFullStatController.Dispose();
            Container.MercenaryShortStatController.Dispose();
            Container.MercenaryFractionController.Dispose();
            Container.MercenaryRoleController.Dispose();
            foreach (var perk in Container.Perks)
            {
                perk.Dispose();
            }
        }

        public BarracksDialog() { }
    }
}
