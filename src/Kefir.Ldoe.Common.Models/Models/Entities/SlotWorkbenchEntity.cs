// PORTED_CLASS: Models.Entities.SlotWorkbenchEntity
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.References;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Strategy;
using Models.Collection;
using Models.Model.CharacterDescription;
using Models.Model.DescribedLong;
using Models.Model.Inventories;
using Models.Model.Inventory;
using Models.Model.InventoryInfoAgents;
using Models.Model.ItemsCollection;
using Models.Model.WorkbenchDescription;

namespace Models.Entities
{
    public class SlotWorkbenchEntity : Entity<IEntityDescription>, ISlotWorkbenchEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        // PORTED_RVA: 0x8c2e6fc
        public ISelectedModel<ICharacterDescription> Character { get; }

        // PORTED_RVA: 0x8c2e704
        public IInventories Inventories { get; }

        // PORTED_RVA: 0x8c2e70c
        public IInventoryInfoAgents InventoryInfoAgents { get; }

        // PORTED_RVA: 0x8c2e714
        public IModels<IDescribedLong> Longs { get; }

        // PORTED_RVA: 0x8c2e71c
        public IItemsCollections ItemsCollections { get; }

        // PORTED_RVA: 0x8c2c24c
        public SlotWorkbenchEntity(string id, IEntityDescription description, IEntityContext context, ICharacterDescription characterDescription) : base(id, description, context)
        {
            IReferences references = context.References;
            Framework.Legacy.Core.Collection.IReadOnlyCollection<ICharacterDescription> characters = references.Get<ICharacterDescription>("characters");
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IInventoryDescription> inventories = references.Get<IInventoryDescription>("inventories");
            Framework.Legacy.Core.Collection.IReadOnlyCollection<ILongDescription> longs = references.Get<ILongDescription>("longs");
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IItemsCollectionDescription> selfItemsCollections = references.Get<IItemsCollectionDescription>("self_items_collections");

            EmptyStrategy emptyStrategy = new EmptyStrategy();
            AllKeysStrategy allKeysStrategy = new AllKeysStrategy();

            Character = AddProperty(new SelectedModel<ICharacterDescription>("d", this, characters));

            ProxyCollection<IInventoryDescription> inventoriesProxy = new ProxyCollection<IInventoryDescription>(inventories, GetProxyInventoriesDescriptionsKeys(characterDescription));
            DefinitionStrategy inventoriesStrategy = new DefinitionStrategy(
                new SimpleDictionaryCollection<IStrategy>(
                    new Dictionary<string, IStrategy>
                    {
                        { "all", allKeysStrategy },
                        { "database", allKeysStrategy },
                        { "client", emptyStrategy },
                        { "client_self", allKeysStrategy },
                        { "client_other", emptyStrategy }
                    }));
            Inventories = AddProperty(new Inventories("inventories", this, inventoriesProxy, inventoriesStrategy));

            InventoryInfoAgents = AddProperty(new InventoryInfoAgents("inventory_info_agents", this));

            ProxyCollection<ILongDescription> longsProxy = new ProxyCollection<ILongDescription>(longs, GetProxyLongsDescriptionsKeys(characterDescription));
            DefinitionStrategy longsStrategy = new DefinitionStrategy(
                new SimpleDictionaryCollection<IStrategy>(
                    new Dictionary<string, IStrategy>
                    {
                        { "all", allKeysStrategy },
                        { "database", allKeysStrategy },
                        { "client", emptyStrategy },
                        { "client_self", allKeysStrategy },
                        { "client_other", emptyStrategy }
                    }));
            Longs = AddProperty(new LazyModels<ILongDescription, IDescribedLong>("longs", this, longsProxy, longsStrategy));

            ProxyCollection<IItemsCollectionDescription> itemsCollectionsProxy = new ProxyCollection<IItemsCollectionDescription>(selfItemsCollections, GetProxyItemsCollectionsDescriptionsKeys(characterDescription));
            DefinitionStrategy itemsCollectionsStrategy = new DefinitionStrategy(
                new SimpleDictionaryCollection<IStrategy>(
                    new Dictionary<string, IStrategy>
                    {
                        { "all", allKeysStrategy },
                        { "database", allKeysStrategy },
                        { "client", emptyStrategy },
                        { "client_self", allKeysStrategy },
                        { "client_other", emptyStrategy }
                    }));
            ItemsCollections = AddProperty(new ItemsCollections("items_collections", this, itemsCollectionsProxy, itemsCollectionsStrategy));
        }

