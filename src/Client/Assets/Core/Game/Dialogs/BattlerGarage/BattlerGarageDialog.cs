// PORTED_CLASS: Assets.Core.Game.Dialogs.BattlerGarage.BattlerGarageDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Manager.ModelViews;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using I2.Loc;
using Models.Model.Battler.Transport;
using Models.Model.Battler.Transport.Data;
using UnityEngine;
using UnityEngine.EventSystems;

using Extensions;

namespace Assets.Core.Game.Dialogs.BattlerGarage
{
    public class BattlerGarageDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public BattlerGarageDialogContainer Container;
        private BattlerTransportViewModel _battlerGarageViewModel;
        private BattlerGarageViewDescription _viewDescription;
        private string _buildingLevelAmountId;
        private string _buildingLevelTerm;
        private readonly YieldInstruction _levelUpAnimationWait = new WaitForSeconds(2f);

        // PORTED_RVA: 0x52aac74
        public override string DialogId => "battler_garage";

        // PORTED_RVA: 0x52aacb4
        protected virtual string AppearAnimation => "RewardNotify_Show";

        // PORTED_RVA: 0x52aacf4
        protected virtual string HideAnimation => "RewardNotify_Hide";

        // PORTED_RVA: 0x52aad34
        protected override void OnInit()
        {
            _battlerGarageViewModel = new BattlerTransportViewModel(Manager);
            _viewDescription = _battlerGarageViewModel.ViewDescription;
            Container.BattlerTransportListController.Init(Manager, _battlerGarageViewModel);
            Container.BattlerTransportViewController.Init(Manager, _battlerGarageViewModel);
            Container.ModulesController.Init(Manager, _battlerGarageViewModel);
            Container.ShortStatController.Init(Manager, _battlerGarageViewModel);
            Container.FullStatController.Init(Manager, _battlerGarageViewModel);
            Container.CollectionController.Init(Manager, _battlerGarageViewModel);
            Container.CollectionController.OnLevelUp += OnLevelUp;
            Container.BuyButton.onClick.AddListener(OnBuyButtonClicked);
            Container.CloseButton.onClick.AddListener(CloseDialog);
            Container.FullStatButton.onClick.AddListener(OnFullStatButtonClickHandler);
            Container.FullStatCloseButton.onClick.AddListener(OnFullStatCloseButtonClickHandler);
            Manager.Player.NewMercenaries.TransportUpdated += OnBattlerTransportCollectionUpdated;
            _battlerGarageViewModel.TransportSelection.Selected += BattlerTransportOnSelected;
        }

        // PORTED_RVA: 0x52ac278
        protected override void OnDispose()
        {
            Container.CollectionController.OnLevelUp -= OnLevelUp;
            Container.BuyButton.onClick.RemoveListener(OnBuyButtonClicked);
            Container.CloseButton.onClick.RemoveListener(CloseDialog);
            Container.FullStatButton.onClick.RemoveListener(OnFullStatButtonClickHandler);
            Container.FullStatCloseButton.onClick.RemoveListener(OnFullStatCloseButtonClickHandler);
            Manager.Player.NewMercenaries.TransportUpdated -= OnBattlerTransportCollectionUpdated;
            _battlerGarageViewModel.TransportSelection.Selected -= BattlerTransportOnSelected;
            StopAllCoroutines();
            Container.LevelUpAnimation.Stop();
            Container.BattlerTransportListController.Dispose();
            Container.BattlerTransportViewController.Dispose();
            Container.ModulesController.Dispose();
            Container.ShortStatController.Dispose();
            Container.FullStatController.Dispose();
            Container.CollectionController.Dispose();
        }

        // PORTED_RVA: 0x52ac6d0
        private void OnLevelUp()
        {
            StopAllCoroutines();
            Container.LevelUpAnimation.Stop();
            StartCoroutine(LevelUp());
        }

        // PORTED_RVA: 0x52ac718
        private IEnumerator LevelUp()
        {
            Container.LevelUpAnimation.Play(AppearAnimation);
            yield return _levelUpAnimationWait;
            Container.LevelUpAnimation.Play(HideAnimation);
        }

