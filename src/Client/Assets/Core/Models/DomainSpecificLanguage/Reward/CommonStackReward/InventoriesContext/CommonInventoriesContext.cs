// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext.CommonInventoriesContext
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.Users;
using JetBrains.Annotations;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext
{
    public readonly struct CommonInventoriesContext
    {
        // PORTED_RVA: 0x474a9b4
        public InventoriesContextTypes Type { get; }

        // PORTED_RVA: 0x474a9bc
        public EntityContext EntityContext { get; }

        // PORTED_RVA: 0x474a9c4
        [CanBeNull]
        public IInventories Inventories { get; }

        // PORTED_RVA: 0x474a9cc
        [CanBeNull]
        public LootObjectModel LootObjectModel { get; }

        // PORTED_RVA: 0x474a9d4
        public IEntity Entity { get; }

        // PORTED_RVA: 0x474a9dc
        [CanBeNull]
        public IContainerFurnitureBuilding ContainerFurnitureBuilding { get; }

        // PORTED_RVA: 0x474a9e4
        [CanBeNull]
        public IReadOnlyList<IShopInboxItem> InboxItems { get; }

        // PORTED_RVA: 0x474a9ec
        private CommonInventoriesContext(
            InventoriesContextTypes type,
            EntityContext entityContext,
            IInventories inventories,
            LootObjectModel lootObjectModel,
            IEntity entity,
            IContainerFurnitureBuilding containerFurnitureBuilding,
            IReadOnlyList<IShopInboxItem> inboxItems)
        {
            Type = type;
            EntityContext = entityContext;
            Inventories = inventories;
            LootObjectModel = lootObjectModel;
            Entity = entity;
            ContainerFurnitureBuilding = containerFurnitureBuilding;
            InboxItems = inboxItems;
        }

        // PORTED_RVA: 0x474255c
        // PORTED_RVA: 0x474aaf0
        public IEnumerable<InventoryStackContext> GetStacks()
        {
            if (Inventories != null)
            {
                foreach (IInventoryCell cell in Inventories.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        yield return new InventoryStackContext(Inventories, cell, cell.Stack, cell.Stack.Id, cell.Stack.GetAmount());
                    }
                }
            }
            if (InboxItems != null)
            {
                foreach (IShopInboxItem item in InboxItems)
                {
                    yield return new InventoryStackContext(Inventories, null, null, item.Description.StackId, item.Count);
                }
            }
        }

        // PORTED_RVA: 0x4744510
        public static CommonInventoriesContext BuildEntityInventoriesContext(IInventories inventories, IEntity entity)
        {
            return new CommonInventoriesContext(InventoriesContextTypes.EntityInventories, entity.Context, inventories, null, entity, null, null);
        }

        // PORTED_RVA: 0x4746be0
        public static CommonInventoriesContext BuildLocationContainerFurnitureInventoriesContext(EntityContext entityContext, IInventories inventories, IContainerFurnitureBuilding containerFurnitureBuilding)
        {
            return new CommonInventoriesContext(InventoriesContextTypes.LocationContainerFurnitureInventories, entityContext, inventories, null, containerFurnitureBuilding, containerFurnitureBuilding, null);
        }

        // PORTED_RVA: 0x47474e8
        public static CommonInventoriesContext BuildLootObjectInventoriesContext(EntityContext entityContext, IInventories inventories, LootObjectModel lootObjectModel)
        {
            return new CommonInventoriesContext(InventoriesContextTypes.LootObjectInventories, entityContext, inventories, lootObjectModel, lootObjectModel, null, null);
        }

        // PORTED_RVA: 0x4746c28
        public static CommonInventoriesContext BuildLocationWorkbenchFurnitureInventoriesContext(WorkbenchFurnitureBuilding workbench, IInventories inventories, Player player)
        {
            return new CommonInventoriesContext(InventoriesContextTypes.Workbench, player.Context, inventories, null, workbench, null, null);
        }

        // PORTED_RVA: 0x47454b4
        public static CommonInventoriesContext BuildInboxItemsContext(IReadOnlyList<IShopInboxItem> inboxItems, Player player)
        {
            return new CommonInventoriesContext(InventoriesContextTypes.InboxItems, player.Context, null, null, player, null, inboxItems);
        }

        // PORTED_RVA: 0x4743734
        public static CommonInventoriesContext BuildSimpleInventoriesContext(InventoriesContextTypes type, IInventories inventories, Player player)
        {
            return new CommonInventoriesContext(type, player.Context, inventories, null, player, null, null);
        }
    }
}
