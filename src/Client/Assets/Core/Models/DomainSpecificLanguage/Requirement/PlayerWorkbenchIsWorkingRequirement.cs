// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlayerWorkbenchIsWorkingRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PlayerWorkbenchIsWorkingRequirement : Requirement
    {
        private readonly string _playerWorkbenchId;

        // PORTED_RVA: 0x4771cdc
        public string PlayerWorkbenchId => _playerWorkbenchId;

        // PORTED_RVA: 0x4771ce4
        public PlayerWorkbenchIsWorkingRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _playerWorkbenchId = descrNode.GetString("player_workbench_id", "");
        }

        // PORTED_RVA: 0x4771d94
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (entity.Context.Player.PlayerWorkbenches.TryGetExistingPlayerWorkbench(_playerWorkbenchId, out IWorkbench workbench))
            {
                return workbench.Working;
            }
            return false;
        }
    }
}
