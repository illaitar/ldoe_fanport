// PORTED_CLASS: Assets.Core.Ecs.System.GlobalTimersSystem
using Assets.Core.Models.GlobalTimers;

namespace Assets.Core.Ecs.System
{
    public sealed class GlobalTimersSystem : RateSystem<GlobalTimersModelView>
    {
        // PORTED_RVA: 0x5b64ca0
        public GlobalTimersSystem()
            : base("global_timers", 1f)
        {
        }

        // PORTED_RVA: 0x5b64d10
        protected override void Update(GlobalTimersModelView item, double deltaTime)
        {
            item.Update();
        }
    }
}
