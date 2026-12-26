// PORTED_CLASS: Framework.Legacy.Core.Factory.IDescribedFactory`2
namespace Framework.Legacy.Core.Factory
{
    public interface IDescribedFactory<TResult, TContext> : global::Framework.Legacy.Core.Factory.IRegisterFactory<TResult, global::System.Tuple<string, global::Framework.Legacy.Core.Typed.ITyped, TContext>>, global::Framework.Legacy.Core.Factory.IFactory<TResult, global::System.Tuple<string, global::Framework.Legacy.Core.Typed.ITyped, TContext>> where TResult : class
    {
    }
}
