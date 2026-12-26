// PORTED_CLASS: Framework.Legacy.Core.Either.Either`2
namespace Framework.Legacy.Core.Either
{
    public abstract class Either<TLeft, TRight> : IEither<TLeft, TRight>
    {
        public abstract TLeft AsLeft { get; }
        public abstract TRight AsRight { get; }
        public abstract bool IsLeft { get; }
        public abstract bool IsRight { get; }

        // PORTED_RVA: 0x85f3e58
        protected Either()
        {
        }
    }
}
