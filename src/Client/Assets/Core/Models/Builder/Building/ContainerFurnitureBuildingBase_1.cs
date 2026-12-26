// PORTED_CLASS: Assets.Core.Models.Builder.Building.ContainerFurnitureBuildingBase`1
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Location;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Unlock;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class ContainerFurnitureBuildingBase<T> : FurnitureBuilding<T>, IContainerFurnitureBuilding, IFurnitureBuilding, IBuilding, IEntity, IModel, ISerializableObject, IIdentified, ILocationObject, IUIdentified where T : IContainerFurnitureBuildingDescription
    {
        private readonly UnlockModel _unlockModel;
        private IInventories _inventories;
        private string _colorId;

        // PORTED_RVA: 0x82a3f98
        public IInventoryCell SelectedCell { get; private set; }

        // PORTED_RVA: 0x82a3fa8
        public IInventories Inventories => _inventories;

        // PORTED_RVA: 0x82a3fb0
        public UnlockModel UnlockModel => _unlockModel;

        // PORTED_RVA: 0x82a3fb8
        public string ColorId => _colorId;

        // PORTED_RVA: 0x82a3fc0
        protected ContainerFurnitureBuildingBase(string id, EntityContext context, T description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, initNode)
        {
            bool owned = context.Player.IsPlayerStashesLocation();
            Inventories inventories = new Inventories(this, owned, initNode.TryGetNode("inventories"));
            _inventories = AddProperty("inventories", inventories);
            _inventories.InventoryChanged += OnInventoriesChanged;
            UnlockModel unlockModel = new UnlockModel(Context, description.LockDescriptions, initNode.TryGetNode("unlock"));
            _unlockModel = AddProperty("unlock", unlockModel);
            _unlockModel.OnChanged += OnUnlockModelChanged;
            string colorId = initNode.GetString("color_id", string.Empty);
            if (string.IsNullOrEmpty(colorId))
            {
                colorId = description.DefaultColorId;
            }

            _colorId = colorId;
        }

        // PORTED_RVA: 0x82a43f0
        public override void CreationInit()
        {
            string inventoryId = _innerDescription.Inventory;
            InventoryDescription inventoryDescription = References.Instance.Inventories[inventoryId];
            Inventory inventory = new Inventory(this, inventoryId, 0, inventoryDescription, _inventories.Owned, new Dictionary<string, object>());
            _inventories.AddInventory(inventory);
        }

        // PORTED_RVA: 0x82a44a4
        private Inventory AddInventory(IEntity entity, string inventoryId)
        {
            InventoryDescription inventoryDescription = References.Instance.Inventories[inventoryId];
            Inventory inventory = new Inventory(entity, inventoryId, 0, inventoryDescription, _inventories.Owned, new Dictionary<string, object>());
            _inventories.AddInventory(inventory);
            return inventory;
        }

        // PORTED_RVA: 0x82a46c0
        public virtual void BuyColor(IEntity entity, string colorId)
        {
            DomainSpecificLanguage.Price.IPrice price = _innerDescription.PaintPrices[colorId];
            if (!price.Check(entity))
            {
                return;
            }

            price.Pay(entity);
            _colorId = colorId;
            CallChanged();
        }

        // PORTED_RVA: 0x82a48d0
        public void InitColor(ContainerBuildingFurnitureLocationDescription furnitureLocationDescription)
        {
            if (string.IsNullOrEmpty(furnitureLocationDescription.ColorId))
            {
                return;
            }

            _colorId = furnitureLocationDescription.ColorId;
        }

        // PORTED_RVA: 0x82a491c
        private void OnInventoriesChanged(IInventories inventories)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x82a4938
        private void OnUnlockModelChanged(bool state)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x82a4954
        public override bool CheckNothingInside()
        {
            return _inventories.OccupiedCellsCount() == 0;
        }

        // PORTED_RVA: 0x82a4a04
        public IContainerFurnitureBuildingDescription GetContainerDescription()
        {
            return _innerDescription;
        }

        // PORTED_RVA: 0x82a4a18
        protected void SetAdditionalCells(int value)
        {
            _inventories.SetAdditionalItemInCell(value);
        }

        // PORTED_RVA: 0x82a4ac4
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeContainerFurniture(writer);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x82a4be8
        public void ExchangeInventories(IInventories newInventories)
        {
            _inventories.InventoryChanged -= OnInventoriesChanged;
            _inventories = SetProperty("inventories", newInventories);
            _inventories.InventoryChanged += OnInventoriesChanged;
        }

        // PORTED_RVA: 0x82a4dc8
        public void MigrateColorFromBuilding(IContainerFurnitureBuilding gradableContainer)
        {
            _colorId = gradableContainer.ColorId;
            CallChanged();
        }

        // PORTED_RVA: 0x82a4e9c
        public void ReplaceInventoryTo(string inventoryId)
        {
            List<IInventoryCell> oldCells = _inventories.Cells.ToList();
            _inventories.RemoveInventories();
            AddInventory(this, inventoryId);
            List<IInventoryCell> newCells = _inventories.Cells.ToList();
            if (newCells.Count < oldCells.Count)
            {
                List<IInventoryStack> stacks = oldCells.Where(cell => !cell.IsEmpty()).Select(cell => cell.Stack).ToList();
                for (int i = 0; i < newCells.Count; i++)
                {
                    if (i >= stacks.Count)
                    {
                        return;
                    }

                    newCells[i].Add(stacks[i]);
                }
            }
            else
            {
                for (int i = 0; i < newCells.Count; i++)
                {
                    if (i >= oldCells.Count)
                    {
                        return;
                    }

                    if (!oldCells[i].IsEmpty())
                    {
                        newCells[i].Add(oldCells[i].Stack);
                    }
                }
            }
        }

        // PORTED_RVA: 0x82a55f4
        public void SetSelectedCell(IInventoryCell cell)
        {
            SelectedCell = cell;
        }

        // PORTED_RVA: 0x82a55fc
        public void ClearSelectedCell()
        {
            SelectedCell = null;
        }

        // PORTED_RVA: 0x82a5608
        protected void SerializeContainerFurniture(ISerializeWriter writer)
        {
            SerializeRotation(writer);
            writer.NextValue();
            SerializeCoords(writer);
            writer.NextValue();
            writer.WriteKeyValue("color_id", _colorId);
            writer.NextValue();
            writer.WriteKeyValue("unlock", _unlockModel);
            writer.NextValue();
            writer.WriteKeyValue("inventories", _inventories);
            SerializeProperty(writer);
        }

        // PORTED_RVA: 0x82a59a0
        protected virtual void SerializeProperty(ISerializeWriter writer)
        {
        }
    }
}
