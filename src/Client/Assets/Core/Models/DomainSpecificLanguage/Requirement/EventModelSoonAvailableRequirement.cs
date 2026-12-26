// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.EventModelSoonAvailableRequirement
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.LiveOpsEvent;
using Extensions;
using Models.Model.GlobalTimers;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class EventModelSoonAvailableRequirement : Requirement
    {
        public const int DefaultBeforeBeginTsOffset = 432000;
        private readonly IDebugLogger _logger;

        // PORTED_RVA: 0x475c760
        public string Model { get; }

        // PORTED_RVA: 0x475c768
        public int BeforeBeginTsOffset { get; }

        // PORTED_RVA: 0x475c770
        public EventModelSoonAvailableRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Model = descrNode.GetString("model", "");
            BeforeBeginTsOffset = descrNode.GetInt("before_begin_ts_offset", DefaultBeforeBeginTsOffset);
        }

        // PORTED_RVA: 0x475c858
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            LiveOpsEventModel model = entity.Context.Player.EventModelStorage.GetModel<LiveOpsEventModel>(Model);
            model.Context.TryGetAvailabilityGlobalTimer(out IGlobalTimer globalTimer);
            return globalTimer.GetActivityInfo().Item1 || globalTimer.GetBeforeActivityInfo(TimeSpan.FromSeconds(BeforeBeginTsOffset)).Item1;
        }
    }
}
