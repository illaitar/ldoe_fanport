// PORTED_CLASS: Assets.Core.Models.Builder.Building.Building`1
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Any;
using Assets.Core.Any;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building.BuildingCommunications;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Model;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Builder.Building
{
    public abstract class Building<T> : Entity.Entity, IBuilding, IEntity, IModel, ISerializableObject, IIdentified, ILocationObject, IUIdentified where T : IDescription
    {
        protected T _innerDescription;
        protected readonly BoolProperty _isBroken;
        protected readonly IResourceCollection _resources;
        private int _damage;
        private Vector3 _gridPosition;
        private IReadOnlyDictionary<string, Vector3> _structurePoints;

        // PORTED_RVA: 0x80f2454
        public event BuildingHandler Changed;

        // PORTED_RVA: 0x80f258c
        public event BuildingBrokenStateHandler BrokenStateChanged;

        // PORTED_RVA: 0x80f26c4
        public event BuildingHandler HealthChanged;

        // PORTED_RVA: 0x80f27fc
        public event LocationObjectHandler OnPreEnter;

        // PORTED_RVA: 0x80f2934
        public event LocationObjectHandler OnEnter;

        // PORTED_RVA: 0x80f2a6c
        public event LocationObjectHandler OnStay;

        // PORTED_RVA: 0x80f2ba4
        public event LocationObjectHandler OnExit;

        // PORTED_RVA: 0x80f2cdc
        public event LocationObjectHandler OnUse;

        // PORTED_RVA: 0x80f2e14
        public event LocationObjectHandler OnAttack;

        // PORTED_RVA: 0x80f2f4c
        public event Action DataChanged;

        // PORTED_RVA: 0x80f3084
        public event Action<IBuilding> ConsumptionsChanged;

        // PORTED_RVA: 0x80f31e4
        public string UId { get; private set; }

        // PORTED_RVA: 0x80f31f4
        public string Guid { get; }

        // PORTED_RVA: 0x80f31fc
        public string LocationObjectId => Id;

        // PORTED_RVA: 0x80f3210
        public virtual int X => (int)_gridPosition.x;

        // PORTED_RVA: 0x80f3230
        public virtual int Y => (int)_gridPosition.z;

        // PORTED_RVA: 0x80f3250
        public bool IsDamaged => _damage > 0;

        // PORTED_RVA: 0x80f3260
        public bool IsBroken => _isBroken.Value;

        // PORTED_RVA: 0x80f327c
        public string LastDamageToolId { get; private set; } = string.Empty;

        // PORTED_RVA: 0x80f328c
        public virtual bool NeedConfirmBeforeRemove => false;

        public abstract IBuildingDescription Description { get; }

        // PORTED_RVA: 0x80f3294
        public bool ReturnStackOnRemove => Description.ReturnStackOnRemove;

        // PORTED_RVA: 0x80f334c
        public IBuildingCommunications BuildingCommunications { get; private set; }

        public abstract int RotationIndex { get; }

        // PORTED_RVA: 0x80f335c
        protected Building(string guid, EntityContext context, T innerDescription, IDictionary<string, object> initNode)
            : base(innerDescription.Id, context)
        {
            _innerDescription = innerDescription;
            Guid = guid;
            int x = initNode.GetInt("x", 0);
            int y = initNode.GetInt("y", 0);
            _gridPosition = new Vector3(x, 0f, y);
            AddProperty("position", new ActualProperty<Vector3>(new Vector3(x, 0f, y)));
            AddProperty("use_point", new ActualProperty<Vector3>(Vector3.zero));
            AddProperty("bounds", new ActualProperty<Bounds>(new Bounds()));
            AddProperty("is_bombed", new BoolProperty(false));
            AddProperty("rotation_on_scene", new ActualProperty<Vector3>(Vector3.zero));
            _isBroken = AddProperty("is_broken", new BoolProperty(initNode.GetBool("broken", false)));
            _resources = AddProperty("resources", new ResourceCollection(Description.Resources.Select(pair => pair.Value.BuildResource(this, initNode.TryGetNode("resources")))));
            BuildingCommunications = AddProperty("communications", Description.CommunicationsDescription.BuildCommunications(this, Context, initNode.TryGetNode("communications")));
            BuildingCommunications.Changed += OnConsumptionsChanged;
        }

        // PORTED_RVA: 0x80f3bf0
        public void InitCommunications()
        {
            BuildingCommunications.Init();
        }

        // PORTED_RVA: 0x80f3c94
        private void OnConsumptionsChanged(BuildingCommunications.BuildingCommunications consumptions)
        {
            CallConsumptionChanged();
        }

        // PORTED_RVA: 0x80f3cb4
        protected void RebuildCommunications()
        {
            BuildingCommunications.Changed -= OnConsumptionsChanged;
            BuildingCommunications.Dispose();
            BuildingCommunications = SetProperty("communications", Description.CommunicationsDescription.BuildCommunications(this, Context, EmptyRaw.Default));
            BuildingCommunications.Changed += OnConsumptionsChanged;
            CallConsumptionChanged();
        }

        // PORTED_RVA: 0x80f40a4
        protected void SerializeCoords(ISerializeWriter writer)
        {
            writer.WriteKeyValue("x", _gridPosition.x);
            writer.NextValue();
            writer.WriteKeyValue("y", _gridPosition.z);
            if (_isBroken.Value)
            {
                writer.NextValue();
                writer.WriteKeyValue("broken", _isBroken);
            }

            if (!BuildingCommunications.IsEmpty)
            {
                writer.NextValue();
                writer.WriteKeyValue("communications", BuildingCommunications);
            }

            if (!string.IsNullOrEmpty(Guid))
            {
                writer.NextValue();
                writer.WriteKeyValue("guid", Guid);
            }

            if (_resources.Count > 0)
            {
                writer.NextValue();
                writer.WriteKeyValue("resources", _resources);
            }
        }

        // PORTED_RVA: 0x80f46fc
        public bool CheckToSelect(BattleContext context, ILocationObject owner)
        {
            return ProcessCheckers(context, owner, context.References.LocationObjectDescriptions[LocationObjectId].UseSelectCheckers);
        }

        // PORTED_RVA: 0x80f4788
        private bool ProcessCheckers(BattleContext context, ILocationObject owner, List<string> checkerIds)
        {
            foreach (string checkerId in checkerIds)
            {
                if (!context.References.LocationObjectCheckers[checkerId].Check(context, owner, this, EmptyReasoner.Default))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x80f49fc
        public bool FindDestructTool(CharacterModel character, LocationModel location, out IInventoryStack toolStack, out IInventoryCell toolCell)
        {
            toolStack = null;
            toolCell = null;
            IReadOnlyDictionary<string, IntPrivate> tools = Description.DestructTools.Get(location);
            if (tools.Count == 0)
            {
                return false;
            }

            MergeEnumerable<IInventory> inventories = new MergeEnumerable<IInventory>(character.Equip.InventoryParts, character.Inventories.InventoryParts);
            foreach (KeyValuePair<string, IntPrivate> tool in tools)
            {
                foreach (IInventory inventory in inventories)
                {
                    for (int i = 0; i < inventory.Cells.Count; i++)
                    {
                        IInventoryCell cell = inventory.Cells[i];
                        if (!cell.IsEmpty() && tool.Key == cell.Stack.Id)
                        {
                            toolStack = cell.Stack;
                            toolCell = cell;
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x80f54c8
        public bool CheckToDamage(CharacterModel character, LocationModel locationModel)
        {
            bool avatarAllowed = Description.DamageAvatars.Count == 0 || Description.DamageAvatars.Contains(character.AvatarDescription.Id);
            return avatarAllowed && Description.DamageRequirement.Check(this);
        }

        // PORTED_RVA: 0x80f5758
        public bool CheckToAggro(LocationModel location)
        {
            return Description.AggroRequirement.Check(location);
        }

        // PORTED_RVA: 0x80f5890
        public void InitOnLocation()
        {
            BuildingCommunications.Init();
            OnInitOnLocation();
        }

        // PORTED_RVA: 0x80f5948
        protected virtual void OnInitOnLocation()
        {
        }

        // PORTED_RVA: 0x80f594c
        public void SetPosition(int x, int y)
        {
            _gridPosition.x = x;
            _gridPosition.z = y;
            CallChanged();
        }

        // PORTED_RVA: 0x80f5980
        public virtual void SetUId(string uid)
        {
            UId = uid;
        }

        // PORTED_RVA: 0x62aa98c
        public new TProperty GetProperty<TProperty>(string key)
        {
            return (TProperty)_properties[key];
        }

        // PORTED_RVA: 0x62aab10
        public bool TryGetProperty<TProperty>(string key, out TProperty property)
        {
            if (_properties.TryGetValue(key, out IModel model))
            {
                property = (TProperty)model;
                return true;
            }

            property = default;
            return false;
        }

        // PORTED_RVA: 0x80f5988
        public bool CallPreEnter(ILocationObject owner)
        {
            return OnPreEnter != null && OnPreEnter(owner);
        }

        // PORTED_RVA: 0x80f59a8
        public virtual bool CallEnter(ILocationObject owner)
        {
            return OnEnter != null && OnEnter(owner);
        }

        // PORTED_RVA: 0x80f59c8
        public virtual bool CallExit(ILocationObject owner)
        {
            return OnExit != null && OnExit(owner);
        }

        // PORTED_RVA: 0x80f59e8
        public bool CallOnStay(ILocationObject owner)
        {
            return OnStay != null && OnStay(owner);
        }

        // PORTED_RVA: 0x80f5a08
        public virtual bool CallUse(ILocationObject owner)
        {
            return OnUse != null && OnUse(owner);
        }

        // PORTED_RVA: 0x80f5a28
        public virtual bool CallAttack(ILocationObject owner)
        {
            return OnAttack != null && OnAttack(owner);
        }

        // PORTED_RVA: 0x80f5a48
        public void CallDataChanged()
        {
            DataChanged?.Invoke();
        }

        // PORTED_RVA: 0x80f5a64
        public int GetMaxHealth(LocationModel location)
        {
            return (int)Description.Health.Generate(location);
        }

        // PORTED_RVA: 0x80f5bb8
        public int GetHealth(LocationModel location)
        {
            return Math.Max(0, GetMaxHealth(location) - _damage);
        }

        // PORTED_RVA: 0x80f5c38
        public virtual void DamageBuilding(Player player, LocationModel location, int amount, bool isAwardSiegeReward = true, string damageSource = "", string toolId = "")
        {
            LastDamageToolId = toolId;
            int maxHealth = GetMaxHealth(location);
            _damage = Math.Min(_damage + amount, maxHealth);
            CallHealthChanged();
            if (_damage < maxHealth)
            {
                return;
            }

            Arguments.Arguments args = new Arguments.Arguments();
            args.AddEntity("player", player);
            args.AddEntity("location", location);
            args.AddString("sublabel", damageSource);
            if (isAwardSiegeReward)
            {
                Description.SiegeReward.Award(this, args);
                Context.AnalyticsManager.SiegeBuilding(Description.Id, toolId, location);
            }

            Description.BrokeReward.Award(this, args);
            if (!location.IsRadioDefenceActive)
            {
                Context.AnalyticsManager.DestroyBuilding(Description.Id, true);
            }
            else
            {
                Context.AnalyticsManager.RadioDefenceStats?.OnBuildingBroken(this, location);
            }

            _isBroken.Value = true;
            CallBrokenStateChanged();
            CallChanged();
        }

        // PORTED_RVA: 0x80f61a4
        public void Repair()
        {
            _damage = 0;
            CallHealthChanged();
            LastDamageToolId = string.Empty;
            _isBroken.Value = false;
            CallBrokenStateChanged();
            CallChanged();
        }

        // PORTED_RVA: 0x80f6260
        public void ClearDamage()
        {
            _damage = 0;
            CallHealthChanged();
        }

        // PORTED_RVA: 0x62aaa88
        public TDescription GetTypedDescription<TDescription>() where TDescription : IBuildingDescription
        {
            return (TDescription)Description;
        }

        // PORTED_RVA: 0x80f6284
        private void CallBrokenStateChanged()
        {
            BrokenStateChanged?.Invoke(this, _isBroken.Value);
        }

        // PORTED_RVA: 0x80f62e0
        private void CallHealthChanged()
        {
            HealthChanged?.Invoke(this);
        }

        // PORTED_RVA: 0x80f6300
        protected void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x80f6320
        private void CallConsumptionChanged()
        {
            ConsumptionsChanged?.Invoke(this);
        }

        // PORTED_RVA: 0x80f6340
        protected void ResetDamage()
        {
            _damage = 0;
        }

        // PORTED_RVA: 0x80f6348
        public void SetStructurePoints(IReadOnlyDictionary<string, Vector3> points)
        {
            _structurePoints = points;
        }

        // PORTED_RVA: 0x80f6350
        public bool TryGetStructurePoint(string key, out Vector3 point)
        {
            point = Vector3.zero;
            if (_structurePoints.TryGetValue(key, out Vector3 value))
            {
                point = value;
                return true;
            }

            return false;
        }
    }
}
