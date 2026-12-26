// PORTED_CLASS: Framework.Legacy.Core.Factory.ITypedDescriptionFactory`1
namespace Framework.Legacy.Core.Factory
{
    public interface ITypedDescriptionFactory<TResult> : global::Framework.Legacy.Core.Factory.IRegisterFactory<TResult, global::Framework.Legacy.Core.DescriptionReader.IDescriptionReader>, global::Framework.Legacy.Core.Factory.IFactory<TResult, global::Framework.Legacy.Core.DescriptionReader.IDescriptionReader> where TResult : class
    {
    }
}
