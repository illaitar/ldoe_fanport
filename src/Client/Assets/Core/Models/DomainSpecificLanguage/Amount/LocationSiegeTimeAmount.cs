// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.LocationSiegeTimeAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class LocationSiegeTimeAmount : Amount
    {
        private readonly string _location;

        // PORTED_RVA: 0x47d8d94
        public LocationSiegeTimeAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _location = descrNode.GetString("location", string.Empty);
        }

        // PORTED_RVA: 0x47d8e24
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return References.Instance.LocationLites[_location].SiegeTime;
        }
    }
}
