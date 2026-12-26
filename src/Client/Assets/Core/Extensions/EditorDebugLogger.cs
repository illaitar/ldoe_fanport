// PORTED_CLASS: Assets.Core.Extensions.EditorDebugLogger
#pragma warning disable 0414
namespace Assets.Core.Extensions
{
    public sealed class EditorDebugLogger : global::Assets.Core.Extensions.IDebugLogger
    {
        private readonly string _name;
        private readonly global::LdoeClient.Utils.LogChannel _channel;

        // PORTED_RVA: 0x5b5c5fc
        public EditorDebugLogger(string name, global::LdoeClient.Utils.LogChannel channel)
        {
            _name = name;
            _channel = channel;
        }

        // PORTED_RVA: 0x5b5c640
        protected override void OnLog(string message)
        {
        }

        // PORTED_RVA: 0x661d1f8
        protected override void OnLog<T>(string message, T arg)
        {
            OnLog(string.Format(message, arg.AsColored()));
        }

        // PORTED_RVA: 0x661d318
        protected override void OnLog<T0, T1>(string message, T0 arg0, T1 arg1)
        {
            OnLog(string.Format(message, arg0.AsColored(), arg1.AsColored()));
        }

        // PORTED_RVA: 0x661d4b4
        protected override void OnLog<T0, T1, T2>(string message, T0 arg0, T1 arg1, T2 arg2)
        {
            OnLog(string.Format(message, arg0.AsColored(), arg1.AsColored(), arg2.AsColored()));
        }

        // PORTED_RVA: 0x661d6d0
        protected override void OnLog<T0, T1, T2, T3>(string message, T0 arg0, T1 arg1, T2 arg2, T3 arg3)
        {
            OnLog(string.Format(message, arg0.AsColored(), arg1.AsColored(), arg2.AsColored(), arg3.AsColored()));
        }

        // PORTED_RVA: 0x661dac8
        protected override void OnLog<T0, T1, T2, T3, T4>(string message, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        {
            OnLog(string.Format(message, arg0.AsColored(), arg1.AsColored(), arg2.AsColored(), arg3.AsColored(), arg4.AsColored()));
        }

        // PORTED_RVA: 0x661df54
        protected override void OnLog<T0, T1, T2, T3, T4, T5>(string message, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
        {
            OnLog(string.Format(message, arg0.AsColored(), arg1.AsColored(), arg2.AsColored(), arg3.AsColored(), arg4.AsColored(), arg5.AsColored()));
        }

        // PORTED_RVA: 0x5b5c644
        protected override void OnLogError(string message)
        {
        }

        // PORTED_RVA: 0x661e490
        protected override void OnLogError<T>(string message, T arg)
        {
            OnLogError(string.Format(message, arg.AsColored()));
        }

        // PORTED_RVA: 0x661e5b0
        protected override void OnLogError<T0, T1>(string message, T0 arg0, T1 arg1)
        {
            OnLogError(string.Format(message, arg0.AsColored(), arg1.AsColored()));
        }

        // PORTED_RVA: 0x661e74c
        protected override void OnLogError<T0, T1, T2>(string message, T0 arg0, T1 arg1, T2 arg2)
        {
            OnLogError(string.Format(message, arg0.AsColored(), arg1.AsColored(), arg2.AsColored()));
        }

        // PORTED_RVA: 0x5b5c648
        protected override void OnAssertIsTrue(bool condition, string message)
        {
        }

        // PORTED_RVA: 0x661c928
        protected override void OnAssertIsTrue<T>(bool condition, string message, T arg)
        {
            OnAssertIsTrue(condition, string.Format(message, arg.AsColored()));
        }

        // PORTED_RVA: 0x661ca48
        protected override void OnAssertIsTrue<T0, T1>(bool condition, string message, T0 arg0, T1 arg1)
        {
            OnAssertIsTrue(condition, string.Format(message, arg0.AsColored(), arg1.AsColored()));
        }

        // PORTED_RVA: 0x661cbe4
        protected override void OnAssertIsTrue<T0, T1, T2>(bool condition, string message, T0 arg0, T1 arg1, T2 arg2)
        {
            OnAssertIsTrue(condition, string.Format(message, arg0.AsColored(), arg1.AsColored(), arg2.AsColored()));
        }

        // PORTED_RVA: 0x661ce00
        protected override void OnAssertIsTrue<T0, T1, T2, T3>(bool condition, string message, T0 arg0, T1 arg1, T2 arg2, T3 arg3)
        {
            OnAssertIsTrue(condition, string.Format(message, arg0.AsColored(), arg1.AsColored(), arg2.AsColored(), arg3.AsColored()));
        }

        // PORTED_RVA: 0x661c668
        protected override void OnAssertIsNotNull<TValue>(TValue value, string message)
        {
        }

        // PORTED_RVA: 0x661c66c
        protected override void OnAssertIsNotNull<TValue, T>(TValue value, string message, T arg)
        {
            OnAssertIsNotNull(value, string.Format(message, arg.AsColored()));
        }

        // PORTED_RVA: 0x661c78c
        protected override void OnAssertIsNotNull<TValue, T0, T1>(TValue value, string message, T0 arg0, T1 arg1)
        {
            OnAssertIsNotNull(value, string.Format(message, arg0.AsColored(), arg1.AsColored()));
        }
    }
}
