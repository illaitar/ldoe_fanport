// PORTED_CLASS: Assets.Core.Models.Transport.TransportUsePointModel
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObjectChecker;
using Assets.Core.Models.Users.Reasoner;
using UnityEngine;

namespace Assets.Core.Models.Transport
{
    public class TransportUsePointModel : Entity.Entity, ILocationObject, IUIdentified
    {
        private readonly Vector3Property _position;
        private readonly Vector3Property _usePoint;
        private readonly TransportModel _transportModel;
        private readonly ActualProperty<Bounds> _bounds;

        // PORTED_RVA: 0x5b91280
        // PORTED_RVA: 0x5b9131c
        public event LocationObjectHandler OnPreEnter;

        // PORTED_RVA: 0x5b913b8
        // PORTED_RVA: 0x5b91454
        public event LocationObjectHandler OnEnter;

        // PORTED_RVA: 0x5b914f0
        // PORTED_RVA: 0x5b9158c
        public event LocationObjectHandler OnStay;

        // PORTED_RVA: 0x5b91628
        // PORTED_RVA: 0x5b916c4
        public event LocationObjectHandler OnExit;

        // PORTED_RVA: 0x5b91760
        // PORTED_RVA: 0x5b917fc
        public event LocationObjectHandler OnUse;

        // PORTED_RVA: 0x5b91898
        // PORTED_RVA: 0x5b91934
        public event LocationObjectHandler OnAttack;

        // PORTED_RVA: 0x5b919d0
        // PORTED_RVA: 0x5b91a6c
        public event Action DataChanged;

        // PORTED_RVA: 0x5b91b08
        public string UId => _transportModel.UId;

        // PORTED_RVA: 0x5b91b20
        public string LocationObjectId { get; }

        // PORTED_RVA: 0x5b91b28
        public Vector3 Position => _position.Value;

        // PORTED_RVA: 0x5b91b44
        public TransportModel TransportModel => _transportModel;

        // PORTED_RVA: 0x5b91b4c
        public TransportUsePointModel(string id, string locationObjectId, EntityContext context, TransportModel transportModel, Vector3 position, Bounds bounds)
            : base(id, context)
        {
            LocationObjectId = locationObjectId;
            _transportModel = transportModel;
            _position = AddProperty("position", new Vector3Property(position));
            _usePoint = AddProperty("use_point", new Vector3Property(position));
            _bounds = AddProperty("bounds", new ActualProperty<Bounds>(bounds));
        }

        // PORTED_RVA: 0x5b91d78
        public void SetPosition(Vector3 position, Vector3 usePosition)
        {
            _position.Value = position;
            _usePoint.Value = usePosition;
        }

        // PORTED_RVA: 0x5b91dd8
        public bool CheckToSelect(BattleContext context, ILocationObject owner)
        {
            return ProcessCheckers(context, owner, context.References.LocationObjectDescriptions[LocationObjectId].UseSelectCheckers);
        }

        // PORTED_RVA: 0x5b91e60
        private bool ProcessCheckers(BattleContext context, ILocationObject owner, List<string> checkerIds)
        {
            Description.Descriptions<ILocationObjectChecker> checkers = context.References.LocationObjectCheckers;
            foreach (string checkerId in checkerIds)
            {
                if (!checkers[checkerId].Check(context, owner, this, EmptyReasoner.Default))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x6880fc8
        public T GetProperty<T>(string key)
        {
            return (T)_properties[key];
        }

        // PORTED_RVA: 0x6881230
        public bool TryGetProperty<T>(string key, out T property)
        {
            if (_properties.TryGetValue(key, out IModel value))
            {
                property = (T)value;
                return true;
            }
            property = default;
            return false;
        }

        // PORTED_RVA: 0x5b920d4
        public bool CallPreEnter(ILocationObject owner)
        {
            return OnPreEnter != null && OnPreEnter(owner);
        }

        // PORTED_RVA: 0x5b920f4
        public bool CallEnter(ILocationObject owner)
        {
            return OnEnter != null && OnEnter(owner);
        }

        // PORTED_RVA: 0x5b92114
        public bool CallExit(ILocationObject owner)
        {
            return OnExit != null && OnExit(owner);
        }

        // PORTED_RVA: 0x5b92134
        public bool CallOnStay(ILocationObject owner)
        {
            return OnStay != null && OnStay(owner);
        }

        // PORTED_RVA: 0x5b92154
        public bool CallUse(ILocationObject owner)
        {
            return OnUse != null && OnUse(owner);
        }

        // PORTED_RVA: 0x5b92174
        public bool CallAttack(ILocationObject owner)
        {
            return OnAttack != null && OnAttack(owner);
        }

        // PORTED_RVA: 0x5b92194
        public void CallDataChanged()
        {
            DataChanged?.Invoke();
        }

        // PORTED_RVA: 0x5b921b0
        public void SetUId(string uid)
        {
        }

        // PORTED_RVA: 0x5b921b4
        public override void Serialize(ISerializeWriter writer)
        {
        }
    }
}
