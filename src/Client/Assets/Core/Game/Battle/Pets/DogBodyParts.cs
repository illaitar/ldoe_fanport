// PORTED_CLASS: Assets.Core.Game.Battle.Pets.DogBodyParts
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Pets
{
    public struct DogBodyParts
    {
        public int Body;
        public int Chest;
        public int Neck;

        // PORTED_RVA: 0x4a7e0e8
        public DogBodyParts(int body, int chest, int neck)
        {
            Body = body;
            Chest = chest;
            Neck = neck;
        }
    }
}
