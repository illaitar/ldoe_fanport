// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.BlackboardTimerNodeConditionDescription
using System;
using System.Collections.Generic;
using System.Globalization;
using Kefir.Blackboard;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class BlackboardTimerNodeConditionDescription : PoolableBehaviourNodeConditionDescription<BlackboardTimerNodeCondition>
    {
        private readonly double _minConstant;
        private readonly string _minKey;
        private readonly double _maxConstant;
        private readonly string _maxKey;

        // PORTED_RVA: 0x46bb364
        public BlackboardTimerNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            (_minConstant, _minKey) = ParseField(descrNode, "min");
            (_maxConstant, _maxKey) = ParseField(descrNode, "max");
        }

        // PORTED_RVA: 0x46bb204
        public double GetMin(Blackboard blackboard)
        {
            if (string.IsNullOrEmpty(_minKey))
            {
                return _minConstant;
            }

            return blackboard.TryGetValue<double>(_minKey, out double value) ? value : 0.0;
        }

        // PORTED_RVA: 0x46bb280
        public double GetMax(Blackboard blackboard)
        {
            if (string.IsNullOrEmpty(_maxKey))
            {
                return _maxConstant;
            }

            return blackboard.TryGetValue<double>(_maxKey, out double value) ? value : 0.0;
        }

        // PORTED_RVA: 0x46bb434
        private static (double, string) ParseField(IDictionary<string, object> descrNode, string field)
        {
            if (descrNode.TryGetValue(field, out object value) && value != null)
            {
                if (value is string key)
                {
                    return (0.0, key);
                }

                return (Convert.ToDouble(value, CultureInfo.InvariantCulture), null);
            }

            return (0.0, null);
        }
    }
}
