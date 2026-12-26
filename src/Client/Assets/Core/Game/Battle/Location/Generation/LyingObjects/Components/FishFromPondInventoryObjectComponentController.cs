// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.FishFromPondInventoryObjectComponentController
using System.Collections.Generic;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class FishFromPondInventoryObjectComponentController : LocationObjectModelComponentController<FishFromPondInventoryObjectComponentDescription>
    {
        private IFishingPlaceContainer _container;
        private IInventories _inventories;

        // PORTED_RVA: 0x4b0bd80
        public FishFromPondInventoryObjectComponentController(
            BattleContext context,
            ILocationObjectContainer container,
            LocationObjectModel locationObject,
            FishFromPondInventoryObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (IFishingPlaceContainer)container;
        }

        // PORTED_RVA: 0x4b0be60
        protected override void OnInit()
        {
            _inventories = _locationObject.GetInventory(_context.LocationModel);
            if (_inventories == null)
            {
                return;
            }

            _inventories.InventoryChanged += OnInventoryChanged;
            _container.SfxFishController.Init(GameManager.Instance);
            OnInventoryChanged(_inventories);
        }

        // PORTED_RVA: 0x4b0c054
        private void OnInventoryChanged(IInventories inventories)
        {
            List<FishData> fishes = new List<FishData>();
            foreach (IInventory inventory in _inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack.GetAmount() != 0 && cell.Stack.Type == "fish")
                    {
                        for (int i = 0; i < cell.Stack.GetAmount(); i++)
                        {
                            string poolItemId = _context.References.InventoryStackViews[cell.Stack.Id].PoolItemId;
                            bool isMobile = ((FishInventoryStack)cell.Stack).FishDescription.IsMobile;
                            fishes.Add(new FishData(poolItemId, isMobile));
                        }
                    }
                }
            }

            if (_context.LocationModel.CheckTrigger(ComponentDescription.Trigger))
            {
                _container.SfxFishController.SetDeadFishCount(fishes);
            }
            else
            {
                _container.SfxFishController.SetAliveFishCount(fishes);
            }
        }

        // PORTED_RVA: 0x4b0cc14
        protected override void OnDispose()
        {
            if (_inventories == null)
            {
                return;
            }

            _container.SfxFishController.Dispose();
            _inventories.InventoryChanged -= OnInventoryChanged;
        }
    }
}
