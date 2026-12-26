// PORTED_CLASS: Assets.Core.Game.Battle.Cats.CatViewGenerationData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;

namespace Assets.Core.Game.Battle.Cats
{
    public readonly struct CatViewGenerationData : IEquatable<CatViewGenerationData>
    {
        public readonly int Body;
        public readonly int Color;
        public readonly int Neck;
        public readonly int Gender;

        // PORTED_RVA: 0x4be54bc
        public CatViewGenerationData(int body, int color, int neck, int gender = 0)
        {
            Body = body;
            Color = color;
            Neck = neck;
            Gender = gender;
        }

        // PORTED_RVA: 0x4be738c
        public bool Equals(CatViewGenerationData other)
        {
            return Body == other.Body &&
                   Color == other.Color &&
                   Neck == other.Neck &&
                   Gender == other.Gender;
        }

        // PORTED_RVA: 0x4be73d0
        public override int GetHashCode()
        {
            return HashCode.Combine(Body, Color, Neck, Gender);
        }
    }
}
