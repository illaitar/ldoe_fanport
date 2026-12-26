// PORTED_CLASS: Framework.Core.Either.Left`2
// PORTED_CLASS: Framework.Core.Either.Right`2
// PORTED_CLASS: Framework.Core.Extension.DeferredExtension
// PORTED_CLASS: Framework.Core.Maybe.Just`1
// PORTED_CLASS: Framework.Core.Maybe.Nothing`1
// PORTED_CLASS: Framework.Core.Unit.Unit
using System;
using Framework.Async.Awaiter;

namespace Framework.Core.Either
{
    public interface IEither<out TLeft, out TRight>
    {
        TLeft AsLeft { get; }
        TRight AsRight { get; }
        bool IsLeft { get; }
        bool IsRight { get; }
    }

    public class Left<TLeft, TRight> : IEither<TLeft, TRight>
    {
        // PORTED_RVA: 0x6e9ca00
        public TLeft AsLeft { get; }

        // PORTED_RVA: 0x6e9ca08
        public TRight AsRight => throw new InvalidCastException();

        // PORTED_RVA: 0x6e9ca3c
        public bool IsLeft => true;

        // PORTED_RVA: 0x6e9ca44
        public bool IsRight => false;

        // PORTED_RVA: 0x6e9c9d0
        public Left(TLeft left)
        {
            AsLeft = left;
        }
    }

    public class Right<TLeft, TRight> : IEither<TLeft, TRight>
    {
        // PORTED_RVA: 0x6e9ca80
        public TLeft AsLeft => throw new InvalidCastException();

        // PORTED_RVA: 0x6e9cab4
        public TRight AsRight { get; }

        // PORTED_RVA: 0x6e9cac0
        public bool IsLeft => false;

        // PORTED_RVA: 0x6e9cac8
        public bool IsRight => true;

        // PORTED_RVA: 0x6e9ca50
        public Right(TRight right)
        {
            AsRight = right;
        }
    }
}

namespace Framework.Core.Extension
{
    using Framework.Core.Either;

    public static class DeferredExtension
    {
        // PORTED_RVA: 0x6e9cad0
        public static void Left<TLeft, TRight>(this IDeferred<IEither<TLeft, TRight>> deferred, TLeft left)
        {
            deferred.Complete(new Left<TLeft, TRight>(left));
        }

        // PORTED_RVA: 0x6e9cb00
        public static void Right<TLeft, TRight>(this IDeferred<IEither<TLeft, TRight>> deferred, TRight right)
        {
            deferred.Complete(new Right<TLeft, TRight>(right));
        }
    }
}

namespace Framework.Core.Maybe
{
    public interface IMaybe<out T>
    {
        T AsJust { get; }
        bool IsJust { get; }
    }

    public class Just<T> : IMaybe<T>
    {
        // PORTED_RVA: 0x6e9cb34
        public T AsJust { get; }

        // PORTED_RVA: 0x6e9cb3c
        public bool IsJust => true;

        // PORTED_RVA: 0x6e9cb10
        public Just(T value)
        {
            AsJust = value;
        }
    }

    public class Nothing<T> : IMaybe<T>
    {
        // PORTED_RVA: 0x75c2234
        public T AsJust => throw new InvalidCastException();

        // PORTED_RVA: 0x75c2268
        public bool IsJust => false;

        // PORTED_RVA: 0x75c2270
        public Nothing()
        {
        }
    }
}

namespace Framework.Core.Unit
{
    public readonly struct Unit : IEquatable<Unit>
    {
        // PORTED_RVA: 0x88b14c4
        public static Unit unit => default;

        // PORTED_RVA: 0x88b1418
        public bool Equals(Unit other) => true;

        // PORTED_RVA: 0x88b1420
        public override bool Equals(object obj) => obj is Unit;

        // PORTED_RVA: 0x88b147c
        public override int GetHashCode() => 0;

        // PORTED_RVA: 0x88b1484
        public override string ToString() => "()";
    }
}
