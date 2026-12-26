// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.FirstEnterElapsedTimeRequirement
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class FirstEnterElapsedTimeRequirement : Requirement
    {
        private readonly double _time;

        // PORTED_RVA: 0x475f330
        public FirstEnterElapsedTimeRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _time = descrNode.GetDouble("time");
        }

        // PORTED_RVA: 0x475f3c8
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            Player player = (Player)entity;
            return GameManager.Instance.TsNow.Now - player.FirstLaunchTs >= _time;
        }
    }
}
