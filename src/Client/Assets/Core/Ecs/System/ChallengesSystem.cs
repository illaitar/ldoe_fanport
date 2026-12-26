// PORTED_CLASS: Assets.Core.Ecs.System.ChallengesSystem
using Assets.Core.Models.Challenges;

namespace Assets.Core.Ecs.System
{
    public class ChallengesSystem : RateSystem<SingleChallenges>
    {
        // PORTED_RVA: 0x5b633c0
        public ChallengesSystem()
            : base("challenges", 1f)
        {
        }

        // PORTED_RVA: 0x5b63430
        protected override void Update(SingleChallenges item, double deltaTime)
        {
            item.Update();
        }
    }
}
