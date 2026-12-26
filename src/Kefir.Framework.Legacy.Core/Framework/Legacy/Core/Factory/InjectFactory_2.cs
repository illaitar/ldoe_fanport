// PORTED_CLASS: Framework.Legacy.Core.Factory.InjectFactory`2
using System;

namespace Framework.Legacy.Core.Factory
{
    public abstract class InjectFactory<TResult, TArgument> : Factory<TResult, TArgument>
    {
        private readonly Func<TArgument, TResult> _func;

        // PORTED_RVA: 0x6cc82c0
        protected InjectFactory(Func<TArgument, TResult> func)
        {
            _func = func;
        }

        // PORTED_RVA: 0x6cc82f8
        public override TResult Build(TArgument argument)
        {
            return _func(argument);
        }

        // PORTED_RVA: 0x6cc8318
        public override bool TryBuild(TArgument argument, out TResult result)
        {
            result = Build(argument);
            return true;
        }
    }
}
