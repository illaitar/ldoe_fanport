// PORTED_CLASS: Assets.Core.Extensions.EventWaiter`2
namespace Assets.Core.Extensions
{
    public class EventWaiter<TResult, TResult2>
    {
        private TResult _result;
        private TResult2 _result2;
        private readonly global::System.Action<global::System.Action<TResult, TResult2>> _unsubscribe;
        private bool _isCompleted;

        // PORTED_RVA: 0x6b41b3c
        public EventWaiter(global::System.Action<global::System.Action<TResult, TResult2>> subscribe, global::System.Action<global::System.Action<TResult, TResult2>> unsubscribe)
        {
            subscribe(OnEvent);
            _unsubscribe = unsubscribe;
        }

        // PORTED_RVA: 0x6b41c08
        private void OnEvent(TResult result, TResult2 result2)
        {
            _result = result;
            _result2 = result2;
            _unsubscribe(OnEvent);
            _isCompleted = true;
        }

        // PORTED_RVA: 0x6b41df0
        public async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<TResult, TResult2>> GetResult()
        {
            await global::Assets.Core.Extensions.AsyncExtensions.WaitForConditionAsync(() => _isCompleted);
            return new global::System.ValueTuple<TResult, TResult2>(_result, _result2);
        }
    }
}
