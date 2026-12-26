// PORTED_CLASS: Assets.Core.Ecs.System.CommonRateSystem`1
using Client.Models.Common;

namespace Assets.Core.Ecs.System
{
    public class CommonRateSystem<T> : RateSystem<T> where T : IUpdated
    {
        // PORTED_RVA: 0x8171108
        public CommonRateSystem(string id, float rate)
            : base(id, rate)
        {
        }

        // PORTED_RVA: 0x817111c
        protected override void Update(T item, double deltaTime)
        {
            item.Update(deltaTime);
        }
    }
}
