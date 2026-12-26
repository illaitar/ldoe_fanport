// PORTED_CLASS: Client.Models.Users.EventModel.EventModelGlobalTimerDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalTimers;
using Extensions;
using UnityEngine.Pool;

namespace Client.Models.Users.EventModel
{
    public sealed class EventModelGlobalTimerDescription : TypedDescription, IGlobalTimerDescription
    {
        // PORTED_RVA: 0x4a1f63c
        public string Model { get; }

        // PORTED_RVA: 0x4a1f644
        public EventModelGlobalTimerDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Model = descrNode.GetString("model", string.Empty);
        }

        // PORTED_RVA: 0x4a1f6e4
        public global::Models.Model.GlobalTimers.IGlobalTimer CreateGlobalTimer(string id, IEntityContext context)
        {
            return ResolveTargetTimer(context.References.EventModelRules).CreateGlobalTimer(id, context);
        }

        // PORTED_RVA: 0x4a1f820
        private IGlobalTimerDescription ResolveTargetTimer(Descriptions<EventModelRuleDescription> rules)
        {
            using (HashSetPool<string>.Get(out HashSet<string> visited))
            {
                IGlobalTimerDescription current = this;
                while (current is EventModelGlobalTimerDescription timerDescr)
                {
                    if (!visited.Add(timerDescr.Model))
                    {
                        throw new InvalidOperationException($"Global timers of type 'event_model' form a cycle on '{timerDescr.Model}'");
                    }
                    if (!rules.TryGetValue(timerDescr.Model, out EventModelRuleDescription rule) || rule.AvailabilityProvider.GlobalTimer == null)
                    {
                        throw new InvalidOperationException($"Event model '{timerDescr.Model}' referenced by 'event_model' global timer has no availability global timer");
                    }
                    current = rule.AvailabilityProvider.GlobalTimer;
                }
                return current;
            }
        }
    }
}
