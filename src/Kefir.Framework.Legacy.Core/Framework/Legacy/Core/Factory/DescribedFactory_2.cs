// PORTED_CLASS: Framework.Legacy.Core.Factory.DescribedFactory`2
using System;
using Framework.Legacy.Core.Typed;

namespace Framework.Legacy.Core.Factory
{
    public class DescribedFactory<TResult, TContext> : RegisterFactory<TResult, Tuple<string, ITyped, TContext>>, IDescribedFactory<TResult, TContext>, IRegisterFactory<TResult, Tuple<string, ITyped, TContext>>, IFactory<TResult, Tuple<string, ITyped, TContext>> where TResult : class
    {
        // PORTED_RVA: 0x82c87e0
        protected override string GetType(Tuple<string, ITyped, TContext> argument)
        {
            return argument.Item2.Type;
        }

        // PORTED_RVA: 0x82c8884
        public DescribedFactory()
        {
        }
    }
}
