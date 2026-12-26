// PORTED_CLASS: Assets.Core.Models.Pets.Breeds.DogBreeds
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.Pets.Breeds
{
    public class DogBreeds
    {
        private Descriptions<DogBreedDescription> _breeds;
        private IDictionary<int, string> _breedsNumbersMap;

        // PORTED_RVA: 0x5cbb050
        public DogBreeds(IDictionary<string, object> descrNode)
        {
            _breeds = global::Assets.Core.Models.Description.Description.CreateDescriptions<DogBreedDescription>(descrNode);
            _breedsNumbersMap = new Dictionary<int, string>();
            foreach (KeyValuePair<string, DogBreedDescription> pair in _breeds)
            {
                _breedsNumbersMap.Add(pair.Value.BreedNumber, pair.Key);
            }
        }

        // PORTED_RVA: 0x5cb1430
        public IDogBreedDescription GetBreed(string key)
        {
            return _breeds[key];
        }

        // PORTED_RVA: 0x5cbb2c4
        public IDogBreedDescription GetBreedByNumber(int breedNumber)
        {
            return GetBreed(_breedsNumbersMap[breedNumber]);
        }
    }
}
