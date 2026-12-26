// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.LocationObjectInventoryComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class LocationObjectInventoryComponentDescription : ObjectComponentDescription
    {
        private const string _defaultPropertyKey = "location_object_default";
        private const string _bucketPropertyKey = "location_object_bucket";
        private const string _filledItemId = "location_object_filled";

        // PORTED_RVA: 0x5fb1a3c
        public string DefaultInventory { get; }

        // PORTED_RVA: 0x5fb1a44
        public string BucketInventory { get; }

        // PORTED_RVA: 0x5fb1a4c
        public string FillReward { get; }

        // PORTED_RVA: 0x5fb1a54
        public LocationObjectInventoryComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DefaultInventory = descrNode.GetString("default_inventory", string.Empty);
            BucketInventory = descrNode.GetString("bucket_inventory", string.Empty);
            FillReward = descrNode.GetString("fill_reward", string.Empty);
        }

        // PORTED_RVA: 0x5fb1b84
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
            BuildInventory(objectModel, _defaultPropertyKey, DefaultInventory, itemNode);
            BuildInventory(objectModel, _bucketPropertyKey, BucketInventory, itemNode);
            SetPropertyId(locationModel, objectModel, _filledItemId);
        }

        // PORTED_RVA: 0x5fb1eb4
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
            locationModel.IntDataItems.Remove(RemovePropertyId(locationModel, objectModel, _filledItemId));
        }

        // PORTED_RVA: 0x5fb1f44
        public IInventories GetDefault(LocationObjectModel objectModel)
        {
            return objectModel.GetProperty<IInventories>(_defaultPropertyKey);
        }

        // PORTED_RVA: 0x5fb1fac
        public IInventories GetBucket(LocationObjectModel objectModel)
        {
            return objectModel.GetProperty<IInventories>(_bucketPropertyKey);
        }

        // PORTED_RVA: 0x5fb2014
        public bool IsFilled(LocationModel locationModel, LocationObjectModel objectModel)
        {
            return GetFilledItem(locationModel, objectModel).GetValue() != 0;
        }

        // PORTED_RVA: 0x5fb2118
        public void MarkFilled(LocationModel locationModel, LocationObjectModel objectModel)
        {
            GetFilledItem(locationModel, objectModel).SetValue(0);
        }

        // PORTED_RVA: 0x5fb2080
        private DataItem<int> GetFilledItem(LocationModel locationModel, LocationObjectModel objectModel)
        {
            return locationModel.IntDataItems.GetItem(GetPropertyId(locationModel, objectModel, _filledItemId), 1);
        }

        // PORTED_RVA: 0x5fb1c48
        private void BuildInventory(LocationObjectModel objectModel, string propertyKey, string inventoryDescriptionId, IDictionary<string, object> itemNode)
        {
            IDictionary<string, object> initNode = itemNode.TryGetNode(propertyKey);
            Inventories inventories = new Inventories(null, true, initNode);
            if (inventories.InventoryParts.Count == 0)
            {
                InventoryDescription description = objectModel.Context.References.Inventories[inventoryDescriptionId];
                inventories.AddInventory(new Inventory(null, inventoryDescriptionId, 0, description, inventories.Owned, EmptyRaw.Default));
            }
            objectModel.SetProperty(propertyKey, inventories);
        }
    }
}
