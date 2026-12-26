// PORTED_CLASS: Assets.Core.Models.LootObjects.LootObjectModel
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Manager.GameEvents.Data;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.Model;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.ToolFinder;
using Assets.Core.Models.Unlock;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Client.Models.References;
using Extensions;
using LdoeClient.Models.Battle;
using UnityEngine;

namespace Assets.Core.Models.LootObjects
{
    public class LootObjectModel : LocationObjectModel, ILockModel, IModel, ISerializableObject, IGatheredObject, ILocationObject, IUIdentified
    {
        private const string LootId = "loot_";
        private readonly Vector3Property _savedPosition;
        private readonly Vector3Property _savedRotation;
        private readonly ActualProperty<Vector3> _positionProperty;
        private readonly IntProperty _prefabIndexProperty;
        private readonly EntityContext _entityContext;
        private bool _unlocked;
        private IntProperty _amount;
        private IGatheredObject _lastGatheringLock;

#pragma warning disable 0067
        public event Action<bool> OnChanged;
#pragma warning restore 0067
        public event Action<LootObjectModel> OnUnlock;

        // PORTED_RVA: 0x5ccf43c
        public int PrefabIndex => _prefabIndexProperty.Value;

        // PORTED_RVA: 0x5ccf458
        public override Vector3 Position => _positionProperty.Value;

        public Vector3 InitedUsePosition { get; private set; }
        public float InitedRadius { get; private set; }
        public IInventories Inventories { get; private set; }
        public UnlockModel UnlockModel { get; }
        public LootObjectDescription LootDescription { get; }
        public bool IsPlaced { get; private set; }

        // PORTED_RVA: 0x5ccf4cc
        float IGatheredObject.GatheringModifier => _lastGatheringLock.GatheringModifier;

        // PORTED_RVA: 0x5ccf570
        IReward IGatheredObject.CharacterGatheringReward => _lastGatheringLock.CharacterGatheringReward;

        // PORTED_RVA: 0x5ccf614
        IReward IGatheredObject.GatheringReward => _lastGatheringLock.GatheringReward;

        // PORTED_RVA: 0x5ccf6b8
        IToolFinder IGatheredObject.ToolFinder => _lastGatheringLock.ToolFinder;

        // PORTED_RVA: 0x5ccf75c
        IRequirement IGatheredObject.InventoryRequirement => _lastGatheringLock.InventoryRequirement;

        // PORTED_RVA: 0x5ccf800
        bool IGatheredObject.CanBePickUp => _lastGatheringLock.CanBePickUp;

        // PORTED_RVA: 0x5ccf8a4
        bool ILockModel.IsUnlocked => UnlockModel.GetCurrentLockModel().IsUnlocked;

        // PORTED_RVA: 0x5ccf958
        LockDescriptionBase ILockModel.Description => UnlockModel.GetCurrentLockModel().Description;

        // PORTED_RVA: 0x5ccfa0c
        // PORTED_RVA: 0x5ccfa28
        int IGatheredObject.Amount
        {
            get => _amount.Value;
            set
            {
                _lastGatheringLock.Amount = value;
                _amount.Value = value;
            }
        }

        // PORTED_RVA: 0x5ccfaec
        public LootObjectModel(string uId, EntityContext context, IIdentified description, IDictionary<string, object> initNode, Vector3? overridenPosition = default, Vector3? overridenRotation = default)
            : base(description.Id, LootId + uId, context, context.References.LocationObjectDescriptions[context.References.LootObjects[description.Id].GetDefaultLocationObjectId()], initNode)
        {
            _entityContext = context;
            LootDescription = context.References.LootObjects[description.Id];
            UnlockModel = AddProperty("unlock", new UnlockModel(_entityContext, LootDescription.LockDescriptions, initNode.TryGetNode("unlock")));
            UnlockModel.OnChanged += UnlockModelOnOnChanged;
            _amount = AddProperty("amount", new IntProperty(0));
            UpdateLocationObject();
            _unlocked = UnlockModel.IsUnlocked;
            Inventories = AddProperty("inventories", new Inventories(null, _unlocked, initNode.TryGetNode("inventories")));
            Inventories.InventoryChanged += OnInventoriesChanged;
            Vector3 savedPos = overridenPosition ?? initNode.GetVector3("position", default);
            _savedPosition = AddProperty("position", new Vector3Property(savedPos));
            Vector3 savedRot = overridenRotation ?? initNode.GetVector3("rotation", default);
            _savedRotation = AddProperty("rotation", new Vector3Property(savedRot));
            IsPlaced = initNode.GetBool("is_placed", false);
            int prefabIndex = initNode.GetInt("prefab_index", -1);
            if (prefabIndex == -1)
            {
                prefabIndex = _entityContext.Player.RandomModels["loot_prefabs"].FromRange(0, _context.References.LootObjectViews[LootDescription.Id].Prefabs.Count, true);
            }
            _prefabIndexProperty = AddProperty("prefab_index", new IntProperty(prefabIndex));
            _positionProperty = AddProperty("actual_position", new ActualProperty<Vector3>(Vector3.zero));
            AddProperty("bounds", new ActualProperty<Bounds>(default));
        }

        // PORTED_RVA: 0x5cd06f0
        public override void SetUId(string uid)
        {
            base.SetUId(uid.Contains(LootId) ? uid : LootId + uid);
        }

