// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.ExpiringBuildingComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public sealed class ExpiringBuildingComponentDescription : ObjectComponentDescription, IBuildingComponentDescription, IObjectComponentDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5faf864
        public IAmount ExpiringTs { get; }

        // PORTED_RVA: 0x5faf86c
        public ExpiringBuildingComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ExpiringTs = BuildTypedDescription<IAmount>(descrNode.GetNode("expiring_ts"));
        }

        // PORTED_RVA: 0x5faf928
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5faf92c
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
