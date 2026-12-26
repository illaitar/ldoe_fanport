// PORTED_CLASS: Framework.Legacy.Core.Factory.IFactory`2
namespace Framework.Legacy.Core.Factory
{
    public interface IFactory<TResult, in TArgument>
    {
        TResult Build(TArgument argument);
        bool TryBuild(TArgument argument, out TResult result);
    }
}
