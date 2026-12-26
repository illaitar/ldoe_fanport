// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.OperationRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Comprasion;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class OperationRequirement : Requirement
    {
        private readonly IAmount _first;
        private readonly IAmount _second;
        private readonly IComparison _operation;

        // PORTED_RVA: 0x476b7b4
        public IAmount First => _first;

        // PORTED_RVA: 0x476b7bc
        public IAmount Second => _second;

        // PORTED_RVA: 0x476b7c4
        public IComparison Operation => _operation;

        // PORTED_RVA: 0x476b7cc
        public OperationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _first = BuildDescription<IAmount>(descrNode.GetValue("first", 0));
            _second = BuildDescription<IAmount>(descrNode.GetValue("second", 0));
            _operation = BuildTyped<IComparison>(descrNode.GetNode("operation"));
        }

        // PORTED_RVA: 0x476ba20
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return _operation.Check(_first.Generate(entity, arguments), _second.Generate(entity, arguments));
        }
    }
}
