// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.SetSbyteComponentActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class SetSbyteComponentActionDescription : LocationActionDescriptionBase
    {
        public string Component
        {
            // PORTED_RVA: 0x45e2c6c
            get;
        }

        public sbyte Value
        {
            // PORTED_RVA: 0x45e2c74
            get;
        }

        // PORTED_RVA: 0x45e2c7c
        public SetSbyteComponentActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Component = descrNode.GetString("component");
            Value = (sbyte)descrNode.GetInt("value");
        }
    }
}
