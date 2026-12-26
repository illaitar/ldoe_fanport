// PORTED_CLASS: Framework.Legacy.Ecs.Factory.DescribedModelFactory`1
using System;
using Framework.Legacy.Core.Factory;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;

namespace Framework.Legacy.Ecs.Factory
{
    public class DescribedModelFactory<TResult> : InjectFactory<TResult, Tuple<string, IEntity, IIdentified>> where TResult : IModel
    {
        // PORTED_RVA: 0x82c8980
        public DescribedModelFactory(Func<Tuple<string, IEntity, IIdentified>, TResult> func)
            : base(func)
        {
        }
    }
}
