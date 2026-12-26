// PORTED_CLASS: Framework.Legacy.Core.Factory.DescriptionFactory`1
using System;
using Framework.Legacy.Core.DescriptionReader;

namespace Framework.Legacy.Core.Factory
{
    public class DescriptionFactory<TResult> : InjectFactory<TResult, IDescriptionReader>
    {
        // PORTED_RVA: 0x82c9114
        public DescriptionFactory(Func<IDescriptionReader, TResult> func)
            : base(func)
        {
        }
    }
}
