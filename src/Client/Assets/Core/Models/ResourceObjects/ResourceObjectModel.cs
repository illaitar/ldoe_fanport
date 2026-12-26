// PORTED_CLASS: Assets.Core.Models.ResourceObjects.ResourceObjectModel
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.Property;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.ToolFinder;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObjectChecker;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.ResourceObjects
{
    public sealed class ResourceObjectModel : IModel, ISerializableObject, IIdentified, ICacheParams, IGatheredObject, ILocationObject, IUIdentified
    {
        private readonly Vector3Property _positionProperty;
        private readonly FloatProperty _rotationProperty;
        private readonly FloatProperty _heightProperty;
        private readonly IntPrivate _amount;
        private readonly Dictionary<string, IModel> _properties = new Dictionary<string, IModel>();
        private readonly BoundsProperty _boundsProperty;
        private readonly IntProperty _amountProperty;

        public event LocationObjectHandler OnPreEnter;
        public event LocationObjectHandler OnEnter;
        public event LocationObjectHandler OnStay;
        public event LocationObjectHandler OnExit;
        public event LocationObjectHandler OnUse;
        public event LocationObjectHandler OnAttack;
        public event Action DataChanged;
        public event Action<int, int> OnAmountChanged;
        public event Action OnBoundsUpdate;

        // PORTED_RVA: 0x5c412c4
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5c41dec
        public IReward GatheringReward => Description.GatheringReward;

        // PORTED_RVA: 0x5c41e04
        public IReward CharacterGatheringReward => Description.CharacterGatheringReward;

        // PORTED_RVA: 0x5c41e1c
        public IToolFinder ToolFinder => Description.ToolFinder;

        // PORTED_RVA: 0x5c41e34
        public IRequirement InventoryRequirement => Description.InventoryRequirement;

        // PORTED_RVA: 0x5c41e4c
        public bool CanBePickUp => false;

        // PORTED_RVA: 0x5c41e54
        public Bounds Bounds => _boundsProperty.Value;

        // PORTED_RVA: 0x5c41e98
        public string LocationObjectId => Description.Id;

        public string UId { get; private set; }
        public string Id { get; }
        public ResourceObjectDescription Description { get; }
        public float GatheringModifier { get; }

        // PORTED_RVA: 0x5c41ed8
        public Vector3 Position => _positionProperty.Value;

        // PORTED_RVA: 0x5c41ef4
        public float Rotation => _rotationProperty.Value;

        // PORTED_RVA: 0x5c41f10
        public float Height => _heightProperty.Value;

        // PORTED_RVA: 0x5c41f2c
        // PORTED_RVA: 0x5c41f44
        public int Amount
        {
            get => _amount.GetValue();
            set
            {
                int oldAmount = _amount.GetValue();
                _amount.SetValue(value);
                _amountProperty.Value = value;
                CallAmountChanged(oldAmount, value);
            }
        }

        // PORTED_RVA: 0x5c41fec
        public ResourceObjectModel(string id, ResourceObjectDescription description, IDictionary<string, object> initNode)
        {
            Id = id;
            Description = description;
            Vector3 rawPosition = initNode.GetVector3("position", default);
            _positionProperty = new Vector3Property(new Vector3(rawPosition.x, 0f, rawPosition.z));
            _rotationProperty = new FloatProperty(rawPosition.y);
            _heightProperty = new FloatProperty(initNode.GetFloat("height", 0f));
            _amount = new IntPrivate(initNode.GetInt("amount", description.Health));
            _amountProperty = new IntProperty(_amount.GetValue());
            _boundsProperty = new BoundsProperty(default, true);
            _properties["amount"] = _amountProperty;
            _properties["position"] = _positionProperty;
            _properties["bounds"] = _boundsProperty;
            _properties["height"] = _heightProperty;
            GatheringModifier = description.GatheringModifier;
        }

        // PORTED_RVA: 0x5c42398
        public void SetUId(string uid)
        {
            UId = uid;
        }

        // PORTED_RVA: 0x5c423a0
        public void SetBounds(Bounds bounds)
        {
            _boundsProperty.Value = bounds;
        }

        // PORTED_RVA: 0x5c423e4
        public void UpdateBounds()
        {
            CallOnBoundsUpdate();
        }

        // PORTED_RVA: 0x681d240
        public T GetProperty<T>(string key)
        {
            return (T)_properties[key];
        }

        // PORTED_RVA: 0x681d5b4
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

        // PORTED_RVA: 0x681d408
        public T SetProperty<T>(string key, T property) where T : IModel
        {
            _properties.Add(key, property);
            return property;
        }

        // PORTED_RVA: 0x5c4241c
        public bool CallPreEnter(ILocationObject owner)
        {
            return OnPreEnter != null && OnPreEnter(owner);
        }

        // PORTED_RVA: 0x5c4243c
        public bool CallEnter(ILocationObject owner)
        {
            return OnEnter != null && OnEnter(owner);
        }

        // PORTED_RVA: 0x5c4245c
        public bool CallExit(ILocationObject owner)
        {
            return OnExit != null && OnExit(owner);
        }

        // PORTED_RVA: 0x5c4247c
        public bool CallOnStay(ILocationObject owner)
        {
            return OnStay != null && OnStay(owner);
        }

        // PORTED_RVA: 0x5c4249c
        public bool CallUse(ILocationObject owner)
        {
            return OnUse != null && OnUse(owner);
        }

        // PORTED_RVA: 0x5c424bc
        public bool CallAttack(ILocationObject owner)
        {
            return OnAttack != null && OnAttack(owner);
        }

        // PORTED_RVA: 0x5c424dc
        public void CallDataChanged()
        {
            DataChanged?.Invoke();
        }

        // PORTED_RVA: 0x5c42400
        private void CallOnBoundsUpdate()
        {
            OnBoundsUpdate?.Invoke();
        }

        // PORTED_RVA: 0x5c424f8
        public bool CanUse(BattleContext context, ILocationObject owner)
        {
            if (_amount.GetValue() <= 0)
            {
                return false;
            }
            return CheckUse(context, owner);
        }

        // PORTED_RVA: 0x5c42550
        private bool CheckUse(BattleContext context, ILocationObject owner)
        {
            var checkers = context.References.LocationObjectCheckers;
            foreach (string checkerId in Description.UseCheckersId)
            {
                if (!checkers[checkerId].Check(context, owner, this, EmptyReasoner.Default))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x5c427c8
        public bool CheckSelfRequirement(CharacterModel character, IReasoner reasoner)
        {
            return true;
        }

        // PORTED_RVA: 0x5c427d0
        public void SetPosition(Vector3 position, float rotation)
        {
            _heightProperty.Value = position.y;
            _positionProperty.Value = new Vector3(position.x, 0f, position.z);
            _rotationProperty.Value = rotation;
        }

        // PORTED_RVA: 0x5c41fc8
        private void CallAmountChanged(int oldAmount, int newAmount)
        {
            OnAmountChanged?.Invoke(oldAmount, newAmount);
            MarkChanged();
        }

        // PORTED_RVA: 0x5c4284c
        private static void MarkChanged()
        {
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5c42914
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("amount", _amount);
            if (_positionProperty.Value.x != 0f || _positionProperty.Value.z != 0f || _rotationProperty.Value != 0f)
            {
                writer.NextValue();
                writer.WriteKeyValue("position", new Vector3(_positionProperty.Value.x, _rotationProperty.Value, _positionProperty.Value.z));
            }
            if (_heightProperty.Value != 0f)
            {
                writer.NextValue();
                writer.WriteKeyValue("height", _heightProperty.Value);
            }
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5c42d34
        public void InitCacheComponent(LocationModel locationModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5c42d38
        public void ClearCacheComponent(LocationModel locationModel)
        {
        }
    }
}
