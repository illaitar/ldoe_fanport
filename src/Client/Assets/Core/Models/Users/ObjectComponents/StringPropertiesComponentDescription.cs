// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.StringPropertiesComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public sealed class StringPropertiesComponentDescription : ObjectComponentDescription
    {
        // PORTED_RVA: 0x5fb8258
        public List<string> PropertiesIds { get; }

        // PORTED_RVA: 0x5fb8260
        public string ResetGlobalTimerId { get; }

        // PORTED_RVA: 0x5fb8268
        public StringPropertiesComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PropertiesIds = descrNode.GetStringList("properties_ids");
            ResetGlobalTimerId = descrNode.GetString("reset_global_timer_id", string.Empty);
        }

        // PORTED_RVA: 0x5fb835c
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
            foreach (string propertyId in PropertiesIds)
            {
                objectModel.SetProperty(propertyId, new StringProperty(itemNode.GetString(propertyId, string.Empty)));
            }
            locationModel.Context.LocalTimersStorage.RentObserverTimer(GetResetLocalTimerId(objectModel), ResetGlobalTimerId);
        }

        // PORTED_RVA: 0x5fb85ec
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
            locationModel.Context.LocalTimersStorage.ReleaseTimer(GetResetLocalTimerId(objectModel));
        }

        // PORTED_RVA: 0x5fb857c
        public string GetResetLocalTimerId(LocationObjectModel objectModel)
        {
            return objectModel.UId + "_" + objectModel.Id + "_reset_timer";
        }
    }
}