        // PORTED_RVA: 0x52ac7ac
        private void OnFullStatCloseButtonClickHandler()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            Container.FullStatsStateGroup.State = 0;
        }

        // PORTED_RVA: 0x52ac828
        private void OnFullStatButtonClickHandler()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            Container.FullStatsStateGroup.State = 1;
        }

        // PORTED_RVA: 0x52ac8a4
        private void OnBattlerTransportCollectionUpdated()
        {
            NewMercenaryTransportDescription selected = _battlerGarageViewModel.TransportSelection.Item;
            if (selected == null)
            {
                return;
            }

            UpdateView(selected);
        }

        // PORTED_RVA: 0x52ac940
        private void SelectFirstTransport()
        {
            foreach (IBattlerTransportDescription transportDesc in BattlerTransportDescription.Enum)
            {
                if (Manager.References.NewMercenariesDescription.Transports.TryGetValue(transportDesc.Id, out NewMercenaryTransportDescription clientDesc))
                {
                    _battlerGarageViewModel.TransportSelection.Item = clientDesc;
                    break;
                }
            }
        }

        // PORTED_RVA: 0x52acd44
        private void UpdateMercenaryModelRarityBackground(NewMercenaryTransportDescription description)
        {
            Container.RarityState.State = description.Rarity;
        }

        // PORTED_RVA: 0x52acd74
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x52acd8c
        private void BattlerTransportOnSelected(
            Selection<NewMercenaryTransportDescription> self,
            NewMercenaryTransportDescription olditem,
            NewMercenaryTransportDescription newitem)
        {
            UpdateView(newitem);
        }

        // PORTED_RVA: 0x52ac918
        private void UpdateView(NewMercenaryTransportDescription newitem)
        {
            UpdateCurrentTransport(newitem);
            UpdateMercenaryModelRarityBackground(newitem);
        }

        // PORTED_RVA: 0x52acdb8
        private void UpdateCurrentTransport(NewMercenaryTransportDescription transportDescription)
        {
            IEither<IValue, IBattlerTransport> gettingTransport = Manager.Player.NewMercenaries.Transports.Get(transportDescription.Id);
            UpdateCurrentLevel(gettingTransport, transportDescription);
            UpdateGearScore(gettingTransport, transportDescription);
            Container.CurrentTransportNameLabel.SetTerm(transportDescription.Name);
        }

        // PORTED_RVA: 0x52ad20c
        private void UpdateGearScore(
            IEither<IValue, IBattlerTransport> gettingTransport,
            NewMercenaryTransportDescription transportDescription)
        {
            int gs = 0;
            if (BattlerTransportDescription.Enum.TryFromId(transportDescription.Id, out IBattlerTransportDescription modelDesc))
            {
                gs = modelDesc.Grades.Length == 0 ? 0 : (int)modelDesc.Grades[0].GearScore;
            }

            if (gettingTransport.IsRight)
            {
                IBattlerTransport transport = gettingTransport.AsRight;
                gs = (int)transport.Description.Grades[transport.Grade.Value].GearScore;
            }

            Container.GearScoreLabel.text = gs.ToString();
        }

        // PORTED_RVA: 0x52ace4c
        private void UpdateCurrentLevel(
            IEither<IValue, IBattlerTransport> gettingTransport,
            NewMercenaryTransportDescription transportDescription)
        {
            int maxLevel = 0;
            int currentLevel = 1;
            if (BattlerTransportDescription.Enum.TryFromId(transportDescription.Id, out IBattlerTransportDescription modelDesc))
            {
                maxLevel = Math.Max(0, modelDesc.Grades.Length);
                currentLevel = maxLevel > 0 ? 1 : maxLevel;
            }

            if (gettingTransport.IsRight)
            {
                int grade = gettingTransport.AsRight.Grade.Value;
                currentLevel = grade + 1 < maxLevel ? grade + 1 : maxLevel;
            }

            string text = string.Format(LocalizationManager.GetTranslation(_viewDescription.LevelTerm, true), currentLevel, maxLevel);
            Container.ExperienceLabel.text = text;
        }

        // PORTED_RVA: 0x52ad654
        protected override void OnShow()
        {
            SetActiveCameraDrag(false);
            Container.Root.SetActive(true);
            UpdateParams();
            UpdateDialogTitle();
            SelectFirstTransport();
            _viewDescription.OnShowReward.Award(Manager.Player, Manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x52ad784
        private void UpdateParams()
        {
            _buildingLevelAmountId = GetParam<string>("building_level_amount_id");
            _buildingLevelTerm = GetParam<string>("building_level_term");
        }

        // PORTED_RVA: 0x52ad838
        private void UpdateDialogTitle()
        {
            double level = Manager.References.Amounts[_buildingLevelAmountId].Amount.Generate(Manager.Player);
            Container.BuildingLevelLabel.text = string.Format(LocalizationManager.GetTermTranslation(_buildingLevelTerm, true), level.ToString());
        }

        // PORTED_RVA: 0x52ada50
        protected override void OnHide()
        {
            Container.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x52ada78
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x52ada80
        private void OnBuyButtonClicked()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            Dictionary<string, object> param = new Dictionary<string, object>
            {
                ["category"] = _viewDescription.ShopCategoryIdToBuyTransport,
                ["action"] = (Action)(() =>
                {
                    Dictionary<string, object> dialogParam = new Dictionary<string, object>
                    {
                        ["building_level_amount_id"] = _buildingLevelAmountId,
                        ["building_level_term"] = _buildingLevelTerm
                    };
                    Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("battler_garage", dialogParam));
                })
            };
            Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", param);
        }

        // PORTED_RVA: 0x52adc2c
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x52adc34
        public BattlerGarageDialog()
        {
        }
    }
}
