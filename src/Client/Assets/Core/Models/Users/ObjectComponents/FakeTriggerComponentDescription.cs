// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.FakeTriggerComponentDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.Typed;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class FakeTriggerComponentDescription : ObjectComponentDescription, ITriggerComponentDescription, IObjectComponentDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5fafc60
        public event Action<bool> TriggerChanged;

        // PORTED_RVA: 0x5fafdc0
        public FakeTriggerComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5fafe2c
        public void SetTrigger(LocationModel location, LocationObjectModel objectModel, bool value)
        {
            location.SetTrigger(GetTriggerId(location, objectModel), value, true);
            TriggerChanged?.Invoke(value);
        }

        // PORTED_RVA: 0x5fafeec
        public bool CheckTrigger(LocationModel location, LocationObjectModel objectModel)
        {
            return location.CheckTrigger(GetTriggerId(location, objectModel));
        }

        // PORTED_RVA: 0x5fafe94
        public string GetTriggerId(LocationModel location, LocationObjectModel objectModel)
        {
            return GetComponentPropertyId(objectModel, "fake");
        }

        // PORTED_RVA: 0x5fb00e8
        public override void SetData(LocationModel location, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb00ec
        public override void ClearData(LocationModel location, LocationObjectModel objectModel)
        {
            location.RemoveTrigger(GetTriggerId(location, objectModel));
        }
    }
}
