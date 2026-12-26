// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.LocationObjectTriggerComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class LocationObjectTriggerComponentDescription : ObjectComponentDescription, ITriggerComponentDescription, IObjectComponentDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly string _triggerId;

        // PORTED_RVA: 0x5faed1c
        public LocationObjectTriggerComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _triggerId = descrNode.GetString("trigger_id", string.Empty);
        }

        // PORTED_RVA: 0x5fb29ac
        public void SetTrigger(LocationModel location, LocationObjectModel objectModel, bool value)
        {
            location.SetTrigger(GetTriggerId(location, objectModel), value);
        }

        // PORTED_RVA: 0x5fb29f4
        public bool CheckTrigger(LocationModel location, LocationObjectModel objectModel)
        {
            return location.CheckTrigger(GetTriggerId(location, objectModel));
        }

        // PORTED_RVA: 0x5fb29ec
        public string GetTriggerId(LocationModel location, LocationObjectModel objectModel)
        {
            return GetPropertyId(location, objectModel, _triggerId);
        }

        // PORTED_RVA: 0x5fb2a20
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
            SetPropertyId(locationModel, objectModel, _triggerId);
        }

        // PORTED_RVA: 0x5fb2a28
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
            locationModel.RemoveTrigger(RemovePropertyId(locationModel, objectModel, _triggerId));
        }
    }
}
