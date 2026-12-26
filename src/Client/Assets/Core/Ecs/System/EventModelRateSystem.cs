// PORTED_CLASS: Assets.Core.Ecs.System.EventModelRateSystem
using Client.Models.Users.EventModel;

namespace Assets.Core.Ecs.System
{
    public sealed class EventModelRateSystem : RateSystem<IEventModel>
    {
        // PORTED_RVA: 0x5b64400
        public EventModelRateSystem(string id, float rate, int chunkCount = 1)
            : base(id, rate, chunkCount)
        {
        }

        // PORTED_RVA: 0x5b64470
        protected override void Update(IEventModel item, double deltaTime)
        {
            item.Update(deltaTime);
        }
    }
}
