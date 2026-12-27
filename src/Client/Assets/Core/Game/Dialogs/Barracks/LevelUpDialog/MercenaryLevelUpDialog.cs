// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryLevelUpDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks.LevelUpDialog
{
    public class MercenaryLevelUpDialog : global::Assets.Core.Game.Dialogs.ModalDialogController
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryLevelUpPanelContainer _container;
        private global::Models.Model.Mercenaries.Mercenary.IMercenary _currentMercenary;
        private int _mercenaryLevel;
        private int _mercenaryGrade;
        private string _titleIcon;
        private string _buildingLevelAmountId;
        private string _buildingLevelTerm;
        private string _dialogLabel;
        private global::Assets.Core.Game.Dialogs.Barracks.BarracksMercenaryViewDescription _barrackViewDescription;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.ControllerBase> _dialogStateSelection = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.ControllerBase>();
        private const int TokenViewState = 0;
        private const int LevelUpViewState = 2;
        private const int GradeUpViewState = 3;
        private const string SelectedMercenary = "selected_mercenary";

        // PORTED_RVA: 0x52c1aa4
        protected override void OnShow()
        {
            base.OnShow();
            UpdateParams();
            _mercenaryLevel = _currentMercenary.ExperienceResource.CurrentLevel;
            _mercenaryGrade = _currentMercenary.Grade.Value;
            _container.MercenaryExpController.UpdateViewByExp(_currentMercenary.ExperienceResource, global::I2.Loc.LocalizationManager.GetTermTranslation(_barrackViewDescription.LevelTerm));
            _container.LevelUpController.Init(_manager, _currentMercenary, _dialogStateSelection, _container.MercenaryExpController, _barrackViewDescription.LevelTerm);
            _container.GradeUpController.Init(_manager, _currentMercenary, _dialogStateSelection, _barrackViewDescription);
            _container.StatsController.Init(_manager, _currentMercenary, _barrackViewDescription);
            if (!_currentMercenary.ExperienceResource.IsOnMaximum)
            {
                _container.StateGroup.State = TokenViewState;
                _dialogStateSelection.Item = _container.LevelUpController;
            }
            else
            {
                _container.StateGroup.State = GradeUpViewState;
                _dialogStateSelection.Item = _container.GradeUpController;
            }
            UpdateHeader();
            _container.CloseButton.onClick.AddListener(OnCloseButtonClickHandler);
            _manager.Player.NewMercenaries.CollectionUpdated += NewMercenariesOnCollectionUpdated;
            _container.StatsController.OnConfirmed += OnStatsConfirmed;
            _container.BuyButton.onClick.AddListener(OnBuyResourceClickHandler);
        }

        // PORTED_RVA: 0x52c1fe4
        private void UpdateParams()
        {
            _currentMercenary = GetParam<global::Models.Model.Mercenaries.Mercenary.IMercenary>(SelectedMercenary);
            _barrackViewDescription = GetParam<global::Assets.Core.Game.Dialogs.Barracks.BarracksMercenaryViewDescription>("barrack_view_description");
            _titleIcon = GetParam<string>("title_icon");
            _buildingLevelAmountId = GetParam<string>("building_level_amount_id");
            _buildingLevelTerm = GetParam<string>("building_level_term");
            _dialogLabel = GetParam<string>("dialog_label");
        }

        // PORTED_RVA: 0x52c22f4
        protected override void OnHide()
        {
            base.OnHide();
            _container.CloseButton.onClick.RemoveListener(OnCloseButtonClickHandler);
            _manager.Player.NewMercenaries.CollectionUpdated -= NewMercenariesOnCollectionUpdated;
            _container.StatsController.OnConfirmed -= OnStatsConfirmed;
            _container.BuyButton.onClick.RemoveListener(OnBuyResourceClickHandler);
            _container.LevelUpController.Dispose();
            _container.GradeUpController.Dispose();
            _container.StatsController.Dispose();
        }

        // PORTED_RVA: 0x52c2520
        private void OnBuyResourceClickHandler()
        {
            Hide();
            var param = new global::System.Collections.Generic.Dictionary<string, object>
            {
                { "pack_id", _barrackViewDescription.ShopPackIdToBuyMercenary },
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
                        _manager.ModelView.DialogsModel.ShowDialogAsync(new global::Assets.Core.Manager.ModelViews.DialogParams("barracks", barracksParam));
                    })
                },
            };
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", param);
        }

        // PORTED_RVA: 0x52c26a0
        private void OnStatsConfirmed()
        {
            UpdateState();
            UpdateHeader();
        }

        // PORTED_RVA: 0x52c26b8
        private void UpdateState()
        {
            if (!_currentMercenary.ExperienceResource.IsOnMaximum)
            {
                _container.StateGroup.State = TokenViewState;
                _dialogStateSelection.Item = _container.LevelUpController;
                return;
            }
            if (_currentMercenary.Grade.Value == _currentMercenary.Description.Grades.Length - 1 && _currentMercenary.ExperienceResource.IsOnMaximum)
            {
                Hide();
                return;
            }
            _container.StateGroup.State = GradeUpViewState;
            _dialogStateSelection.Item = _container.GradeUpController;
        }

        // PORTED_RVA: 0x52c21b8
        private void UpdateHeader()
        {
            string term = _currentMercenary.ExperienceResource.IsOnMaximum
                ? _barrackViewDescription.HeaderGradeTerm
                : _barrackViewDescription.HeaderLevelUpTerm;
            _container.SetHeader(global::I2.Loc.LocalizationManager.GetTermTranslation(term));
        }

        // PORTED_RVA: 0x52c2980
        private void NewMercenariesOnCollectionUpdated()
        {
            if (_currentMercenary == null)
            {
                return;
            }
            _container.MercenaryExpController.UpdateViewByExp(_currentMercenary.ExperienceResource, global::I2.Loc.LocalizationManager.GetTermTranslation(_barrackViewDescription.LevelTerm));
            UpdateStatesByMercenaryDiff();
        }

        // PORTED_RVA: 0x52c2ac8
        private void UpdateStatesByMercenaryDiff()
        {
            if (_currentMercenary.ExperienceResource.CurrentLevel != _mercenaryLevel)
            {
                _mercenaryLevel = _currentMercenary.ExperienceResource.CurrentLevel;
                _dialogStateSelection.Item = _container.StatsController;
                _container.StateGroup.State = LevelUpViewState;
            }
            if (_currentMercenary.Grade.Value != _mercenaryGrade)
            {
                _mercenaryGrade = _currentMercenary.Grade.Value;
                _dialogStateSelection.Item = _container.StatsController;
                _container.StateGroup.State = LevelUpViewState;
            }
        }

        // PORTED_RVA: 0x52c2d84
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x52c2d94
        private void OnCloseButtonClickHandler()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            Hide();
        }

        // PORTED_RVA: 0x52c2e04
        protected override void OnDispose()
        {
            base.OnDispose();
            _container.CloseButton.onClick.RemoveListener(OnCloseButtonClickHandler);
            _manager.Player.NewMercenaries.CollectionUpdated -= NewMercenariesOnCollectionUpdated;
            _container.StatsController.OnConfirmed -= OnStatsConfirmed;
            _container.BuyButton.onClick.RemoveListener(OnBuyResourceClickHandler);
            _container.GradeUpController.Dispose();
            _container.LevelUpController.Dispose();
            _container.StatsController.Dispose();
        }

        // PORTED_RVA: 0x52c3030
        protected override global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<bool, object>> GetResult()
        {
            return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Default<global::System.ValueTuple<bool, object>>();
        }

        // PORTED_RVA: 0x52c30c4
        public MercenaryLevelUpDialog() { }
    }
}
