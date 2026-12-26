// PORTED_CLASS: Framework.Legacy.Core.Either.IEither`2
namespace Framework.Legacy.Core.Either
{
    public interface IEither<out TLeft, out TRight>
    {
        TLeft AsLeft { get; }
        TRight AsRight { get; }
        bool IsLeft { get; }
        bool IsRight { get; }
    }
}
