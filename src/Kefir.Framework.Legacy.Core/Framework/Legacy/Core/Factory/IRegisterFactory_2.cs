// PORTED_CLASS: Framework.Legacy.Core.Factory.IRegisterFactory`2
namespace Framework.Legacy.Core.Factory
{
    public interface IRegisterFactory<TResult, TArgument> : global::Framework.Legacy.Core.Factory.IFactory<TResult, TArgument> where TResult : class
    {
        void Register(string name, global::System.Func<TArgument, TResult> func);
    }
}
