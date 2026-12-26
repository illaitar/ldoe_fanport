// PORTED_CLASS: Assets.Core.Extensions.EventWaiter
namespace Assets.Core.Extensions
{
    public class EventWaiter
    {
        private readonly global::System.Action<global::System.Action> _unsubscribe;
        private bool _isCompleted;

        // PORTED_RVA: 0x5b5a474
        public EventWaiter(global::System.Action<global::System.Action> subscribe, global::System.Action<global::System.Action> unsubscribe)
        {
            subscribe(OnEvent);
            _unsubscribe = unsubscribe;
        }

        // PORTED_RVA: 0x5b5a530
        private void OnEvent()
        {
            _unsubscribe(OnEvent);
            _isCompleted = true;
        }

        // PORTED_RVA: 0x5b5a5d0
        public async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Models.Unit.Unit> GetResult()
        {
            await global::Assets.Core.Extensions.AsyncExtensions.WaitForConditionAsync(() => _isCompleted);
            return global::Models.Unit.Unit.unit;
        }
    }
}
