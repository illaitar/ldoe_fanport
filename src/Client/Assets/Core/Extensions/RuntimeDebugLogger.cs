// PORTED_CLASS: Assets.Core.Extensions.RuntimeDebugLogger
#pragma warning disable 0414
namespace Assets.Core.Extensions
{
    public sealed class RuntimeDebugLogger : global::Assets.Core.Extensions.IDebugLogger
    {
        private readonly string _name;

        // PORTED_RVA: 0x5b5c674
        public RuntimeDebugLogger(string name)
        {
            _name = name;
        }

        // PORTED_RVA: 0x5b5c6a4
        protected override void OnLog(string message)
        {
        }

        // PORTED_RVA: 0x68207e4
        protected override void OnLog<T>(string message, T arg)
        {
        }

        // PORTED_RVA: 0x68207e8
        protected override void OnLog<T0, T1>(string message, T0 arg0, T1 arg1)
        {
        }

        // PORTED_RVA: 0x68207ec
        protected override void OnLog<T0, T1, T2>(string message, T0 arg0, T1 arg1, T2 arg2)
        {
        }

        // PORTED_RVA: 0x68207f0
        protected override void OnLog<T0, T1, T2, T3>(string message, T0 arg0, T1 arg1, T2 arg2, T3 arg3)
        {
        }

        // PORTED_RVA: 0x68207f4
        protected override void OnLog<T0, T1, T2, T3, T4>(string message, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        {
        }

        // PORTED_RVA: 0x68207f8
        protected override void OnLog<T0, T1, T2, T3, T4, T5>(string message, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
        {
        }

        // PORTED_RVA: 0x5b5c6a8
        protected override void OnLogError(string message)
        {
        }

        // PORTED_RVA: 0x68207fc
        protected override void OnLogError<T>(string message, T arg)
        {
            OnLogError(string.Format(message, arg.AsColored()));
        }

        // PORTED_RVA: 0x682091c
        protected override void OnLogError<T0, T1>(string message, T0 arg0, T1 arg1)
        {
            OnLogError(string.Format(message, arg0.AsColored(), arg1.AsColored()));
        }

        // PORTED_RVA: 0x6820ab8
        protected override void OnLogError<T0, T1, T2>(string message, T0 arg0, T1 arg1, T2 arg2)
        {
            OnLogError(string.Format(message, arg0.AsColored(), arg1.AsColored(), arg2.AsColored()));
        }

        // PORTED_RVA: 0x5b5c6ac
        protected override void OnAssertIsTrue(bool condition, string message)
        {
        }

        // PORTED_RVA: 0x681ff14
        protected override void OnAssertIsTrue<T>(bool condition, string message, T arg)
        {
            OnAssertIsTrue(condition, string.Format(message, arg.AsColored()));
        }

        // PORTED_RVA: 0x6820034
        protected override void OnAssertIsTrue<T0, T1>(bool condition, string message, T0 arg0, T1 arg1)
        {
            OnAssertIsTrue(condition, string.Format(message, arg0.AsColored(), arg1.AsColored()));
        }

        // PORTED_RVA: 0x68201d0
        protected override void OnAssertIsTrue<T0, T1, T2>(bool condition, string message, T0 arg0, T1 arg1, T2 arg2)
        {
            OnAssertIsTrue(condition, string.Format(message, arg0.AsColored(), arg1.AsColored(), arg2.AsColored()));
        }

        // PORTED_RVA: 0x68203ec
        protected override void OnAssertIsTrue<T0, T1, T2, T3>(bool condition, string message, T0 arg0, T1 arg1, T2 arg2, T3 arg3)
        {
            OnAssertIsTrue(condition, string.Format(message, arg0.AsColored(), arg1.AsColored(), arg2.AsColored(), arg3.AsColored()));
        }

        // PORTED_RVA: 0x681fc54
        protected override void OnAssertIsNotNull<TValue>(TValue value, string message)
        {
        }

        // PORTED_RVA: 0x681fc58
        protected override void OnAssertIsNotNull<TValue, T>(TValue value, string message, T arg)
        {
            OnAssertIsNotNull(value, string.Format(message, arg.AsColored()));
        }

        // PORTED_RVA: 0x681fd78
        protected override void OnAssertIsNotNull<TValue, T0, T1>(TValue value, string message, T0 arg0, T1 arg1)
        {
            OnAssertIsNotNull(value, string.Format(message, arg0.AsColored(), arg1.AsColored()));
        }
    }
}
