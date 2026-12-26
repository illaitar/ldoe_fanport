// PORTED_CLASS: Assets.Core.Extensions.IDebugLogger
namespace Assets.Core.Extensions
{
    public abstract class IDebugLogger
    {
        // PORTED_RVA: 0x5b5c64c
        [global::System.Diagnostics.Conditional("LDOE_LOGS")]
        public void Log(string message)
        {
            OnLog(message);
        }

        // PORTED_RVA: 0x66e09b4
        [global::System.Diagnostics.Conditional("LDOE_LOGS")]
        public void Log<T>(string message, T arg)
        {
            OnLog(message, arg);
        }

        // PORTED_RVA: 0x66e0aa4
        [global::System.Diagnostics.Conditional("LDOE_LOGS")]
        public void Log<T0, T1>(string message, T0 arg0, T1 arg1)
        {
            OnLog(message, arg0, arg1);
        }

        // PORTED_RVA: 0x66e0be4
        [global::System.Diagnostics.Conditional("LDOE_LOGS")]
        public void Log<T0, T1, T2>(string message, T0 arg0, T1 arg1, T2 arg2)
        {
            OnLog(message, arg0, arg1, arg2);
        }

        // PORTED_RVA: 0x66e0d7c
        [global::System.Diagnostics.Conditional("LDOE_LOGS")]
        public void Log<T0, T1, T2, T3>(string message, T0 arg0, T1 arg1, T2 arg2, T3 arg3)
        {
            OnLog(message, arg0, arg1, arg2, arg3);
        }

        // PORTED_RVA: 0x66e0f64
        [global::System.Diagnostics.Conditional("LDOE_LOGS")]
        public void Log<T0, T1, T2, T3, T4>(string message, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        {
            OnLog(message, arg0, arg1, arg2, arg3, arg4);
        }

        // PORTED_RVA: 0x66e11bc
        [global::System.Diagnostics.Conditional("LDOE_LOGS")]
        public void Log<T0, T1, T2, T3, T4, T5>(string message, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
        {
            OnLog(message, arg0, arg1, arg2, arg3, arg4, arg5);
        }

        // PORTED_RVA: 0x5b5c658
        [global::System.Diagnostics.Conditional("LDOE_LOGS")]
        public void LogError(string message)
        {
            OnLogError(message);
        }

        // PORTED_RVA: 0x66e1480
        [global::System.Diagnostics.Conditional("LDOE_LOGS")]
        public void LogError<T>(string message, T arg)
        {
            OnLogError(message, arg);
        }

        // PORTED_RVA: 0x66e1570
        [global::System.Diagnostics.Conditional("LDOE_LOGS")]
        public void LogError<T0, T1>(string message, T0 arg0, T1 arg1)
        {
            OnLogError(message, arg0, arg1);
        }

        // PORTED_RVA: 0x66e16b0
        [global::System.Diagnostics.Conditional("LDOE_LOGS")]
        public void LogError<T0, T1, T2>(string message, T0 arg0, T1 arg1, T2 arg2)
        {
            OnLogError(message, arg0, arg1, arg2);
        }

        // PORTED_RVA: 0x5b5c664
        [global::System.Diagnostics.Conditional("LDOE_LOGS")]
        public void AssertIsTrue(bool condition, string message)
        {
            OnAssertIsTrue(condition, message);
        }

        // PORTED_RVA: 0x66e03b0
        [global::System.Diagnostics.Conditional("LDOE_LOGS")]
        public void AssertIsTrue<T>(bool condition, string message, T arg)
        {
            OnAssertIsTrue(condition, message, arg);
        }

        // PORTED_RVA: 0x66e04b4
        [global::System.Diagnostics.Conditional("LDOE_LOGS")]
        public void AssertIsTrue<T0, T1>(bool condition, string message, T0 arg0, T1 arg1)
        {
            OnAssertIsTrue(condition, message, arg0, arg1);
        }

        // PORTED_RVA: 0x66e060c
        [global::System.Diagnostics.Conditional("LDOE_LOGS")]
        public void AssertIsTrue<T0, T1, T2>(bool condition, string message, T0 arg0, T1 arg1, T2 arg2)
        {
            OnAssertIsTrue(condition, message, arg0, arg1, arg2);
        }

        // PORTED_RVA: 0x66e07b8
        [global::System.Diagnostics.Conditional("LDOE_LOGS")]
        public void AssertIsTrue<T0, T1, T2, T3>(bool condition, string message, T0 arg0, T1 arg1, T2 arg2, T3 arg3)
        {
            OnAssertIsTrue(condition, message, arg0, arg1, arg2, arg3);
        }

        // PORTED_RVA: 0x66e0108
        [global::System.Diagnostics.Conditional("LDOE_LOGS")]
        public void AssertIsNotNull<TValue>(TValue value, string message) where TValue : class
        {
            OnAssertIsNotNull(value, message);
        }

        // PORTED_RVA: 0x66e0174
        [global::System.Diagnostics.Conditional("LDOE_LOGS")]
        public void AssertIsNotNull<TValue, T>(TValue value, string message, T arg) where TValue : class
        {
            OnAssertIsNotNull(value, message, arg);
        }

        // PORTED_RVA: 0x66e026c
        [global::System.Diagnostics.Conditional("LDOE_LOGS")]
        public void AssertIsNotNull<TValue, T0, T1>(TValue value, string message, T0 arg0, T1 arg1) where TValue : class
        {
            OnAssertIsNotNull(value, message, arg0, arg1);
        }

        protected abstract void OnLog(string message);
        protected abstract void OnLog<T>(string message, T arg);
        protected abstract void OnLog<T0, T1>(string message, T0 arg0, T1 arg1);
        protected abstract void OnLog<T0, T1, T2>(string message, T0 arg0, T1 arg1, T2 arg2);
        protected abstract void OnLog<T0, T1, T2, T3>(string message, T0 arg0, T1 arg1, T2 arg2, T3 arg3);
        protected abstract void OnLog<T0, T1, T2, T3, T4>(string message, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4);
        protected abstract void OnLog<T0, T1, T2, T3, T4, T5>(string message, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
        protected abstract void OnLogError(string message);
        protected abstract void OnLogError<T>(string message, T arg);
        protected abstract void OnLogError<T0, T1>(string message, T0 arg0, T1 arg1);
        protected abstract void OnLogError<T0, T1, T2>(string message, T0 arg0, T1 arg1, T2 arg2);
        protected abstract void OnAssertIsTrue(bool condition, string message);
        protected abstract void OnAssertIsTrue<T>(bool condition, string message, T arg);
        protected abstract void OnAssertIsTrue<T0, T1>(bool condition, string message, T0 arg0, T1 arg1);
        protected abstract void OnAssertIsTrue<T0, T1, T2>(bool condition, string message, T0 arg0, T1 arg1, T2 arg2);
        protected abstract void OnAssertIsTrue<T0, T1, T2, T3>(bool condition, string message, T0 arg0, T1 arg1, T2 arg2, T3 arg3);
        protected abstract void OnAssertIsNotNull<TValue>(TValue value, string message) where TValue : class;
        protected abstract void OnAssertIsNotNull<TValue, T>(TValue value, string message, T arg) where TValue : class;
        protected abstract void OnAssertIsNotNull<TValue, T0, T1>(TValue value, string message, T0 arg0, T1 arg1) where TValue : class;

        // PORTED_RVA: 0x5b5c638
        protected IDebugLogger()
        {
        }
    }
}
