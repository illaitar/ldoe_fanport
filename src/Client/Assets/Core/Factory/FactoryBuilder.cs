// PORTED_CLASS: Assets.Core.Factory.FactoryBuilder
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Factory
{
    public class FactoryBuilder
    {
        private readonly Dictionary<Type, Dictionary<string, Func<object[], object>>> _variants = new Dictionary<Type, Dictionary<string, Func<object[], object>>>();
        private readonly Dictionary<Type, Func<object[], object>> _variantsSimpleType = new Dictionary<Type, Func<object[], object>>();
        private readonly Dictionary<Type, IFactory> _factories = new Dictionary<Type, IFactory>();

        // PORTED_RVA: 0x66c70d8
        public T Build<T>(string key)
        {
            return (T)_variants[typeof(T)][key](null);
        }

        // PORTED_RVA: 0x66c7d30
        public T SimpleBuild<T>(params object[] param)
        {
            return (T)_variantsSimpleType[typeof(T)](param);
        }

        // PORTED_RVA: 0x66c6f78
        public T Build<T>(params object[] param)
        {
            return (T)_factories[typeof(T)].Build(param);
        }

        // PORTED_RVA: 0x66c7b78
        public bool HasVariant<T>(string key)
        {
            if (_variants.TryGetValue(typeof(T), out Dictionary<string, Func<object[], object>> value))
            {
                return value.ContainsKey(key);
            }
            return false;
        }

        // PORTED_RVA: 0x66c7540
        public T Build<T>(string key, params object[] param)
        {
            Type typeFromHandle = typeof(T);
            if (_variants.TryGetValue(typeFromHandle, out Dictionary<string, Func<object[], object>> value))
            {
                return BuildItem<T>(key, param, value);
            }
            return _factories[typeFromHandle].Build<T>(key, param);
        }

        // PORTED_RVA: 0x66c78c8
        private T BuildItem<T>(string key, object[] param, Dictionary<string, Func<object[], object>> variantBuilder)
        {
            if (!variantBuilder.TryGetValue(key, out Func<object[], object> value))
            {
                value = variantBuilder["default_variant"];
            }
            return (T)value(param);
        }

        // PORTED_RVA: 0x66c6ca0
        public void AddVariantFunc<T>(string key, Func<object[], object> func)
        {
            Type typeFromHandle = typeof(T);
            if (!_variants.TryGetValue(typeFromHandle, out Dictionary<string, Func<object[], object>> value))
            {
                _variants[typeFromHandle] = new Descriptions<Func<object[], object>>
                {
                    [key] = func
                };
            }
            else
            {
                value[key] = func;
            }
        }

        // PORTED_RVA: 0x66c6a50
        public void AddFactory<T>(IFactory factory)
        {
            _factories[typeof(T)] = factory;
        }

        // PORTED_RVA: 0x66c6b78
        public void AddVariantFunc<T>(Func<object[], object> func)
        {
            _variantsSimpleType[typeof(T)] = func;
        }

        // PORTED_RVA: 0x5b57f48
        public FactoryBuilder()
        {
        }
    }
}
