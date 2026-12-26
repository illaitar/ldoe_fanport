// PORTED_CLASS: Assets.Core.Game.Battle.Utils.ABTestUtility
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Manager;

namespace Assets.Core.Game.Battle.Utils
{
    public static class ABTestUtility
    {
        // PORTED_RVA: 0x4a4e59c
        public static void CheckABTest(GameManager gameManager, string abTestRequirementId, Action AResult = default, Action BResult = default)
        {
            if (gameManager.References.Requirements[abTestRequirementId].Requirement.Check(gameManager.Player.Context.Player))
            {
                AResult?.Invoke();
            }
            else
            {
                BResult?.Invoke();
            }
        }
    }
}
