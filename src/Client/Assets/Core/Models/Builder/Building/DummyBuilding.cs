// PORTED_CLASS: Assets.Core.Models.Builder.Building.DummyBuilding
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class DummyBuilding : FurnitureBuilding<DummyBuildingDescription>
    {
        // PORTED_RVA: 0x5eebda8
        public event Action<int> OnGenderChanged;

        // PORTED_RVA: 0x5eebf08
        public event Action<int> OnPoseChanged;

        // PORTED_RVA: 0x5eec068
        public Inventories Inventories { get; }

        // PORTED_RVA: 0x5eec070
        public int Gender { get; private set; }

        // PORTED_RVA: 0x5eec080
        public int Pose { get; private set; }

        // PORTED_RVA: 0x5eec090
        public Dictionary<string, string> Skins { get; private set; }

        // PORTED_RVA: 0x5eec0a8
        public DummyBuilding(string id, EntityContext context, DummyBuildingDescription description, ITsNow now, IDictionary<string, object> initNode)
            : base(id, context, description, initNode)
        {
            bool owned = context.Player.IsPlayerStashesLocation();
            Inventories inventories = new Inventories(this, owned, initNode.TryGetNode("inventories"));
            Inventories = AddProperty("inventories", inventories);
            Inventories.InventoryChanged += OnInventoriesChanged;
            Gender = initNode.GetInt("gender", 0);
            Pose = initNode.GetInt("pose", 1);
            Skins = initNode.GetDictionaryStringString("skins");
        }

        // PORTED_RVA: 0x5eec2cc
        public override void CreationInit()
        {
            string inventoryId = _innerDescription.InventoryId;
            InventoryDescription inventoryDescription = Context.References.Inventories[inventoryId];
            Inventory inventory = new Inventory(this, inventoryId, 0, inventoryDescription, Inventories.Owned, new Dictionary<string, object>());
            Inventories.AddInventory(inventory);
        }

        // PORTED_RVA: 0x5eec3f8
        public override bool CheckNothingInside()
        {
            return Inventories.IsEmpty();
        }

        // PORTED_RVA: 0x5eec410
        public void SetSkins(IDictionary<string, string> skins)
        {
            Skins = new Dictionary<string, string>(skins);
        }

        // PORTED_RVA: 0x5eec494
        public void SetGender(int gender)
        {
            if (Gender != gender)
            {
                Gender = gender;
                OnGenderChanged?.Invoke(gender);
            }
        }

        // PORTED_RVA: 0x5eec4c0
        public void SetPose(int pose)
        {
            if (Pose != pose)
            {
                Pose = pose;
                OnPoseChanged?.Invoke(pose);
            }
        }

        // PORTED_RVA: 0x5eec4ec
        private void OnInventoriesChanged(IInventories inventories)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5eec534
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeRotation(writer);
            writer.NextValue();
            SerializeCoords(writer);
            writer.NextValue();
            writer.WriteKeyValue("inventories", Inventories);
            writer.NextValue();
            writer.WriteKeyValue("gender", Gender);
            writer.NextValue();
            writer.WriteKeyValue("pose", Pose);
            writer.NextValue();
            writer.WriteKeyValue("skins", Skins);
            writer.WriteDictionaryEnd();
        }
    }
}
