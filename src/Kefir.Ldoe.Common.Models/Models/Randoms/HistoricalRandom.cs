// PORTED_CLASS: Models.Randoms.HistoricalRandom
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Random;

namespace Models.Randoms
{
    public class HistoricalRandom : DescribedModel<DictionaryProperty, IRandomDescription>, IRandom, IDescribedModel<IRandomDescription>, IModel, IProperty, IIdentified, IDescribed<IRandomDescription>
    {
        private readonly LongProperty _startSeed;
        private readonly LongProperty _increment;

        // PORTED_RVA: 0x8afc5a0
        public uint Seed => (uint)(_increment.Value + _startSeed.Value);

        // PORTED_RVA: 0x8afc5f8
        public uint StartSeed => (uint)_startSeed.Value;

        // PORTED_RVA: 0x8af4700
        public uint SeedIncrement => (uint)_increment.Value;

        // PORTED_RVA: 0x8afc7a8
        public double Next
        {
            get
            {
                if (StartSeed == 0u)
                {
                    GenerateSeed();
                }
                else
                {
                    _increment.Value++;
                }
                return _description.GetNext(Seed);
            }
        }

        // PORTED_RVA: 0x8af3f40
        public HistoricalRandom(string id, IEntity entity, IRandomDescription description)
            : base(entity, description, new DictionaryProperty(id))
        {
            _startSeed = new LongProperty("start_seed", 0L);
            _increment = new LongProperty("increment", 0L);
            _data.AddProperty(_startSeed);
            _data.AddProperty(_increment);
            CompleteChanges();
        }

        // PORTED_RVA: 0x8af49cc
        public void SetIncrement(uint seedIncrement)
        {
            _increment.Value = seedIncrement;
        }

        // PORTED_RVA: 0x8afc640
        public void GenerateSeed()
        {
            if (_startSeed.Value == 0L)
            {
                _startSeed.Value = _description.Seed.Generate(_entity);
            }
        }

        // PORTED_RVA: 0x8af45f4
        public int GetFromRange(int max, int min = 0)
        {
            return (int)(Next * (max - min)) + min;
        }
    }
}
