// PORTED_CLASS: Assets.Core.Models.Analytics.RadioDefence.RadioDefenceDamageSources
using System;

namespace Assets.Core.Models.Analytics.RadioDefence
{
    public static class RadioDefenceDamageSources
    {
        public static readonly RadioDefenceDamageSource[] All;

        // PORTED_RVA: 0x5f4bbfc
        static RadioDefenceDamageSources()
        {
            All = (RadioDefenceDamageSource[])Enum.GetValues(typeof(RadioDefenceDamageSource));
        }

        // PORTED_RVA: 0x5f4ba00
        public static string GetKey(RadioDefenceDamageSource source)
        {
            switch (source)
            {
                case RadioDefenceDamageSource.Player:
                    return "player";
                case RadioDefenceDamageSource.Npc:
                    return "npc";
                case RadioDefenceDamageSource.Turret:
                    return "turret";
                case RadioDefenceDamageSource.Traps:
                    return "traps";
                case RadioDefenceDamageSource.EventTraps:
                    return "event_traps";
                case RadioDefenceDamageSource.Furniture:
                    return "furniture";
                case RadioDefenceDamageSource.Companion:
                    return "companion";
                default:
                    throw new ArgumentOutOfRangeException("source", source, null);
            }
        }

        // PORTED_RVA: 0x5f4bb04
        public static bool TryParse(string key, out RadioDefenceDamageSource source)
        {
            for (int i = 0; i < All.Length; i++)
            {
                RadioDefenceDamageSource candidate = All[i];
                if (GetKey(candidate) == key)
                {
                    source = candidate;
                    return true;
                }
            }
            source = default;
            return false;
        }
    }
}