        // PORTED_RVA: 0x8c2cd58
        private IList<string> GetProxyInventoriesDescriptionsKeys(ICharacterDescription characterDescription)
        {
            return GetInventories(characterDescription).Select(inventoryDescription => inventoryDescription.Id).ToList();
        }

        // PORTED_RVA: 0x8c2ce90
        private IList<string> GetProxyLongsDescriptionsKeys(ICharacterDescription characterDescription)
        {
            if (characterDescription.WorkbenchDescription != null)
            {
                return GetWorkbenchProxyLongsDescriptionsKeys(characterDescription.WorkbenchDescription);
            }

            if (characterDescription.TimeFuelWorkbenchDescription != null)
            {
                return GetTimeFuelWorkbenchProxyLongsDescriptionsKeys(characterDescription.TimeFuelWorkbenchDescription);
            }

            return GetConsumableFuelWorkbenchProxyLongsDescriptionsKeys(characterDescription.ConsumableFuelWorkbenchDescription);
        }

        // PORTED_RVA: 0x8c2e048
        private IList<string> GetWorkbenchProxyLongsDescriptionsKeys(IWorkbenchDescription workbenchDescription)
        {
            return new List<string>
            {
                workbenchDescription.Ts.Id
            };
        }

        // PORTED_RVA: 0x8c2dc2c
        private IList<string> GetTimeFuelWorkbenchProxyLongsDescriptionsKeys(ITimeFuelWorkbenchDescription fuelWorkbenchDescription)
        {
            return new List<string>
            {
                fuelWorkbenchDescription.Ts.Id,
                fuelWorkbenchDescription.FuelTs.Id,
                fuelWorkbenchDescription.FuelPeriod.Id
            };
        }

        // PORTED_RVA: 0x8c2d6f4
        private IList<string> GetConsumableFuelWorkbenchProxyLongsDescriptionsKeys(IConsumableFuelWorkbenchDescription fuelWorkbenchDescription)
        {
            return new List<string>
            {
                fuelWorkbenchDescription.Ts.Id,
                fuelWorkbenchDescription.FuelPeriod.Id,
                fuelWorkbenchDescription.FuelTime.Id,
                fuelWorkbenchDescription.ProcessedTime.Id
            };
        }

        // PORTED_RVA: 0x8c2d0b8
        private IList<string> GetProxyItemsCollectionsDescriptionsKeys(ICharacterDescription characterDescription)
        {
            return GetInventories(characterDescription)
                .Select(inventoryDescription => inventoryDescription.LockedCollection)
                .Where(itemsCollectionDescription => itemsCollectionDescription != null)
                .Select(itemsCollectionDescription => itemsCollectionDescription.Id)
                .GroupBy(itemsCollectionDescriptionId => itemsCollectionDescriptionId)
                .Select(group => group.First())
                .ToList();
        }

        // PORTED_RVA: 0x8c2d4f0
        private IEnumerable<IInventoryDescription> GetInventories(ICharacterDescription characterDescription)
        {
            if (characterDescription.WorkbenchDescription != null)
            {
                return GetWorkbenchInventories(characterDescription.WorkbenchDescription);
            }

            if (characterDescription.TimeFuelWorkbenchDescription != null)
            {
                return GetFuelWorkbenchInventories(characterDescription.TimeFuelWorkbenchDescription);
            }

            return GetFuelWorkbenchInventories(characterDescription.ConsumableFuelWorkbenchDescription);
        }

        // PORTED_RVA: 0x8c2e4ec
        private IList<IInventoryDescription> GetWorkbenchInventories(IWorkbenchDescription workbenchDescription)
        {
            return new List<IInventoryDescription>
            {
                workbenchDescription.SourceInventory,
                workbenchDescription.ResultInventory
            };
        }

        // PORTED_RVA: 0x8c2e218
        private IList<IInventoryDescription> GetFuelWorkbenchInventories(IFuelWorkbenchDescription fuelWorkbenchDescription)
        {
            return new List<IInventoryDescription>
            {
                fuelWorkbenchDescription.SourceInventory,
                fuelWorkbenchDescription.ResultInventory,
                fuelWorkbenchDescription.FuelInventory
            };
        }
    }
}
