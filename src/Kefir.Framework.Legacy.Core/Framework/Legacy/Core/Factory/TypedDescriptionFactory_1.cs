// PORTED_CLASS: Framework.Legacy.Core.Factory.TypedDescriptionFactory`1
using Framework.Legacy.Core.DescriptionReader;

namespace Framework.Legacy.Core.Factory
{
    public class TypedDescriptionFactory<TResult> : RegisterFactory<TResult, IDescriptionReader>, ITypedDescriptionFactory<TResult>, IRegisterFactory<TResult, IDescriptionReader>, IFactory<TResult, IDescriptionReader> where TResult : class
    {
        // PORTED_RVA: 0x7cb35f4
        protected override string GetType(IDescriptionReader reader)
        {
            return reader.TryGetNode("type").AsString("");
        }

        // PORTED_RVA: 0x7cb3730
        public TypedDescriptionFactory()
        {
        }
    }
}
