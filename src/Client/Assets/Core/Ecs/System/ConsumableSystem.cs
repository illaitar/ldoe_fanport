// PORTED_CLASS: Assets.Core.Ecs.System.ConsumableSystem
using Assets.Core.Extensions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources;

namespace Assets.Core.Ecs.System
{
    public class ConsumableSystem : RateSystem<CharacterModel>
    {
        private readonly int _consumableDamage;

        // PORTED_RVA: 0x5b63448
        public ConsumableSystem(int consumableDamage)
            : base("consumable", 0.5f)
        {
            _consumableDamage = consumableDamage;
        }

        // PORTED_RVA: 0x5b634c4
        protected override void Update(CharacterModel item, double deltaTime)
        {
            if (item.IsDead)
            {
                return;
            }
            ConsumableResource consumableResource = item.Stats.Get<ConsumableResource>("hunger");
            ConsumableResource consumableResource2 = item.Stats.Get<ConsumableResource>("thirst");
            bool flag = consumableResource.IsRunning && MathHelper.Approximately(consumableResource.GetAmount(), consumableResource.Maximum);
            bool flag2 = consumableResource2.IsRunning && MathHelper.Approximately(consumableResource2.GetAmount(), consumableResource2.Maximum);
            if (flag || flag2)
            {
                item.StraightHit(_consumableDamage, flag ? HitSource.Hunger : HitSource.Thirst);
            }
        }
    }
}
