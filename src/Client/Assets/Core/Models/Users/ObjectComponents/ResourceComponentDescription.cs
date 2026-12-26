// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.ResourceComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class ResourceComponentDescription : ObjectComponentDescription
    {
        private readonly string _resourceId;

        // PORTED_RVA: 0x5fb710c
        public ResourceComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _resourceId = descrNode.GetString("resource_id", string.Empty);
        }

        // PORTED_RVA: 0x5fb71c4
        public string GetResourceId()
        {
            return _resourceId;
        }

        // PORTED_RVA: 0x5fb71cc
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb71d0
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
