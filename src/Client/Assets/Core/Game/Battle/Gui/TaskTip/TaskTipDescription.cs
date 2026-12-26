// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.TaskTipDescription
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public abstract class TaskTipDescription : TypedDescription, ITaskTipDescription
    {
        protected readonly float _priority;

        // PORTED_RVA: 0x4c98e6c
        public float Duration { get; }

        // PORTED_RVA: 0x4c98e74
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x4c953c4
        protected TaskTipDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Duration = descrNode.GetFloat("duration", 1f);
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
            _priority = descrNode.GetFloat("priority", 10f);
        }

        // PORTED_RVA: 0x4c98e7c
        public virtual bool Check(Player player, IArguments args) => Requirement.Check(player, args);

        public abstract double GetPriority(EntityContext context);
    }
}
