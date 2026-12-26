// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.ContainerLocationObject
using System;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;

namespace Assets.Core.Models.Users.LocationObject
{
    public class ContainerLocationObject : Entity.Entity, ILocationObject, IUIdentified
    {
        // PORTED_RVA: 0x607050c
        public event LocationObjectHandler OnPreEnter;

        // PORTED_RVA: 0x6070644
        public event LocationObjectHandler OnEnter;

        // PORTED_RVA: 0x607077c
        public event LocationObjectHandler OnStay;

        // PORTED_RVA: 0x60708b4
        public event LocationObjectHandler OnExit;

        // PORTED_RVA: 0x60709ec
        public event LocationObjectHandler OnUse;

        // PORTED_RVA: 0x6070b24
        public event LocationObjectHandler OnAttack;

        // PORTED_RVA: 0x6070c5c
        public event Action DataChanged;

        // PORTED_RVA: 0x6070d94
        public string UId { get; private set; }

        // PORTED_RVA: 0x6070da4
        public string LocationObjectId => Id;

        // PORTED_RVA: 0x6070dac
        public ContainerLocationObject(string id, EntityContext context)
            : base(id, context)
        {
            UId = id;
        }

        // PORTED_RVA: 0x6070ddc
        public override void Serialize(ISerializeWriter writer)
        {
        }

        // PORTED_RVA: 0x6070de0
        public void SetUId(string uid)
        {
            UId = uid;
        }

        // PORTED_RVA: 0x65e37c4
        public T GetProperty<T>(string key)
        {
            return (T)_properties[key];
        }

        // PORTED_RVA: 0x65e3a2c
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

        // PORTED_RVA: 0x6070de8
        public bool CallPreEnter(ILocationObject owner)
        {
            return OnPreEnter != null && OnPreEnter(owner);
        }

        // PORTED_RVA: 0x6070e08
        public bool CallEnter(ILocationObject owner)
        {
            return OnEnter != null && OnEnter(owner);
        }

        // PORTED_RVA: 0x6070e28
        public bool CallExit(ILocationObject owner)
        {
            return OnExit != null && OnExit(owner);
        }

        // PORTED_RVA: 0x6070e48
        public bool CallOnStay(ILocationObject owner)
        {
            return OnStay != null && OnStay(owner);
        }

        // PORTED_RVA: 0x6070e68
        public bool CallUse(ILocationObject owner)
        {
            return OnUse != null && OnUse(owner);
        }

        // PORTED_RVA: 0x6070e88
        public bool CallAttack(ILocationObject owner)
        {
            return OnAttack != null && OnAttack(owner);
        }

        // PORTED_RVA: 0x6070ea8
        public void CallDataChanged()
        {
            DataChanged?.Invoke();
        }
    }
}
