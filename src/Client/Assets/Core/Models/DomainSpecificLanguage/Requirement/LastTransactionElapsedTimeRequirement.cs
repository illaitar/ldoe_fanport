// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.LastTransactionElapsedTimeRequirement
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class LastTransactionElapsedTimeRequirement : Requirement
    {
        public readonly double Time;

        // PORTED_RVA: 0x4768078
        public LastTransactionElapsedTimeRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Time = descrNode.GetDouble("time");
        }

        // PORTED_RVA: 0x476810c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            Player player = (Player)entity;
            return GameManager.Instance.TsNow.Now - player.LastTransactionTs >= Time;
        }
    }
}
