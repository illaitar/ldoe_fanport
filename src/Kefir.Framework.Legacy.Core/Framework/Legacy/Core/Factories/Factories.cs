// PORTED_CLASS: Framework.Legacy.Core.Factories.Factories
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Factory;

namespace Framework.Legacy.Core.Factories
{
    public class Factories : IRegisterFactories, IFactories
    {
        private readonly IDictionary<Type, object> _factories = new Dictionary<Type, object>();

        // PORTED_RVA: 0x66c66f8
        public void Register<TResult, TArgument>(IFactory<TResult, TArgument> factory)
        {
            _factories[typeof(TResult)] = factory;
        }

        // PORTED_RVA: 0x66c64a8
        public IFactory<TResult, TArgument> Get<TResult, TArgument>()
        {
            return (IFactory<TResult, TArgument>)_factories[typeof(TResult)];
        }

        // PORTED_RVA: 0x88edc58
        public Factories()
        {
        }
    }
}