        // PORTED_RVA: 0x5cd0770
        public override void Init(LocationModel locationModel)
        {
            base.Init(locationModel);
            Inventories.InventoryChanged -= OnInventoriesChanged;
            Inventories = SetProperty("inventories", new Inventories(null, _unlocked, EmptyRaw.Default));
            Inventories.InventoryChanged += OnInventoriesChanged;
            InventoryDescription invDesc = References.Instance.Inventories[LootDescription.Inventory];
            Inventory inv = new Inventory(null, LootDescription.Inventory, Inventories.InventoryParts.Count, invDesc, Inventories.Owned, EmptyRaw.Default);
            Inventories.AddInventory(inv);
            global::Assets.Core.Models.Arguments.Arguments args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddEntity("player", _entityContext.Player);
            args.AddEntity("location", locationModel);
            args.AddObject("location_object", this);
            IExperienceResource exp = _entityContext.Player.Get<ResourceCollection>("resources").Get<IExperienceResource>("experience");
            args.AddDouble("player_level", exp.CurrentLevelIndex + 1);
            args.AddDouble("player_first_loot", _entityContext.Player.Get<ResourceCollection>("resources").Get<StaticResource>("player_first_loot").GetAmount());
            args.AddDouble("player_first_loot_second_floor", _entityContext.Player.Get<ResourceCollection>("resources").Get<StaticResource>("player_first_loot_second_floor").GetAmount());
            args.AddDouble("bunker_chopper_tank_gift", _entityContext.Player.Get<ResourceCollection>("resources").Get<StaticResource>("bunker_chopper_tank_gift").GetAmount());
            LootDescription.CreationReward.Award(this, args);
            TryAwardItemPerkChestBonus();
        }

        // PORTED_RVA: 0x5cd1000
        private void TryAwardItemPerkChestBonus()
        {
            ItemPerkBonusAwarder.TryAward(_entityContext.References.ItemPerkBonuses.Chests, LootDescription.Id, _entityContext.Player, Inventories);
        }

        // PORTED_RVA: 0x5cd1060
        public override void Place(Vector3 position, Vector3 rotation)
        {
            base.Place(position, rotation);
            _savedPosition.Value = position;
            _savedRotation.Value = rotation;
            IsPlaced = true;
        }

        // PORTED_RVA: 0x5cd10f4
        public void SetPosition(Vector3 position)
        {
            _positionProperty.Value = position;
        }

        // PORTED_RVA: 0x5cd1110
        public void InitRadius(float radius)
        {
            InitedRadius = radius;
        }

        // PORTED_RVA: 0x5cd1118
        public void InitUsePosition(Vector3 position)
        {
            InitedUsePosition = position;
        }

        // PORTED_RVA: 0x5cd1124
        private void OnInventoriesChanged(IInventories inventories)
        {
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5cd112c
        private void UnlockModelOnOnChanged(bool state)
        {
            if (UnlockModel.IsUnlocked && !_unlocked)
            {
                _unlocked = UnlockModel.IsUnlocked;
                _entityContext.ModelView.GameEventsManager?.TriggerEvent(new ChestStateChangedEventData(LootDescription.Id, ChestState.Locked, ChestState.Unlocked));
                LootDescription.UnlockLootObjectReward.Award(this);
            }
            UpdateLocationObject();
            MarkChanged();
            OnUnlock?.Invoke(this);
        }

        // PORTED_RVA: 0x5cd0538
        private void UpdateLocationObject()
        {
            ILockModel lockModel = UnlockModel.GetCurrentLockModel();
            string locObjId = lockModel.Description.LocationObjectId;
            if (!string.IsNullOrEmpty(locObjId) && locObjId != LocationObjectId)
            {
                SetLocationObjectId(locObjId);
            }
            if (lockModel is IGatheredObject gathered)
            {
                _lastGatheringLock = gathered;
                _amount.Value = _lastGatheringLock.Amount;
            }
        }

        // PORTED_RVA: 0x5cd12c4
        public void SetWaypoints(List<Transform> petContainerWaypoints)
        {
            _properties["waypoints"] = new NonSerializableProperty<List<Transform>>(petContainerWaypoints);
        }

        // PORTED_RVA: 0x5cd13d4
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("position", _savedPosition);
            writer.NextValue();
            writer.WriteKeyValue("rotation", _savedRotation);
            writer.NextValue();
            writer.WriteKeyValue("is_placed", IsPlaced);
            writer.NextValue();
            writer.WriteKeyValue("prefab_index", _prefabIndexProperty.Value);
            writer.NextValue();
            writer.WriteKeyValue("unlock", UnlockModel);
            writer.NextValue();
            writer.WriteKeyValue("inventories", Inventories);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5cd19c8
        void ILockModel.Lock()
        {
            UnlockModel.Lock();
        }

        // PORTED_RVA: 0x5cd19e0
        void ILockModel.Unlock(IEntity entity, IArguments arguments)
        {
            UnlockModel.Unlock(entity, arguments);
        }

        // PORTED_RVA: 0x5cd19f8
        bool IGatheredObject.CheckSelfRequirement(CharacterModel character, IReasoner reasoner)
        {
            return true;
        }

        // PORTED_RVA: 0x5cd1a00
        bool IGatheredObject.CanUse(BattleContext context, ILocationObject owner)
        {
            return _amount.Value > 0;
        }
    }
}
