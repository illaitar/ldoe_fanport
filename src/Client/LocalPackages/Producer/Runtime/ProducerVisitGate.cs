// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerVisitGate
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;

namespace LocalPackages.Producer.Runtime
{
    internal sealed class ProducerVisitGate
    {
        private readonly List<IRequirement> _onLocations = new List<IRequirement>();

        // PORTED_RVA: 0x5f12020
        public ProducerVisitGate(string location) : this(new[] { location })
        {
        }

        // PORTED_RVA: 0x5f120a8
        public ProducerVisitGate(IReadOnlyList<string> locations)
        {
            foreach (string location in locations)
            {
                if (string.IsNullOrEmpty(location))
                    continue;

                Dictionary<string, object> raw = new Dictionary<string, object>
                {
                    ["type"] = "current_location",
                    ["location"] = location
                };
                _onLocations.Add(FactoryManager.Factory.Build<IRequirement>("current_location", raw));
            }
        }

        // PORTED_RVA: 0x5f125e4
        public ProducerScope Resolve(ProducerTask owner)
        {
            if (_onLocations.Count == 0)
                return owner?.RuntimeProducer?.RunScope;

            if (owner == null || owner.Context == null)
                return null;

            IEntityContext entityContext = owner.Context.EntityContext;
            if (entityContext == null)
                return null;

            ProducerScope currentVisit = entityContext.ProducerScopes?.CurrentVisit;
            if (currentVisit == null)
                return null;

            foreach (IRequirement requirement in _onLocations)
            {
                if (requirement.Check(owner.Context.Entity, owner.Context.Arguments))
                    return currentVisit;
            }

            return null;
        }
    }
}
