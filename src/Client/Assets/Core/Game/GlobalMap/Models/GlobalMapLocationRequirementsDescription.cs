// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapLocationRequirementsDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models
{
    public class GlobalMapLocationRequirementsDescription : global::Assets.Core.Models.Description.DebugDictionary<string, global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>
    {
        // PORTED_RVA: 0x4841184
        public GlobalMapLocationRequirementsDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            foreach (global::System.Collections.Generic.KeyValuePair<string, object> pair in descrNode)
            {
                this[pair.Key] = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(
                    descrNode.GetNode(pair.Key).GetString("type", ""),
                    pair.Value);
            }
        }

        // PORTED_RVA: 0x483a55c
        public bool Check(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = null)
        {
            foreach (global::System.Collections.Generic.KeyValuePair<string, global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement> pair in this)
            {
                if (!pair.Value.Check(entity, arguments))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x484290c
        public bool Check(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments, out string result)
        {
            foreach (global::System.Collections.Generic.KeyValuePair<string, global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement> pair in this)
            {
                if (!pair.Value.Check(entity, arguments))
                {
                    result = pair.Key;
                    return false;
                }
            }
            result = "available";
            return true;
        }
    }
}
