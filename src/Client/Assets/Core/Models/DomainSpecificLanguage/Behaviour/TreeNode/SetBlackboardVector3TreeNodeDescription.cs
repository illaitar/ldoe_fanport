// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetBlackboardVector3TreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetBlackboardVector3TreeNodeDescription : BehaviourTreeNodeDescription<SetBlackboardVector3TreeNode>
    {
        // PORTED_RVA: 0x4680ab4
        public string Key { get; }

        // PORTED_RVA: 0x4680abc
        public IPointOfInterest Value { get; }

        // PORTED_RVA: 0x4680ac4
        public SetBlackboardVector3TreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
            Value = ParseValue(descrNode.GetValue("value", (object)null));
        }

        // PORTED_RVA: 0x4680bac
        private static IPointOfInterest ParseValue(object raw)
        {
            if (raw is IDictionary<string, object> dictionary)
            {
                string type = dictionary.GetString("type", string.Empty);
                return FactoryManager.Factory.Build<IPointOfInterest>(type, new object[] { dictionary });
            }

            Dictionary<string, object> dict = new Dictionary<string, object>();
            if (raw == null)
            {
                raw = new List<object> { 0f, 0f, 0f };
            }

            dict["point"] = raw;
            return new SimplePointOfInterest(dict);
        }
    }
}
