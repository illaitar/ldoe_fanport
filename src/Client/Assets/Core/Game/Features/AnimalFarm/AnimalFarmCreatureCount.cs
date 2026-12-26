// PORTED_CLASS: Assets.Core.Game.Features.AnimalFarm.AnimalFarmCreatureCount
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Features.AnimalFarm
{
    public readonly struct AnimalFarmCreatureCount
    {
        // PORTED_RVA: 0x486d130
        public int Alive { get; }

        // PORTED_RVA: 0x486d138
        public int Dead { get; }

        // PORTED_RVA: 0x4869380
        public int Total => Alive + Dead;

        // PORTED_RVA: 0x486d140
        public AnimalFarmCreatureCount(int alive, int dead)
        {
            Alive = alive;
            Dead = dead;
        }
    }
}
