// PORTED_CLASS: Assets.Core.Factory.Factory
using System;
using System.Collections.Generic;

namespace Assets.Core.Factory
{
    public abstract class Factory : IFactory
    {
        private readonly Dictionary<string, Func<object[], object>> _variantsTest = new Dictionary<string, Func<object[], object>>();

        // PORTED_RVA: 0x5b57dd8
        public void Register(string key, Func<object[], object> type)
        {
            _variantsTest[key] = type;
        }

        // PORTED_RVA: 0x5b57e40
        protected object Build(string key, params object[] arguments)
        {
            return _variantsTest[key](arguments);
        }

        // PORTED_RVA: 0x66c68c8
        public T Build<T>(string key, params object[] arguments)
        {
            return (T)Build(key, arguments);
        }

        public abstract object Build(params object[] arguments);

        // PORTED_RVA: 0x5b57ec0
        protected Factory()
        {
        }
    }
}
