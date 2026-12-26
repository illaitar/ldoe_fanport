// PORTED_CLASS: Client.Models.Users.EventModel.EventModelDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Client.Models.Users.EventModel
{
    public abstract class EventModelDescription : Description, IEventModelDescription, IDescription
    {
        // PORTED_RVA: 0x4a1f62c
        public virtual float UpdateRate => 2f;

        // PORTED_RVA: 0x4a1f634
        protected EventModelDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        public abstract IEventModel CreateModel(EventModelContext context, IDictionary<string, object> initNode);
    }
}
