// PORTED_CLASS: Assets.Core.Game.Battle.WorkbenchHasFreeSkipsNodeCondition
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class WorkbenchHasFreeSkipsNodeCondition : TypedDescription, IBehaviourConditionDescription
    {
        private readonly IRequirement _freeSkipsRequirement;

        // PORTED_RVA: 0x4a49abc
        public WorkbenchHasFreeSkipsNodeCondition(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            _freeSkipsRequirement = FactoryManager.Factory.Build<IRequirement>("workbench_has_free_skips", EmptyRaw.Default);
        }

        // PORTED_RVA: 0x4a49c9c
        public bool Check(Player player)
        {
            return _freeSkipsRequirement.Check(player, player.Context.Arguments);
        }
    }
}
