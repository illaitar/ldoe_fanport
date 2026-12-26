// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.LocalTimerCompletedRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users.LocalTimers;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class LocalTimerCompletedRequirement : Requirement
    {
        // PORTED_RVA: 0x476863c
        public string LocalTimerId { get; }

        // PORTED_RVA: 0x4768644
        public bool DefaultIfTimerNotCreated { get; }

        // PORTED_RVA: 0x476864c
        public LocalTimerCompletedRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            LocalTimerId = descrNode.GetString("local_timer_id", "");
            DefaultIfTimerNotCreated = descrNode.GetBool("default_if_timer_not_created", false);
        }

        // PORTED_RVA: 0x4768730
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (entity.Context.LocalTimersStorage.TryGetTimer(LocalTimerId, out ILocalTimer timer))
            {
                return timer.IsCompleted;
            }
            return DefaultIfTimerNotCreated;
        }
    }
}
