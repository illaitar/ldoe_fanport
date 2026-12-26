// PORTED_CLASS: Assets.Core.Extensions.EventWaiter`1
namespace Assets.Core.Extensions
{
    public class EventWaiter<TResult>
    {
        private TResult _result;
        private readonly global::System.Action<global::System.Action<TResult>> _unsubscribe;
        private bool _isCompleted;

        // PORTED_RVA: 0x6b41824
        public EventWaiter(global::System.Action<global::System.Action<TResult>> subscribe, global::System.Action<global::System.Action<TResult>> unsubscribe)
        {
            subscribe(OnEvent);
            _unsubscribe = unsubscribe;
        }

        // PORTED_RVA: 0x6b418f0
        private void OnEvent(TResult result)
        {
            _result = result;
            _unsubscribe(OnEvent);
            _isCompleted = true;
        }

        // PORTED_RVA: 0x6b41a68
        public async global::Framework.Legacy.Core.Awaiter.IAwaiter<TResult> GetResult()
        {
            await global::Assets.Core.Extensions.AsyncExtensions.WaitForConditionAsync(() => _isCompleted);
            return _result;
        }
    }
}
