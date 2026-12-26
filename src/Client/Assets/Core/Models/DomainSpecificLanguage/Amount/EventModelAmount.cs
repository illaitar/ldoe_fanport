// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.EventModelAmount
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Client.Models.Users.EventModel;
using Extensions;
using Models.Model.GlobalTimers;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public sealed class EventModelAmount : Amount
    {
        public enum Selector
        {
            BeginTs = 0,
            EndTs = 1,
            RequiredPlayerLevel = 2,
        }

        private readonly IDebugLogger _logger;

        // PORTED_RVA: 0x47d00c8
        public string Model { get; }

        // PORTED_RVA: 0x47d00d0
        public Selector Select { get; }

        // PORTED_RVA: 0x47d00d8
        public EventModelAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Model = descrNode.GetString("model", string.Empty);
            Select = descrNode.GetEnum<Selector>("select").AssertIsTrue("Selector is not specified for amount with '{0}' type", "event_model");
        }

        // PORTED_RVA: 0x47d020c
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            IEventModel eventModel = entity.Context.Player.EventModelStorage.GetModel<IEventModel>(Model);

            // PORTED_RVA: 0x47d050c
            IGlobalTimer GetAvailabilityGlobalTimer()
            {
                eventModel.Context.TryGetAvailabilityGlobalTimer(out IGlobalTimer timer);
                return timer;
            }

            switch (Select)
            {
                case Selector.BeginTs:
                    return GetAvailabilityGlobalTimer().BeginTs.TotalSeconds;
                case Selector.EndTs:
                    return GetAvailabilityGlobalTimer().GetNearestEndTs().TotalSeconds;
                case Selector.RequiredPlayerLevel:
                    return eventModel.Context.TryGetPlayerLevelRequired(out var levelInfo) ? levelInfo.Item1 : 0.0;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}
