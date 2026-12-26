// PORTED_CLASS: Framework.Legacy.Core.Factories.IRegisterFactories
namespace Framework.Legacy.Core.Factories
{
    public interface IRegisterFactories : global::Framework.Legacy.Core.Factories.IFactories
    {
        void Register<TResult, TArgument>(global::Framework.Legacy.Core.Factory.IFactory<TResult, TArgument> factory);
    }
}
