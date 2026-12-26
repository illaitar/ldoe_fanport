// PORTED_CLASS: Framework.Legacy.Core.Factories.IFactories
namespace Framework.Legacy.Core.Factories
{
    public interface IFactories
    {
        global::Framework.Legacy.Core.Factory.IFactory<TResult, TArgument> Get<TResult, TArgument>();
    }
}
