// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.TempObjectComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class TempObjectComponentDescription : LocationObjectTriggerComponentDescription
    {
        // PORTED_RVA: 0x5fb8638
        public TempObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5fb863c
        public bool IsAvailable(LocationModel location, LocationObjectModel objectModel)
        {
            return location.CheckTrigger(GetTempTriggerId(objectModel)) || CheckTrigger(location, objectModel);
        }

        // PORTED_RVA: 0x5fb86f4
        public void SetTemplate(LocationModel location, LocationObjectModel objectModel)
        {
            location.SetTrigger(GetTempTriggerId(objectModel), true, true);
        }

        // PORTED_RVA: 0x5fb8728
        public void ResetTemplate(LocationModel location, LocationObjectModel objectModel)
        {
            location.SetTrigger(GetTempTriggerId(objectModel), false, true);
        }

        // PORTED_RVA: 0x5fb869c
        private string GetTempTriggerId(LocationObjectModel objectModel)
        {
            return GetComponentPropertyId(objectModel, "temp");
        }

        // PORTED_RVA: 0x5fb875c
        public void SetActive(LocationModel location, LocationObjectModel objectModel)
        {
            ResetTemplate(location, objectModel);
            SetTrigger(location, objectModel, true);
        }

        // PORTED_RVA: 0x5fb8790
        public override void ClearData(LocationModel location, LocationObjectModel objectModel)
        {
            location.RemoveTrigger(GetTempTriggerId(objectModel));
            base.ClearData(location, objectModel);
        }
    }
}
