// PORTED_CLASS: Assets.Core.Models.Description.TypedDescription
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Description
{
    public abstract class TypedDescription : Description, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5e1fae8
        public string Type { get; }

        // PORTED_RVA: 0x5e1faf0
        protected TypedDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Type = descrNode.GetString("type", "");
        }

        // PORTED_RVA: 0x5e1fb98
        protected TypedDescription(string id, string type) : base(id, Consts.EmptyNode)
        {
            Type = type;
        }
    }
}
