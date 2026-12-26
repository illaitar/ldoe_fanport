// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UnlockChestLocationActionView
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
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Unlock;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UnlockChestLocationActionView : UnlockLootObjectLocationActionViewBase<UnlockLootObjectLocationAction, UnlockChestLocationActionViewDescription>
    {
        protected FurnitureStructureController _structureController;
        protected StructureView _structureView;

        // PORTED_RVA: 0x465a77c
        public UnlockChestLocationActionView(GameManager manager, BattleController battleController, UnlockLootObjectLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x465a7ec
        protected override void OnStart()
        {
            _structureController = GetFurnitureController();
            _structureView = Manager.References.FurnitureViews[_structureController.Building.Id];
            if (BattleController.IsHome)
            {
                if (IsUnlocked(_structureController.FurnitureBuilding))
                {
                    LockFurniture();
                }
                ShowDialog();
            }
            else
            {
                base.OnStart();
            }
        }

        // PORTED_RVA: 0x465ab3c
        public virtual void LockFurniture()
        {
            Action.UnlockModel.Lock();
        }

        // PORTED_RVA: 0x465ab60
        public virtual bool IsUnlocked(IFurnitureBuilding furnitureBuilding)
        {
            return Action.UnlockModel.LockedCount == 0;
        }

        // PORTED_RVA: 0x465ab84
        protected override IFollowTarget GetProgressFollowTarget()
        {
            FurnitureStructureController controller = GetFurnitureController();
            return new FollowTransformTarget(controller.Container.UseTransform, true);
        }

        // PORTED_RVA: 0x465ac00
        protected override void FillViewParams()
        {
            UnlockSound = _structureView.UnlockSound;
            LootProgressBarScale = _structureView.LootProgressBarScale;
            LootProgressBarOffset = _structureView.LootProgressBarOffset;
        }

        // PORTED_RVA: 0x465ac58
        protected virtual void ShowDialog()
        {
            InventoryStackView stackView = Manager.References.InventoryStackViews[_structureController.Building.Description.Id];
            Dictionary<string, object> dialogParams = new Dictionary<string, object>();
            dialogParams.Add("furniture_structure_controller", _structureController);
            dialogParams.Add("inventories", GetInventories());
            dialogParams.Add("title_icon", _structureView.LootTitleSprite);
            dialogParams.Add("title_label", LocalizationManager.GetTermTranslation(stackView.Name));
            dialogParams.Add("loot_source", _structureView.AnalyticsTag);
            dialogParams.Add("info_dialog_description", Manager.References.GetInfoDialogDescription(_structureController.Building.Description.InfoDialogId));

            string inventoriesId;
            if (_structureController.Building.Description is PlayerInventoryStorageBuildingDescription playerStorage)
            {
                inventoriesId = playerStorage.InventoryId;
            }
            else if (_structureController.Building.Description is ContainerFurnitureBuildingDescription containerDescription)
            {
                inventoriesId = containerDescription.Inventory;
            }
            else
            {
                inventoriesId = _structureController.Building.Description.Id;
            }

            dialogParams.Add("inventories_id", inventoriesId);
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(ViewDescription.LootDialogId, dialogParams));
            if (!string.IsNullOrEmpty(_structureView.LootSound))
            {
                Manager.SoundManager.PlaySound(_structureView.LootSound);
            }
        }

        // PORTED_RVA: 0x465b3d0
        protected virtual IInventories GetInventories()
        {
            return ((IContainerFurnitureBuilding)_structureController.Building).Inventories;
        }

        // PORTED_RVA: 0x465a990
        private FurnitureStructureController GetFurnitureController()
        {
            IBuilding building = (IBuilding)Action.Target;
            return (FurnitureStructureController)BattleController.BuilderController.GetBuildingController(building, building.X, building.Y);
        }

        // PORTED_RVA: 0x465b4c0
        protected override void OnUnlocked()
        {
            ShowDialog();
        }
    }
}
