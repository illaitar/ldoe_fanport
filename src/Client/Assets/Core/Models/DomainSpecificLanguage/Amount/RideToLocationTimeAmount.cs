// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.RideToLocationTimeAmount
using System.Collections.Generic;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Transport;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class RideToLocationTimeAmount : MoveToLocationTimeAmount
    {
        // PORTED_RVA: 0x47e4e0c
        public RideToLocationTimeAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47e4e10
        protected override float GetSpeed(IEntity entity, GlobalMapDescription globalMapDescription)
        {
            TransportModel transport = entity.Get<TransportModels>("transport").GetGlobalMapTransport();
            return transport == null ? globalMapDescription.MaxSpeed : transport.TransportDescription.RideSpeed;
        }
    }
}
