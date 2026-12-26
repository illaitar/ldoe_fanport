// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.GlobalTimerHasCompletionsRequirement
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Extensions;
using Models.Model.GlobalTimers;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class GlobalTimerHasCompletionsRequirement : Requirement
    {
        private readonly IAmount _relativeTsAmount;

        // PORTED_RVA: 0x4761874
        public string GlobalTimerId { get; }

        // PORTED_RVA: 0x476187c
        public GlobalTimerHasCompletionsRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            GlobalTimerId = descrNode.GetString("global_timer_id", "");
            _relativeTsAmount = BuildTyped<IAmount>(descrNode.GetNode("relative_ts_amount"));
        }

        // PORTED_RVA: 0x4761990
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IGlobalTimer globalTimer = entity.Context.GlobalTimersModelView.GlobalTimers[GlobalTimerId];
            double relativeTs = _relativeTsAmount.Generate(entity, arguments);
            return globalTimer.GetCompletionInfo(TimeSpan.FromSeconds((long)relativeTs)).Item1;
        }
    }
}
