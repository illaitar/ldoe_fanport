// PORTED_CLASS: Assets.Core.Game.Battle.Pets.DogGenerationData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;

namespace Assets.Core.Game.Battle.Pets
{
    public struct DogGenerationData : IEquatable<DogGenerationData>
    {
        public readonly int Gender;
        public readonly int Body;
        public readonly int Color;
        public readonly int Chest;
        public readonly int Neck;

        // PORTED_RVA: 0x4a7e07c
        public DogGenerationData(int gender, int body, int color, int chest, int neck)
        {
            Gender = gender;
            Body = body;
            Color = color;
            Chest = chest;
            Neck = neck;
        }

        // PORTED_RVA: 0x4a7e08c
        public bool Equals(DogGenerationData other)
        {
            return Gender == other.Gender &&
                   Body == other.Body &&
                   Color == other.Color &&
                   Chest == other.Chest &&
                   Neck == other.Neck;
        }
    }
}
