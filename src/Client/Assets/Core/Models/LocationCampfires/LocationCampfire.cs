// PORTED_CLASS: Assets.Core.Models.LocationCampfires.LocationCampfire
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.Property;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.LocationCampfires
{
    public class LocationCampfire : global::Assets.Core.Models.Entity.Entity, ILocationObject, IUIdentified, ICacheParams
    {
        private readonly ITsNow _tsNow;
        private readonly BoundsProperty _bounds;
        private readonly Vector3Property _position;
        private double _ts;

        public event LocationObjectHandler OnPreEnter;
        public event LocationCampfireHandler Enabled;
        public event LocationObjectHandler OnEnter;
        public event LocationObjectHandler OnStay;
        public event LocationObjectHandler OnExit;
        public event LocationObjectHandler OnUse;
        public event LocationObjectHandler OnAttack;
        public event Action DataChanged;

        public string UId { get; private set; }

        // PORTED_RVA: 0x5cebc7c
        public string LocationObjectId => "location_campfire";

        public LocationCampfireDescription Description { get; private set; }

        // PORTED_RVA: 0x5cebccc
        public LocationCampfire(string id, EntityContext context, LocationCampfireDescription description, IDictionary<string, object> initNode, ITsNow tsNow) : base(id, context)
        {
            Description = description;
            _tsNow = tsNow;
            _bounds = AddProperty("bounds", new BoundsProperty(default, true));
            _position = AddProperty("position", new Vector3Property(Vector3.zero));
            _ts = initNode.GetDouble("ts", 0.0);
        }

        // PORTED_RVA: 0x5cebe98
        public void SetPosition(Vector3 position)
        {
            _position.Value = position;
        }

        // PORTED_RVA: 0x5cebeb4
        public void SetBounds(Bounds bounds)
        {
            _bounds.Value = bounds;
        }

        // PORTED_RVA: 0x5cebef8
        public void SetUId(string uid)
        {
            UId = uid;
        }

        // PORTED_RVA: 0x672d84c
        public T GetProperty<T>(string key)
        {
            return (T)_properties[key];
        }

        // PORTED_RVA: 0x672dab4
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

        // PORTED_RVA: 0x5cebf00
        public bool CallPreEnter(ILocationObject owner)
        {
            return OnPreEnter != null && OnPreEnter(owner);
        }

        // PORTED_RVA: 0x5cebf20
        public bool CallEnter(ILocationObject owner)
        {
            return OnEnter != null && OnEnter(owner);
        }

        // PORTED_RVA: 0x5cebf40
        public bool CallExit(ILocationObject owner)
        {
            return OnExit != null && OnExit(owner);
        }

        // PORTED_RVA: 0x5cebf60
        public bool CallOnStay(ILocationObject owner)
        {
            return OnStay != null && OnStay(owner);
        }

        // PORTED_RVA: 0x5cebf80
        public bool CallUse(ILocationObject owner)
        {
            return OnUse != null && OnUse(owner);
        }

        // PORTED_RVA: 0x5cebfa0
        public bool CallAttack(ILocationObject owner)
        {
            return OnAttack != null && OnAttack(owner);
        }

        // PORTED_RVA: 0x5cebfc0
        public void CallDataChanged()
        {
            DataChanged?.Invoke();
        }

        // PORTED_RVA: 0x5cebfdc
        public void Enable(IEntity player)
        {
            if (!Description.StartPrice.Check(player, null, 1))
            {
                return;
            }
            Description.StartPrice.Pay(player, null, 1);
            _ts = _tsNow.Now;
            Enabled?.Invoke(this);
        }

        // PORTED_RVA: 0x5cec1c0
        public bool Check()
        {
            if (_ts <= 0.0)
            {
                return false;
            }
            return _tsNow.Now <= _ts + Description.Duration;
        }

        // PORTED_RVA: 0x5cec298
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("ts", _ts);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5cec428
        public void InitCacheComponent(LocationModel locationModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5cec42c
        public void ClearCacheComponent(LocationModel locationModel)
        {
        }
    }
}
