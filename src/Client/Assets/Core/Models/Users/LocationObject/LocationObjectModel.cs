// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.LocationObjectModel
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.Property;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users.LocationObjectChecker;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using JetBrains.Annotations;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObject
{
    public class LocationObjectModel : Entity.Entity, ILocationObject, IUIdentified, ICacheParams, IDamageableTarget
    {
        [CanBeNull]
        private ObjectHealthComponentDescription _healthComponent;

        // PORTED_RVA: 0x607984c
        public event LocationObjectHandler OnPreEnter;

        // PORTED_RVA: 0x6079984
        public event LocationObjectHandler OnEnter;

        // PORTED_RVA: 0x6079abc
        public event LocationObjectHandler OnStay;

        // PORTED_RVA: 0x6079bf4
        public event LocationObjectHandler OnExit;

        // PORTED_RVA: 0x6079d2c
        public event LocationObjectHandler OnUse;

        // PORTED_RVA: 0x6079e64
        public event LocationObjectHandler OnAttack;

        // PORTED_RVA: 0x6079f9c
        public event Action DataChanged;

        // PORTED_RVA: 0x607a0d4
        public string UId { get; private set; }

        // PORTED_RVA: 0x607a0e4
        public string LocationObjectId { get; private set; }

        // PORTED_RVA: 0x607a0f4
        public string ScenarioId { get; private set; }

        // PORTED_RVA: 0x607a104
        public string PointOfInterestId { get; private set; }

        // PORTED_RVA: 0x607a114
        public string LocationBlackboardKey { get; private set; }

        // PORTED_RVA: 0x607a124
        public string RoofComponentId { get; private set; }

        // PORTED_RVA: 0x607a134
        public virtual Vector3 Position =>
            TryGetProperty("position", out IPrimitiveProperty<Vector3> prop) ? prop.Value : Vector3.zero;

        // PORTED_RVA: 0x607a260
        public virtual Vector3 Rotation =>
            TryGetProperty("rotation", out IPrimitiveProperty<Vector3> prop) ? prop.Value : Vector3.zero;

        // PORTED_RVA: 0x607a38c
        public LocationObjectDescription Description { get; private set; }

        // PORTED_RVA: 0x607a39c
        public bool HasHealthComponent => _healthComponent != null;

        // PORTED_RVA: 0x607a3ac
        public virtual bool IsDead => _healthComponent != null && _healthComponent.GetAmount(_context.Location, this) <= 0;

        // PORTED_RVA: 0x607a42c
        public LocationObjectModel(string uId, EntityContext context, LocationObjectDescription description, IDictionary<string, object> initNode)
            : base(description.Id, context)
        {
            UId = uId;
            LocationObjectId = initNode.GetString("location_object_id", Id);
            ScenarioId = initNode.GetString("scenario", "");
            PointOfInterestId = initNode.GetString("pointOfInterest", "");
            LocationBlackboardKey = initNode.GetString("location_blackboard_key", "");
            RoofComponentId = initNode.GetString("roof", "");
            Description = description;
            UpdateHealthComponent();
        }

        // PORTED_RVA: 0x607a78c
        public LocationObjectModel(string id, string uId, EntityContext context, LocationObjectDescription description, IDictionary<string, object> initNode)
            : base(id, context)
        {
            UId = uId;
            LocationObjectId = initNode.GetString("location_object_id", Id);
            ScenarioId = initNode.GetString("scenario", "");
            PointOfInterestId = initNode.GetString("pointOfInterest", "");
            LocationBlackboardKey = initNode.GetString("location_blackboard_key", "");
            RoofComponentId = initNode.GetString("roof", "");
            Description = description;
            UpdateHealthComponent();
        }

        // PORTED_RVA: 0x607a5f4
        private void UpdateHealthComponent()
        {
            foreach (IObjectComponentDescription component in Description.Components.Values)
            {
                if (component is ObjectHealthComponentDescription healthComponent)
                {
                    _healthComponent = healthComponent;
                    break;
                }
            }
        }

        // PORTED_RVA: 0x607a950
        public virtual void Init(LocationModel locationModel)
        {
        }

        // PORTED_RVA: 0x607a954
        public void InitCacheComponent(LocationModel model, IDictionary<string, object> itemNode)
        {
            foreach (IObjectComponentDescription component in Description.Components.Values)
            {
                component.SetData(model, this, itemNode);
            }
        }

        // PORTED_RVA: 0x607ab38
        public void ClearCacheComponent(LocationModel model)
        {
            foreach (IObjectComponentDescription component in Description.Components.Values)
            {
                component.ClearData(model, this);
            }
        }

        // PORTED_RVA: 0x607ad14
        public bool CheckToAttack(BattleContext context, ILocationObject owner)
        {
            return ProcessCheckers(context, owner, context.References.LocationObjectDescriptions[LocationObjectId].AttackSelectCheckers);
        }

        // PORTED_RVA: 0x607b010
        public bool CheckToSelect(BattleContext context, ILocationObject owner)
        {
            LocationObjectDescription descr = context.References.LocationObjectDescriptions[LocationObjectId];
            return ProcessCheckers(context, owner, ProducerInteractionUse.UseSelectCheckers(context, this, descr));
        }

        // PORTED_RVA: 0x607ad9c
        private bool ProcessCheckers(BattleContext context, ILocationObject owner, List<string> checkerIds)
        {
            Descriptions<ILocationObjectChecker> checkers = context.References.LocationObjectCheckers;
            foreach (string checkerId in checkerIds)
            {
                if (!checkers[checkerId].Check(context, owner, this, EmptyReasoner.Default))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x607b180
        public virtual void SetUId(string uid)
        {
            UId = uid;
        }

        // PORTED_RVA: 0x607b188
        public void SetLocationObjectId(string locationObjectId)
        {
            LocationObjectId = locationObjectId;
            Description = _context.References.LocationObjectDescriptions[LocationObjectId];
        }

        // PORTED_RVA: 0x672f588
        public T GetProperty<T>(string key)
        {
            return (T)_properties[key];
        }

        // PORTED_RVA: 0x672f7f0
        public bool TryGetProperty<T>(string key, out T property)
        {
            if (_properties.TryGetValue(key, out IModel model))
            {
                property = (T)model;
                return true;
            }

            property = default;
            return false;
        }

        // PORTED_RVA: 0x607b214
        protected void MarkChanged()
        {
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x607b2dc
        public void CallDataChanged()
        {
            DataChanged?.Invoke();
        }

        // PORTED_RVA: 0x607b2f8
        public virtual void ApplyDamage(int damage, DamageSource source = DamageSource.Other)
        {
            if (_healthComponent == null || IsDead)
            {
                return;
            }

            if (_healthComponent.Change(_context.Location, this, -damage, source) <= 0
                && Description.Components.TryGetValue("location_trigger", out IObjectComponentDescription component))
            {
                ((ITriggerComponentDescription)component).SetTrigger(_context.Location, this, true);
            }

            DataChanged?.Invoke();
        }

        // PORTED_RVA: 0x607b4dc
        public bool CallPreEnter(ILocationObject owner)
        {
            return OnPreEnter != null && OnPreEnter(owner);
        }

        // PORTED_RVA: 0x607b4fc
        public bool CallEnter(ILocationObject owner)
        {
            return OnEnter != null && OnEnter(owner);
        }

        // PORTED_RVA: 0x607b51c
        public bool CallStay(ILocationObject owner)
        {
            return OnStay != null && OnStay(owner);
        }

        // PORTED_RVA: 0x607b53c
        public bool CallExit(ILocationObject owner)
        {
            return OnExit != null && OnExit(owner);
        }

        // PORTED_RVA: 0x607b55c
        public bool CallOnStay(ILocationObject owner)
        {
            return OnStay != null && OnStay(owner);
        }

        // PORTED_RVA: 0x607b57c
        public bool CallUse(ILocationObject owner)
        {
            return OnUse != null && OnUse(owner);
        }

        // PORTED_RVA: 0x607b59c
        public bool CallAttack(ILocationObject owner)
        {
            return OnAttack != null && OnAttack(owner);
        }

        // PORTED_RVA: 0x607b5bc
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool hasWritten = false;
            foreach (KeyValuePair<string, IModel> pair in _properties)
            {
                if (pair.Value.IsSerializable)
                {
                    if (hasWritten)
                    {
                        writer.NextValue();
                    }

                    writer.WriteKeyValue(pair.Key, pair.Value);
                    hasWritten = true;
                }
            }

            if (hasWritten)
            {
                writer.NextValue();
            }

            writer.WriteKeyValue("location_object_id", LocationObjectId);

            if (!string.IsNullOrEmpty(LocationBlackboardKey))
            {
                writer.NextValue();
                writer.WriteKeyValue("location_blackboard_key", LocationBlackboardKey);
            }

            if (!string.IsNullOrEmpty(RoofComponentId))
            {
                writer.NextValue();
                writer.WriteKeyValue("roof", RoofComponentId);
            }

            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x607bd80
        public virtual void Place(Vector3 position, Vector3 rotation)
        {
        }
    }
}
