// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.EventModelAvailableRequirement
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Client.Models.Users.EventModel;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class EventModelAvailableRequirement : Requirement
    {
        public enum Filter
        {
            None = 0,
            GlobalTimer = 1,
            Tutor = 2,
            PlayerLevel = 3,
            CustomRequirement = 4,
        }

        // PORTED_RVA: 0x475c378
        public string Model { get; }

        // PORTED_RVA: 0x475c380
        public Filter FilterBy { get; }

        // PORTED_RVA: 0x475c388
        public EventModelAvailableRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Model = descrNode.GetString("model", "");
            FilterBy = descrNode.GetEnum<Filter>("filter_by", null).AssertIsTrue("Filter is not specified for requirement with '{0}' type", "event_model_available");
        }

        // PORTED_RVA: 0x475c50c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            EventModelContext context = entity.Context.Player.EventModelStorage.GetModel<IEventModel>(Model).Context;
            switch (FilterBy)
            {
                case Filter.None:
                    return context.CheckGlobalTimerAvailability()
                        && context.CheckTutorCompletion()
                        && context.CheckRequiredPlayerLevel()
                        && context.CheckCustomRequirement();
                case Filter.GlobalTimer:
                    return context.CheckGlobalTimerAvailability();
                case Filter.Tutor:
                    return context.CheckTutorCompletion();
                case Filter.PlayerLevel:
                    return context.CheckRequiredPlayerLevel();
                case Filter.CustomRequirement:
                    return context.CheckCustomRequirement();
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}
