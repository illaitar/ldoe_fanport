// PORTED_CLASS: Assets.Core.Models.LocationEvent.LocationEventDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.LocationEvent
{
    public abstract class LocationEventDescription : TypedDescription, ILocationEventDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        public IAmount Probability { get; }

        // PORTED_RVA: 0x5ce87c0
        protected LocationEventDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Probability = FactoryManager.Factory.Build<IAmount>(new object[] { descrNode.GetValue("probability", (object)1f) });
        }
    }
}
