// PORTED_CLASS: Assets.Core.Game.Features.EasterTurkey.EasterTurkeySpawnResult
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Features.EasterTurkey
{
    public struct EasterTurkeySpawnResult
    {
        public readonly EasterTurkeySpawnFailReason FailReason;

        // PORTED_RVA: 0x4868f8c
        public bool IsSuccess => FailReason == EasterTurkeySpawnFailReason.None;

        // PORTED_RVA: 0x4868f9c
        public EasterTurkeySpawnResult(EasterTurkeySpawnFailReason failReason)
        {
            FailReason = failReason;
        }

        // PORTED_RVA: 0x4868fa4
        public static EasterTurkeySpawnResult Success()
        {
            return new EasterTurkeySpawnResult(EasterTurkeySpawnFailReason.None);
        }

        // PORTED_RVA: 0x4868fac
        public static EasterTurkeySpawnResult Fail()
        {
            return default;
        }
    }
}
