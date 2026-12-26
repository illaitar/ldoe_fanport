// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.EventTimeAmount
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class EventTimeAmount : Amount
    {
        private readonly string _event;

        public string Event
        {
            // PORTED_RVA: 0x47d05cc
            get => _event;
        }

        private double TsNow
        {
            // PORTED_RVA: 0x47d084c
            get => GameManager.Instance.TsNow.Now;
        }

        // PORTED_RVA: 0x47d05d4
        public EventTimeAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _event = descrNode.GetString("event", string.Empty);
        }

        // PORTED_RVA: 0x47d0660
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<GlobalMapMovement>("global_map").Events[_event].Ts - TsNow;
        }
    }
}
