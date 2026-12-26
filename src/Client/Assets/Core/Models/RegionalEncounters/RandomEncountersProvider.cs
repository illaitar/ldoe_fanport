// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RandomEncountersProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Client.Models.Randoms;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RandomEncountersProvider : IEncountersProvider
    {
        private readonly EntityContext _context;
        private readonly IRandomModel _randomModel;
        private readonly List<ValueTuple<IWeighted, double>> _cachedWeightedElements;

        // PORTED_RVA: 0x5e127e8
        public RandomEncountersProvider(EntityContext context, IRandomModel randomModel)
        {
            _cachedWeightedElements = new List<ValueTuple<IWeighted, double>>();
            _context = context;
            _randomModel = randomModel;
        }

        // PORTED_RVA: 0x6801b14
        public bool TryGet<T>(IEnumerable<T> inputElements, out IEnumerable<T> outputElements) where T : class, IWeighted
        {
            outputElements = null;
            if (!inputElements.Any())
            {
                return false;
            }

            outputElements = GetRandomElements(inputElements);
            return true;
        }

        // PORTED_RVA: 0x6801a88
        // PORTED_RVA: 0x69c6404
        // PORTED_RVA: 0x82631a0
        // PORTED_RVA: 0x82631d4
        // PORTED_RVA: 0x82631f0
        // PORTED_RVA: 0x82636bc
        // PORTED_RVA: 0x826376c
        // PORTED_RVA: 0x8263774
        // PORTED_RVA: 0x82637a8
        // PORTED_RVA: 0x82637b0
        // PORTED_RVA: 0x8263858
        private IEnumerable<T> GetRandomElements<T>(IEnumerable<T> elements) where T : class, IWeighted
        {
            HashSet<T> used = null;
            foreach (T _ in elements)
            {
                T element = GetRandomElement(elements);
                yield return element;
                used ??= new HashSet<T>();
                used.Add(element);
                elements = elements.Where(e => !used.Contains(e));
            }
        }

        // PORTED_RVA: 0x68017a4
        // PORTED_RVA: 0x6801930
        private T GetRandomElement<T>(IEnumerable<T> elements) where T : class, IWeighted
        {
            _cachedWeightedElements.AddRange(elements.Select(element => new ValueTuple<IWeighted, double>(element, element.Weight.Generate(_context.Player, _context.Arguments))));
            T result = (T)_randomModel.GetRandomElement(_cachedWeightedElements);
            _cachedWeightedElements.Clear();
            return result;
        }
    }
}
