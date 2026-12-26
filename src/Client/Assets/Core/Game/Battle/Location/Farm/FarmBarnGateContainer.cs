// PORTED_CLASS: Assets.Core.Game.Battle.Location.Farm.FarmBarnGateContainer
using Assets.Core.Game.Battle.Location.Generation;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Farm
{
    public class FarmBarnGateContainer : LocationDecorContainer
    {
        [Space]
        public GameObject LockColliderGo;
        [Space]
        public Animator GateAnimator;

        // PORTED_RVA: 0x4b70580
        public FarmBarnGateContainer()
        {
        }
    }
}
