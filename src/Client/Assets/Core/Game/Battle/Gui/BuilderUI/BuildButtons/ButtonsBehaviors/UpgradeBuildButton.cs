// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors.UpgradeBuildButton
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Builder.Grade;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors
{
    public class UpgradeBuildButton : BaseBuildButtonController
    {
        private PriceBuildButtonContainer _upgradeContainer;
        private bool _checked;

        // PORTED_RVA: 0x4cc6360
        public override void Init(GameManager manager, BuilderController builderController, BuildButtonsViewModel viewModel)
        {
            base.Init(manager, builderController, viewModel);
            CompareStates.Add(BuildButtons.BuildingEdit);
            _upgradeContainer = (PriceBuildButtonContainer)Container;
            foreach (PriceItemController priceItem in _upgradeContainer.PriceItems)
            {
                priceItem.Init(manager);
            }
        }

        // PORTED_RVA: 0x4cc65bc
        protected override bool Check()
        {
            IGradableBuilding building = (IGradableBuilding)ViewModel.ButtonsState.Item.StructureController.Building;
            if (building.IsBroken)
            {
                return false;
            }

            if (!building.GradableBuildingDescription.GradeUpRequirement.Check(Manager.Player))
            {
                return false;
            }

            return building.NextGradeDescription != null;
        }

        // PORTED_RVA: 0x4cc68ac
        // PORTED_RVA: 0x4cc6b70
        protected override async void OnAttach()
        {
            base.OnAttach();
            var structureController = ViewModel.ButtonsState.Item.StructureController;
            GradableBuilding building = (GradableBuilding)structureController.Building;
            StructureView structureView = structureController.StructureView;
            IGradeDescription nextGradeDescription = building.NextGradeDescription;
            int priceIndex = 0;
            if (nextGradeDescription != null)
            {
                if (structureView.StructureType == StructureType.Foundation || structureView.StructureType == StructureType.Wall)
                {
                    _checked = BuilderController.CheckToUpgradeBuildingInModel(structureView.StructureType) == ECheckBuilding.OK;
                    Container.Icon.SetPreparedColor(_checked ? _upgradeContainer.ActiveColor : _upgradeContainer.InActiveColor);
                }
                else
                {
                    _checked = false;
                    Container.Icon.SetPreparedColor(_upgradeContainer.InActiveColor);
                }

                InventoryStacksPrice price = (InventoryStacksPrice)nextGradeDescription.BuildPrice;
                foreach (KeyValuePair<string, IntPrivate> stack in price.Stacks)
                {
                    _upgradeContainer.PriceItems[priceIndex].Draw(price, stack.Key);
                    priceIndex++;
                }
            }

            while (priceIndex < _upgradeContainer.PriceItems.Count)
            {
                _upgradeContainer.PriceItems[priceIndex].Hide();
                priceIndex++;
            }
        }

        // PORTED_RVA: 0x4cc6950
        // PORTED_RVA: 0x4cc729c
        protected override async IAwaiter<bool> OnButtonClick()
        {
            BuilderStructureControllerBase structureController = ViewModel.ButtonsState.Item.StructureController;
            StructureView structureView = structureController.StructureView;
            IBuilding building = structureController.Building;
            StructureView nextStructureView = structureController.GetNextStructureView();
            CrashlyticsManager.TryUpgradeBuildingLog(structureView, BuilderController.SelectCoords);
            (ECheckBuilding check, IGradableBuilding upgraded) = await BuilderController.TryUpgradeBuildingInModel(structureView.StructureType);
            if (check == ECheckBuilding.OK)
            {
                BuilderController.UpgradeBuilding(structureController);
                BuilderController.LocationModel.BuilderModel.BuilderEventsDispatcher.CallBuildingUpgraded(building, upgraded);
                UpdateState();
                if (structureView.UpgradeSound.Count > 0)
                {
                    Manager.SoundManager.PlaySound(structureView.UpgradeSound[Random.Range(0, structureView.UpgradeSound.Count)]);
                }

                Manager.AnalyticsManager.BuildingUpdradeBuilding(structureView.Name, nextStructureView.Id);
            }
            else
            {
                Manager.SoundManager.PlaySound("sounds_interface_main_click");
                ViewModel.UpgradeStructureFailed?.Invoke(check, nextStructureView);
            }

            return true;
        }

        // PORTED_RVA: 0x4cc6a1c
        public override void Dispose()
        {
            foreach (PriceItemController priceItem in _upgradeContainer.PriceItems)
            {
                priceItem.Dispose();
            }

            base.Dispose();
        }

        // PORTED_RVA: 0x4cc6b68
        public UpgradeBuildButton()
        {
        }
    }
}
