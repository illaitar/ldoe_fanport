// PORTED_CLASS: Framework.Legacy.Core.Awaiter.CompletedAwaiter
namespace Framework.Legacy.Core.Awaiter
{
    public static class CompletedAwaiter
    {
        private static class DefaultHolder<T> where T : struct
        {
            // PORTED_RVA: 0x82c2fb8
            public static readonly CompletedAwaiter<T> Instance = new CompletedAwaiter<T>(default(T));
        }

        // PORTED_RVA: 0x65ddf90
        public static IAwaiter<T> Default<T>() where T : struct
        {
            return DefaultHolder<T>.Instance;
        }

        // PORTED_RVA: 0x65de184
        public static IAwaiter<T> Of<T>(T value)
        {
            return new CompletedAwaiter<T>(value);
        }
    }
}
