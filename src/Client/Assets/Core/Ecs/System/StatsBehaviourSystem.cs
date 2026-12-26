// PORTED_CLASS: Assets.Core.Ecs.System.StatsBehaviourSystem
using Assets.Core.Models.Characters;

namespace Assets.Core.Ecs.System
{
    public class StatsBehaviourSystem : RateSystem<CharacterModel>
    {
        // PORTED_RVA: 0x5b67698
        public StatsBehaviourSystem()
            : base("stats_behaviour", 10f)
        {
        }

        // PORTED_RVA: 0x5b67708
        protected override void Update(CharacterModel item, double deltaTime)
        {
            item.StatsBehaviours.Update(deltaTime);
        }
    }
}
