// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.SimpleLocationObject
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.Property;
using Assets.Core.Models.SerializableModels;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObject
{
    public class SimpleLocationObject : IModel, ISerializableObject, ILocationObject, IUIdentified
    {
        private readonly string _id;
        private readonly ActualProperty<Bounds> _bounds;
        private Dictionary<string, object> _properties;

        // PORTED_RVA: 0x607fd30
        public event LocationObjectHandler OnPreEnter;

        // PORTED_RVA: 0x607fe68
        public event LocationObjectHandler OnEnter;

        // PORTED_RVA: 0x607ffa0
        public event LocationObjectHandler OnStay;

        // PORTED_RVA: 0x60800d8
        public event LocationObjectHandler OnExit;

        // PORTED_RVA: 0x6080210
        public event LocationObjectHandler OnUse;

        // PORTED_RVA: 0x6080348
        public event LocationObjectHandler OnAttack;

        // PORTED_RVA: 0x6080480
        public event Action DataChanged;

        // PORTED_RVA: 0x60805b8
        public bool IsSerializable => true;

        // PORTED_RVA: 0x60805c0
        public string LocationObjectId => _id;

        // PORTED_RVA: 0x60805c8
        public string UId { get; private set; }

        // PORTED_RVA: 0x60805d8
        public SimpleLocationObject(string id)
        {
            _id = id;
            _properties = new Dictionary<string, object>();
            _properties["position"] = new ActualProperty<Vector3>(Vector3.zero);
            _bounds = new ActualProperty<Bounds>(default);
            _properties["bounds"] = _bounds;
        }

        // PORTED_RVA: 0x60807e8
        public void SetBounds(Bounds bounds)
        {
            _bounds.Value = bounds;
        }

        // PORTED_RVA: 0x68507c8
        public PrimitiveProperty<T1> SetAsPrimitiveProperty<T1>(string key, T1 value)
        {
            NonSerializableProperty<T1> property = new NonSerializableProperty<T1>(value);
            _properties[key] = property;
            return property;
        }

        // PORTED_RVA: 0x608082c
        public void SetProperty(string key, object value)
        {
            _properties[key] = value;
        }

        // PORTED_RVA: 0x6080894
        public void SetUId(string uid)
        {
            UId = uid;
        }

        // PORTED_RVA: 0x6850600
        public T GetProperty<T>(string key)
        {
            return (T)_properties[key];
        }

        // PORTED_RVA: 0x6850d80
        public bool TryGetProperty<T>(string key, out T property)
        {
            if (_properties.TryGetValue(key, out object value))
            {
                property = (T)value;
                return true;
            }

            property = default;
            return false;
        }

        // PORTED_RVA: 0x6850bd4
        public T SetProperty<T>(string key, T property) where T : IModel
        {
            _properties[key] = property;
            return property;
        }

        // PORTED_RVA: 0x608089c
        public bool CallPreEnter(ILocationObject owner)
        {
            return OnPreEnter != null && OnPreEnter(owner);
        }

        // PORTED_RVA: 0x60808bc
        public bool CallEnter(ILocationObject owner)
        {
            return OnEnter != null && OnEnter(owner);
        }

        // PORTED_RVA: 0x60808dc
        public bool CallExit(ILocationObject owner)
        {
            return OnExit != null && OnExit(owner);
        }

        // PORTED_RVA: 0x60808fc
        public bool CallOnStay(ILocationObject owner)
        {
            return OnStay != null && OnStay(owner);
        }

        // PORTED_RVA: 0x608091c
        public bool CallUse(ILocationObject owner)
        {
            return OnUse != null && OnUse(owner);
        }

        // PORTED_RVA: 0x608093c
        public bool CallAttack(ILocationObject owner)
        {
            return OnAttack != null && OnAttack(owner);
        }

        // PORTED_RVA: 0x608095c
        public void CallDataChanged()
        {
            DataChanged?.Invoke();
        }

        // PORTED_RVA: 0x6080978
        public void Serialize(ISerializeWriter writer)
        {
        }
    }
}
