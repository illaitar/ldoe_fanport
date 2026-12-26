// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.ObjectComponentDescription
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public abstract class ObjectComponentDescription : TypedDescription, IObjectComponentDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5fb4248
        private static readonly CustomStringBuilder _cache = new CustomStringBuilder(1000);

        // PORTED_RVA: 0x5fb4174
        public bool CreateController { get; }

        // PORTED_RVA: 0x5fae858
        protected ObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CreateController = descrNode.GetBool("create_controller", true);
        }

        // PORTED_RVA: 0x5faff14
        protected string GetComponentPropertyId(ILocationObject objectModel, string property)
        {
            _cache.Clear();
            _cache.Append(objectModel.UId);
            _cache.Append("_");
            _cache.Append(Id);
            _cache.Append("_");
            _cache.Append(property);
            string result = _cache.GetString();
            _cache.Clear();
            return result;
        }

        // PORTED_RVA: 0x5fb417c
        private ComponentParamId GetComponentParamId(ILocationObject objectModel, string property)
        {
            return new ComponentParamId(objectModel.UId, Id, property);
        }

        public abstract void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode);

        public abstract void ClearData(LocationModel locationModel, LocationObjectModel objectModel);

        // PORTED_RVA: 0x5fb1e34
        protected void SetPropertyId(LocationModel locationModel, ILocationObject objectModel, string property)
        {
            ComponentParamId paramId = GetComponentParamId(objectModel, property);
            string propertyId = GetComponentPropertyId(objectModel, property);
            locationModel.SetComponentParam(paramId, propertyId);
        }

        // PORTED_RVA: 0x5fb0f28
        protected string GetPropertyId(LocationModel locationModel, ILocationObject objectModel, string property)
        {
            ComponentParamId paramId = GetComponentParamId(objectModel, property);
            if (!locationModel.TryGetComponentParam(paramId, out string propertyId))
            {
                propertyId = GetComponentPropertyId(objectModel, property);
            }
            return propertyId;
        }

        // PORTED_RVA: 0x5fb1030
        protected string RemovePropertyId(LocationModel locationModel, ILocationObject objectModel, string property)
        {
            ComponentParamId paramId = GetComponentParamId(objectModel, property);
            if (locationModel.TryGetComponentParam(paramId, out string propertyId))
            {
                locationModel.RemoveComponentParam(paramId);
            }
            else
            {
                propertyId = GetComponentPropertyId(objectModel, property);
            }
            return propertyId;
        }
    }
}
