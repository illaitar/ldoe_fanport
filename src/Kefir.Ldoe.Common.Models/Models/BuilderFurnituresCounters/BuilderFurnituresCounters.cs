// PORTED_CLASS: Models.BuilderFurnituresCounters.BuilderFurnituresCounters
using System.Collections.Generic;
using Framework.Legacy.Ecs.Collection;
using Models.Model.BuilderLimit;
using Models.Model.FurnitureDescription;

namespace Models.BuilderFurnituresCounters
{
    public class BuilderFurnituresCounters : IBuilderFurnituresCounters
    {
        private readonly IModels<IBuilderLimit> _counters;
        private readonly IDictionary<BuilderFurnituresCountersHandler, BuilderLimitChangedHandler> _proxyHandlers = new Dictionary<BuilderFurnituresCountersHandler, BuilderLimitChangedHandler>();

        // PORTED_RVA: 0x8c4d1bc
        // PORTED_RVA: 0x8c4d5e4
        public event BuilderFurnituresCountersHandler CounterChanged
        {
            add
            {
                BuilderLimitChangedHandler proxy = (counter, oldAmount, newAmount) => value(counter.Description, oldAmount, newAmount);
                _proxyHandlers.Add(value, proxy);
                foreach (IBuilderLimit counter in _counters)
                {
                    counter.AmountChanged += proxy;
                }
            }
            remove
            {
                if (!_proxyHandlers.TryGetValue(value, out BuilderLimitChangedHandler proxy))
                {
                    return;
                }
                _proxyHandlers.Remove(value);
                foreach (IBuilderLimit counter in _counters)
                {
                    counter.AmountChanged -= proxy;
                }
            }
        }

        // PORTED_RVA: 0x8c4d120
        public BuilderFurnituresCounters(IModels<IBuilderLimit> counters)
        {
            _counters = counters;
        }

        // PORTED_RVA: 0x8c4d9f0
        public int Get(IFurnitureDescription furniture)
        {
            return _counters[furniture.Id].Amount;
        }
    }
}
