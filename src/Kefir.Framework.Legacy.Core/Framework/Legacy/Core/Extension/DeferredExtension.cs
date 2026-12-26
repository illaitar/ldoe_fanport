// PORTED_CLASS: Framework.Legacy.Core.Extension.DeferredExtension
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;

namespace Framework.Legacy.Core.Extension
{
    public static class DeferredExtension
    {
        // PORTED_RVA: 0x6603b9c
        public static void Left<TLeft, TRight>(this IDeferred<IEither<TLeft, TRight>> deferred, TLeft left)
        {
            deferred.Complete(new Left<TLeft, TRight>(left));
        }

        // PORTED_RVA: 0x6603e18
        public static void Right<TLeft, TRight>(this IDeferred<IEither<TLeft, TRight>> deferred, TRight right)
        {
            deferred.Complete(new Right<TLeft, TRight>(right));
        }
    }
}
