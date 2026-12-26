// PORTED_CLASS: Assets.Core.Models.InventoryModels.SyncSynchronization.SyncSynchronizerHelper
using System;
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.SyncSynchronization.InventoryStackPresenters;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Pets;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.InventoryModels.SyncSynchronization
{
    public static class SyncSynchronizerHelper
    {
        // PORTED_RVA: 0x5d6bcd8
        public static IEnumerable<IInventories> GetEquipInventories(EntityContext context)
        {
            if (context.Player.Character == null)
            {
                yield break;
            }
            foreach (IInventories inventory in GetCharacterInventories(context, context.Player.Character))
            {
                yield return inventory;
            }
        }

        // PORTED_RVA: 0x5d6bd8c
        public static IEnumerable<IInventories> GetInventoriesInLocations(EntityContext context)
        {
            foreach (LocationModel location in context.ExistLocations)
            {
                foreach (IInventories inventory in GetInventoriesInLocation(context, location))
                {
                    yield return inventory;
                }
            }
        }

        // PORTED_RVA: 0x5d6ab98
        public static IEnumerable<IInventories> GetPlayerInventories(EntityContext context, Func<string, bool> checkPlayerInventories)
        {
            foreach (KeyValuePair<string, IInventories> pair in context.Player.PlayerInventories)
            {
                if (checkPlayerInventories(pair.Key))
                {
                    yield return pair.Value;
                }
            }
        }

        // PORTED_RVA: 0x5d6be74
        private static IEnumerable<IInventories> GetCharacterInventories(EntityContext context, CharacterModel character)
        {
            yield return character.Inventories;
            yield return character.Equip;
        }

        // PORTED_RVA: 0x5d6bf28
        public static IEnumerable<IInventories> GetInventoriesInLocation(EntityContext context, LocationModel location)
        {
            foreach (CharacterModel character in location.Characters.GetTaggedCharacters("player"))
            {
                foreach (IInventories inventory in GetCharacterInventories(context, character))
                {
                    yield return inventory;
                }
            }
            foreach (IFurnitureBuilding building in location.BuilderModel.Furnitures.Values)
            {
                if (building is IContainerFurnitureBuilding container)
                {
                    yield return container.Inventories;
                }
            }
        }

        // PORTED_RVA: 0x5d6b214
        public static IEnumerable<IInventoryStackPresenter> GetEquippedStacks(EntityContext context, Func<string, bool> checkStack)
        {
            if (context.Player.Character == null)
            {
                yield break;
            }
            foreach ((IInventoryStack stack, IInventories inventories) in GetCheckedStacksInCharacter(context.Player.Character, checkStack))
            {
                yield return new SimpleInventoryStackPresenter(stack, inventories, "player", string.Empty);
            }
        }

        // PORTED_RVA: 0x5d6b2b0
        public static IEnumerable<IInventoryStackPresenter> GetStacksInLocations(EntityContext context, Func<string, bool> checkStack)
        {
            foreach (LocationModel location in context.ExistLocations)
            {
                foreach (IInventoryStackPresenter presenter in GetStacksInLocation(context, location, checkStack))
                {
                    yield return presenter;
                }
            }
        }

        // PORTED_RVA: 0x5d6b34c
        public static IEnumerable<IInventoryStackPresenter> GetStacksInLocationsWorkbenches(EntityContext context, Func<string, bool> checkStack)
        {
            foreach (LocationModel location in context.ExistLocations)
            {
                foreach (IFurnitureBuilding building in location.BuilderModel.Furnitures.Values)
                {
                    if (building is WorkbenchFurnitureBuilding workbenchBuilding)
                    {
                        foreach (IInventories inventories in workbenchBuilding.Workbench.AllInventories)
                        {
                            foreach (IInventoryStack stack in GetCheckedInventoryStacks(checkStack, inventories.Stacks))
                            {
                                yield return new SimpleInventoryStackPresenter(stack, inventories, "workbenches", workbenchBuilding.Workbench.Description.Id);
                            }
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x5d6b520
        public static IEnumerable<IInventoryStackPresenter> GetStacksInLocationsBuilderCollections(EntityContext context, Func<string, bool> checkStack)
        {
            foreach (LocationModel location in context.ExistLocations)
            {
                foreach (IInventoryStackPresenter presenter in GetInLocationBuilderCollections(context, location, checkStack))
                {
                    yield return presenter;
                }
            }
        }

        // PORTED_RVA: 0x5d6b3e8
        public static IEnumerable<IInventoryStackPresenter> GetStacksInPlayerInventories(EntityContext context, Func<string, bool> checkStack)
        {
            foreach (KeyValuePair<string, IInventories> pair in context.Player.PlayerInventories)
            {
                foreach (IInventoryStack stack in GetCheckedInventoryStacks(checkStack, pair.Value.Stacks))
                {
                    yield return new SimpleInventoryStackPresenter(stack, pair.Value, "player_inventories", pair.Key);
                }
            }
        }

        // PORTED_RVA: 0x5d6b6f4
        public static IEnumerable<IInventoryStackPresenter> GetStacksInPlayerWorkbenches(EntityContext context, Func<string, bool> checkStack)
        {
            foreach (KeyValuePair<string, IWorkbench> pair in context.Player.PlayerWorkbenches)
            {
                foreach (IInventories inventories in pair.Value.AllInventories)
                {
                    foreach (IInventoryStack stack in GetCheckedInventoryStacks(checkStack, inventories.Stacks))
                    {
                        yield return new SimpleInventoryStackPresenter(stack, inventories, "player_workbenches", pair.Value.Description.Id);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5d6b658
        public static IEnumerable<IInventoryStackPresenter> GetStacksInPlayerCollections(EntityContext context, Func<string, bool> checkStack)
        {
            foreach (IBuildingCollection collection in context.Player.Collections)
            {
                foreach (IInventoryStackPresenter presenter in InventoryStacksFromCollection(context, checkStack, collection))
                {
                    yield return presenter;
                }
            }
        }

        // PORTED_RVA: 0x5d6b484
        public static IEnumerable<IInventoryStackPresenter> GetStacksInInbox(EntityContext context, Func<string, bool> checkStack)
        {
            foreach (IShopInboxItem item in context.Player.ShopInbox.Items)
            {
                if (checkStack(item.Description.StackId))
                {
                    yield return new InboxItemInventoryStackPresenter(context, item);
                }
            }
        }

        // PORTED_RVA: 0x5d6c198
        private static IEnumerable<(IInventoryStack, IInventories)> GetCheckedStacksInCharacter(CharacterModel character, Func<string, bool> checkStack)
        {
            foreach (IInventoryStack stack in GetCheckedInventoryStacks(checkStack, character.Inventories.Stacks))
            {
                yield return (stack, character.Inventories);
            }
            foreach (IInventoryStack stack in GetCheckedInventoryStacks(checkStack, character.Equip.Stacks))
            {
                yield return (stack, character.Equip);
            }
        }

        // PORTED_RVA: 0x5d6c268
        private static IEnumerable<IInventoryStack> GetCheckedInventoryStacks(Func<string, bool> checkStack, IEnumerable<IInventoryStack> inventoriesStacks)
        {
            foreach (IInventoryStack stack in inventoriesStacks)
            {
                if (checkStack(stack.Id))
                {
                    yield return stack;
                }
            }
        }

        // PORTED_RVA: 0x5d6b790
        public static IEnumerable<IInventoryStackPresenter> GetStacksInDogsInventories(EntityContext context, Func<string, bool> checkStack)
        {
            foreach (KeyValuePair<string, DogCharacterInfo> pair in context.Player.DogsModel.DogCharacterInfos)
            {
                foreach ((IInventoryStack stack, IInventories inventories) in GetCheckedStacksInCharacter(pair.Value.CharacterModel, checkStack))
                {
                    yield return new SimpleInventoryStackPresenter(stack, inventories, "dead_player", string.Empty);
                }
            }
        }

        // PORTED_RVA: 0x5d6c36c
        private static IEnumerable<IInventoryStackPresenter> GetStacksInLocation(EntityContext context, LocationModel location, Func<string, bool> checkStack)
        {
            foreach (CharacterModel character in location.Characters.GetTaggedCharacters("player"))
            {
                foreach ((IInventoryStack stack, IInventories inventories) in GetCheckedStacksInCharacter(character, checkStack))
                {
                    yield return new SimpleInventoryStackPresenter(stack, inventories, "dead_player", string.Empty);
                }
            }
            foreach (LootObjectModel lootObject in location.LootObjects)
            {
                foreach (IInventoryStack stack in GetCheckedInventoryStacks(checkStack, lootObject.Inventories.Stacks))
                {
                    yield return new SimpleInventoryStackPresenter(stack, lootObject.Inventories, "loot_objects", lootObject.Id);
                }
            }
            foreach (IFurnitureBuilding building in location.BuilderModel.Furnitures.Values)
            {
                if (building is IContainerFurnitureBuilding container)
                {
                    foreach (IInventoryStack stack in GetCheckedInventoryStacks(checkStack, container.Inventories.Stacks))
                    {
                        yield return new SimpleInventoryStackPresenter(stack, container.Inventories, "containers", container.Id);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5d6c43c
        private static IEnumerable<IInventoryStackPresenter> GetInLocationBuilderCollections(EntityContext context, LocationModel location, Func<string, bool> checkStack)
        {
            foreach (IFurnitureBuilding building in location.BuilderModel.Furnitures.Values)
            {
                if (building is CollectionFurnitureBuilding collectionBuilding)
                {
                    foreach (IInventoryStackPresenter presenter in InventoryStacksFromCollection(context, checkStack, collectionBuilding.Collection))
                    {
                        yield return presenter;
                    }
                }
            }
        }

        // PORTED_RVA: 0x5d6c520
        private static IEnumerable<IInventoryStackPresenter> InventoryStacksFromCollection(EntityContext context, Func<string, bool> checkStack, IBuildingCollection collection)
        {
            if (collection.IsCompleted)
            {
                yield break;
            }
            foreach (KeyValuePair<string, IntPrivate> pair in collection.Amounts)
            {
                if (checkStack(pair.Key))
                {
                    yield return new BuilderCollectionInventoryStackPresenter(context, collection, pair.Key);
                }
            }
        }

        // PORTED_RVA: 0x5d6b5bc
        public static IEnumerable<IInventoryStackPresenter> GetStacksInTransport(EntityContext context, Func<string, bool> checkStack)
        {
            foreach (KeyValuePair<string, TransportDescription> pair in context.References.Transport)
            {
                TransportModel transport = context.Player.Transport.Get<TransportModel>(pair.Key);
                if (transport != null)
                {
                    foreach (IInventoryStack stack in GetCheckedInventoryStacks(checkStack, transport.Inventories.Stacks))
                    {
                        yield return new SimpleInventoryStackPresenter(stack, transport.Inventories, "transport", transport.Id);
                    }
                    foreach (IInventoryStack stack in GetCheckedInventoryStacks(checkStack, transport.DragBoxInventories.Stacks))
                    {
                        yield return new SimpleInventoryStackPresenter(stack, transport.DragBoxInventories, "transport", transport.Id);
                    }
                }
            }
        }
    }
}
