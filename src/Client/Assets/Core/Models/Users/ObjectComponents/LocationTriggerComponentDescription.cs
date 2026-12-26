// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.LocationTriggerComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class LocationTriggerComponentDescription : ObjectComponentDescription, ITriggerComponentDescription, IObjectComponentDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly string _triggerId;

        // PORTED_RVA: 0x5fb2ea8
        public LocationTriggerComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _triggerId = descrNode.GetString("trigger_id", string.Empty);
        }

        // PORTED_RVA: 0x5fb2f60
        public void SetTrigger(LocationModel location, LocationObjectModel objectModel, bool value)
        {
            location.SetTrigger(_triggerId, value);
        }

        // PORTED_RVA: 0x5fb2f88
        public bool CheckTrigger(LocationModel location, LocationObjectModel objectModel)
        {
            return location.CheckTrigger(_triggerId);
        }

        // PORTED_RVA: 0x5fb2fa8
        public string GetTriggerId(LocationModel location, LocationObjectModel objectModel)
        {
            return _triggerId;
        }

        // PORTED_RVA: 0x5fb2fb0
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb2fb4
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
