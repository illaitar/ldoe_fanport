// PORTED_CLASS: Framework.Legacy.Core.Factory.RegisterFactory`2
using System;
using System.Collections.Generic;

namespace Framework.Legacy.Core.Factory
{
    public abstract class RegisterFactory<TResult, TArgument> : Factory<TResult, TArgument>, IRegisterFactory<TResult, TArgument>, IFactory<TResult, TArgument> where TResult : class
    {
        private readonly IDictionary<string, Func<TArgument, TResult>> _functions = new Dictionary<string, Func<TArgument, TResult>>();

        // PORTED_RVA: 0x7a41f2c
        public void Register(string name, Func<TArgument, TResult> func)
        {
            _functions[name] = func;
        }

        // PORTED_RVA: 0x7a41fd4
        public override TResult Build(TArgument argument)
        {
            return _functions[GetType(argument)](argument);
        }

        // PORTED_RVA: 0x7a420a8
        public override bool TryBuild(TArgument argument, out TResult result)
        {
            if (_functions.TryGetValue(GetType(argument), out Func<TArgument, TResult> func))
            {
                result = func(argument);
                return true;
            }

            result = null;
            return false;
        }

        protected abstract string GetType(TArgument argument);

        // PORTED_RVA: 0x7a421bc
        protected RegisterFactory()
        {
        }
    }
}
