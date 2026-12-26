// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlayerWorkbenchEntityRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PlayerWorkbenchEntityRequirement : Requirement, IWrappedRequirement, IRequirement, ITyped
    {
        private readonly IRequirement _requirement;
        private readonly string _playerWorkbenchId;

        // PORTED_RVA: 0x4771a38
        public PlayerWorkbenchEntityRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _requirement = BuildTyped<IRequirement>(descrNode.GetNode("requirement"));
            _playerWorkbenchId = descrNode.GetString("player_workbench_id", "");
        }

        // PORTED_RVA: 0x4771b48
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return _requirement.Check(GetEntity(entity, arguments), arguments);
        }

        // PORTED_RVA: 0x4771cd4
        public IRequirement GetWrappedRequirement(IArguments arguments = null)
        {
            return _requirement;
        }

        // PORTED_RVA: 0x4771c10
        public IEntity GetEntity(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.Player.PlayerWorkbenches.GetOrCreate(_playerWorkbenchId);
        }
    }
}
