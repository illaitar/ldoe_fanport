// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.BlackboardRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class BlackboardRequirement : Requirement
    {
        private readonly string _key;
        private readonly int _value;
        private readonly string _comparison;

        // PORTED_RVA: 0x478024c
        public BlackboardRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _key = descrNode.GetString("key", "");
            _value = descrNode.GetInt("value", 0);
            _comparison = descrNode.GetString("comparison", ">=");
        }

        // PORTED_RVA: 0x478037c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (arguments == null)
            {
                return false;
            }
            IProducerContext producerContext = arguments.Get<IProducerContext>("producer_context");
            if (producerContext == null)
            {
                return false;
            }
            int current = producerContext.Get<int>(_key);
            return Compare(current, _value, _comparison);
        }

        // PORTED_RVA: 0x4780510
        private static bool Compare(int current, int target, string op)
        {
            if (op == ">=")
            {
                return current >= target;
            }
            if (op == ">")
            {
                return current > target;
            }
            if (op == "==")
            {
                return current == target;
            }
            if (op == "<=")
            {
                return current <= target;
            }
            if (op == "<")
            {
                return current < target;
            }
            if (op == "!=")
            {
                return current != target;
            }
            return current >= target;
        }
    }
}
