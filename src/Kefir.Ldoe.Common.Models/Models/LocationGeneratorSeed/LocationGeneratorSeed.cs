// PORTED_CLASS: Models.LocationGeneratorSeed.LocationGeneratorSeed
namespace Models.LocationGeneratorSeed
{
    public class LocationGeneratorSeed : ILocationGeneratorSeed
    {
        private uint _proceduralSeed;
        private uint _seed;

        // PORTED_RVA: 0x8c0e7b4
        public LocationGeneratorSeed()
        {
        }

        // PORTED_RVA: 0x8c0e794
        public uint Generate()
        {
            return _proceduralSeed + _seed++;
        }

        // PORTED_RVA: 0x8c0e7ac
        public void SetProceduralSeed(uint proceduralSeed)
        {
            _proceduralSeed = proceduralSeed;
        }
    }
}
