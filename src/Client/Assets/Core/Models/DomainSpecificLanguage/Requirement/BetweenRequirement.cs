// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.BetweenRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Comprasion;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class BetweenRequirement : Requirement
    {
        private const string MinOperationKey = "min_operation";
        private const string MaxOperationKey = "max_operation";
        private const string DefaultMinOperation = "greater";
        private const string DefaultMaxOperation = "lesser_or_equal";

        private readonly IAmount _value;
        private readonly IAmount _min;
        private readonly IAmount _max;
        private readonly IComparison _minOperation;
        private readonly IComparison _maxOperation;

        // PORTED_RVA: 0x4750aec
        public IAmount Value => _value;

        // PORTED_RVA: 0x4750af4
        public IAmount Min => _min;

        // PORTED_RVA: 0x4750afc
        public IAmount Max => _max;

        // PORTED_RVA: 0x4750b04
        public BetweenRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _value = BuildDescription<IAmount>(descrNode.GetValue("value", 0));
            _min = descrNode.TryGetValue("min", out object minObj) ? BuildDescription<IAmount>(minObj) : null;
            _max = descrNode.TryGetValue("max", out object maxObj) ? BuildDescription<IAmount>(maxObj) : null;
            _minOperation = BuildComparison(descrNode, MinOperationKey, DefaultMinOperation);
            _maxOperation = BuildComparison(descrNode, MaxOperationKey, DefaultMaxOperation);
        }

        // PORTED_RVA: 0x47510cc
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            double value = _value.Generate(entity, arguments);
            if (_min != null && !_minOperation.Check(value, _min.Generate(entity, arguments)))
            {
                return false;
            }
            if (_max != null && !_maxOperation.Check(value, _max.Generate(entity, arguments)))
            {
                return false;
            }
            return true;
        }

        // PORTED_RVA: 0x4750f28
        private IComparison BuildComparison(IDictionary<string, object> descrNode, string key, string defaultType)
        {
            if (!descrNode.TryGetValue(key, out object value))
            {
                return BuildTyped<IComparison>(new Dictionary<string, object> { { "type", defaultType } });
            }
            return BuildTyped<IComparison>((IDictionary<string, object>)value);
        }
    }
}
