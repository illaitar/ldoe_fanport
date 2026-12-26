// PORTED_CLASS: LdoeClient.Models.Builder.BuilderFurnituresModel
using System.Collections.Generic;
using Models.BuilderFurnitures;
using Models.BuilderFurnituresCounters;
using Models.Model.FurnitureDescription;

namespace LdoeClient.Models.Builder
{
    public class BuilderFurnituresModel : IBuilderFurnituresModel
    {
        private IBuilderFurnitures _furnitures;
        private readonly IEnumerable<(IFurnitureDescription, int)> _emptyEnumerable;

        public event BuilderFurnituresCountersHandler CounterChanged
        {
            // PORTED_RVA: 0x89e86f0
            add
            {
                if (_furnitures != null)
                {
                    _furnitures.Counters.CounterChanged += value;
                }
            }
            // PORTED_RVA: 0x89e8818
            remove
            {
                if (_furnitures != null)
                {
                    _furnitures.Counters.CounterChanged -= value;
                }
            }
        }

        // PORTED_RVA: 0x89e8944
        public IEnumerable<(IFurnitureDescription, int)> AvailableFurnituresForBuild =>
            _furnitures != null ? _furnitures.Limits.AvailableFurnituresForBuild : _emptyEnumerable;

        // PORTED_RVA: 0x89e8a6c
        public void Init(IBuilderFurnitures furnitures)
        {
            _furnitures = furnitures;
        }

        // PORTED_RVA: 0x89e8a74
        public void Clear()
        {
            _furnitures = null;
        }

        // PORTED_RVA: 0x89e8a80
        public BuilderFurnituresModel()
        {
            _emptyEnumerable = new List<(IFurnitureDescription, int)>();
        }
    }
}
