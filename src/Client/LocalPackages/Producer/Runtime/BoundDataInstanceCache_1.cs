// PORTED_CLASS: LocalPackages.Producer.Runtime.BoundDataInstanceCache`1
using System;

namespace LocalPackages.Producer.Runtime
{
    public sealed class BoundDataInstanceCache<T>
    {
        private readonly BoundDataTemplate _template;
        private readonly Func<object, T> _build;
        private readonly object[] _values;
        private bool _hasValue;
        private T _value;

        // PORTED_RVA: 0x80d751c
        internal bool HasBindings => _template.HasBindings;

        // PORTED_RVA: 0x80d7534
        internal BoundDataInstanceCache(BoundDataTemplate template, Func<object, T> build)
        {
            _template = template;
            _build = build;
            _values = template.CreateValueBuffer();
        }

        // PORTED_RVA: 0x80d759c
        public void Reset()
        {
            _hasValue = false;
        }

        // PORTED_RVA: 0x62aa4a8
        internal T GetOrBuild<TResolver>(TResolver resolver) where TResolver : struct, BoundDataTemplate.IValueResolver
        {
            if (!_hasValue)
                return BuildInitial(resolver);

            if (!_template.HasBindings)
                return _value;

            if (!_template.UpdateValues(resolver, _values))
                return _value;

            return Rebuild();
        }

        // PORTED_RVA: 0x62aa434
        private T BuildInitial<TResolver>(TResolver resolver) where TResolver : struct, BoundDataTemplate.IValueResolver
        {
            if (_template.HasBindings)
                _template.CaptureValues(resolver, _values);

            return Rebuild();
        }

        // PORTED_RVA: 0x80d75a4
        private T Rebuild()
        {
            _value = _build(_template.EvaluateResolved(_values));
            _hasValue = true;
            return _value;
        }
    }
}
