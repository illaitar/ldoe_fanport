// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.LootWorkbenchLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Unlock;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class LootWorkbenchLocationActionView : UnlockLootObjectLocationActionViewBase<UnlockLootObjectLocationAction, UnlockChestLocationActionViewDescription>
    {
        private BuilderStructureControllerBase _structureController;
        private StructureView _structureView;
        private IInventories _lootInventories;

        private WorkbenchFurnitureBuilding WorkbenchFurniture
        {
            // PORTED_RVA: 0x4632208
            get => (WorkbenchFurnitureBuilding)Action.Target;
        }

        // PORTED_RVA: 0x463228c
        public LootWorkbenchLocationActionView(GameManager manager, BattleController battleController, UnlockLootObjectLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x46322fc
        protected override void OnStart()
        {
            WorkbenchFurnitureBuilding workbenchFurniture = WorkbenchFurniture;
            _structureController = BattleController.BuilderController.GetBuildingController(workbenchFurniture, workbenchFurniture.X, workbenchFurniture.Y);
            _structureView = Manager.References.FurnitureViews[workbenchFurniture.Id];
            if (Action.CurrentStatus == LocationActionStatus.Complete)
            {
                return;
            }
            FillViewParams();
            base.OnStart();
        }

        // PORTED_RVA: 0x4632414
        protected override void FillViewParams()
        {
            UnlockSound = _structureView.UnlockSound;
            LootProgressBarScale = _structureView.LootProgressBarScale;
            LootProgressBarOffset = _structureView.LootProgressBarOffset;
        }

        // PORTED_RVA: 0x463246c
        protected override IFollowTarget GetProgressFollowTarget()
        {
            return new FollowTransformTarget(_structureController.Container.UseTransform, true);
        }

        // PORTED_RVA: 0x46324e4
        protected override void OnUnlocked()
        {
            ShowDialog();
        }

        // PORTED_RVA: 0x46324e8
        private void ShowDialog()
        {
            WorkbenchFurnitureBuilding workbenchFurniture = WorkbenchFurniture;
            InventoryStackView stackView = Manager.References.InventoryStackViews[workbenchFurniture.Description.Id];
            Dictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "inventories", GetInventories(workbenchFurniture) },
                { "title_icon", _structureView.LootTitleSprite },
                { "title_label", LocalizationManager.GetTermTranslation(stackView.Name) },
                { "loot_source", _structureView.AnalyticsTag },
                { "info_dialog_description", Manager.References.GetInfoDialogDescription(workbenchFurniture.Description.InfoDialogId) }
            };
            Manager.Player.Context.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(ViewDescription.LootDialogId, dialogParams));
            if (!string.IsNullOrEmpty(_structureView.LootSound))
            {
                Manager.SoundManager.PlaySound(_structureView.LootSound);
            }
        }

        // PORTED_RVA: 0x4632924
        private IInventories GetInventories(WorkbenchFurnitureBuilding workbenchFurniture)
        {
            if (_lootInventories != null)
            {
                return _lootInventories;
            }

            _lootInventories = new Inventories(workbenchFurniture, false, new Dictionary<string, object>());
            foreach (IInventories inventories in workbenchFurniture.Workbench.AllInventories)
            {
                foreach (IInventory part in inventories.InventoryParts)
                {
                    _lootInventories.AddInventory(part);
                }
            }
            return _lootInventories;
        }
    }
}
