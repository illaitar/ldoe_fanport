// PORTED_CLASS: Kefir.Blackboard.BlackboardScope
// PORTED_CLASS: Kefir.Blackboard.IBlackboardValues
// PORTED_CLASS: Kefir.Blackboard.BlackboardVariable
// PORTED_CLASS: Kefir.Blackboard.BlackboardVariable`1
// PORTED_CLASS: Kefir.Blackboard.BlackboardVariablePool
// PORTED_CLASS: Kefir.Blackboard.Blackboard
using System;
using System.Collections.Generic;

namespace Kefir.Blackboard
{
    public enum BlackboardScope
    {
        Transient = 0,
        Persistent = 1,
    }

    public interface IBlackboardValues
    {
        IReadOnlyCollection<string> Keys { get; }

        bool TryGetBoxed(string key, out object value);
    }

    public abstract class BlackboardVariable
    {
        // PORTED_RVA: 0x88a7c28
        // PORTED_RVA: 0x88a7c30
        public string Key { get; internal set; }

        // PORTED_RVA: 0x88a7c38
        // PORTED_RVA: 0x88a7c40
        public BlackboardScope Scope { get; internal set; }

        // PORTED_RVA: 0x88a7c48
        // PORTED_RVA: 0x88a7cf8
        public event Action<BlackboardVariable> OnChanged;

        public abstract Type ValueType { get; }

        public abstract object BoxedValue { get; }

        // PORTED_RVA: 0x88a7e04
        protected BlackboardVariable()
        {
        }

        // PORTED_RVA: 0x88a7da8
        protected void RaiseChanged()
        {
            OnChanged?.Invoke(this);
        }

        // PORTED_RVA: 0x88a7dc8
        public virtual void Reset()
        {
            Key = string.Empty;
            Scope = BlackboardScope.Transient;
            OnChanged = null;
        }
    }

    public sealed class BlackboardVariable<T> : BlackboardVariable
    {
        // PORTED_RVA: 0x80d60b0
        private static readonly EqualityComparer<T> _comparer = EqualityComparer<T>.Default;

        private T _value;
        private object _boxed;

        // PORTED_RVA: 0x80d60a8
        public BlackboardVariable()
        {
        }

        // PORTED_RVA: 0x80d5f08
        // PORTED_RVA: 0x80d5f10
        public T Value
        {
            get => _value;
            set
            {
                if (_comparer.Equals(_value, value))
                {
                    return;
                }

                _value = value;
                _boxed = null;
                RaiseChanged();
            }
        }

        // PORTED_RVA: 0x80d5fd4
        public override Type ValueType => typeof(T);

        // PORTED_RVA: 0x80d600c
        public override object BoxedValue
        {
            get
            {
                if (_boxed == null)
                {
                    _boxed = _value;
                }

                return _boxed;
            }
        }

        // PORTED_RVA: 0x80d606c
        public void SetValueSilent(T value)
        {
            _value = value;
            _boxed = null;
        }

        // PORTED_RVA: 0x80d6080
        public override void Reset()
        {
            _value = default;
            _boxed = null;
            base.Reset();
        }
    }

    public sealed class BlackboardVariablePool
    {
        private readonly Dictionary<Type, Stack<BlackboardVariable>> _pools =
            new Dictionary<Type, Stack<BlackboardVariable>>();

        // PORTED_RVA: 0x88a6e24
        public BlackboardVariablePool()
        {
        }

        // PORTED_RVA: 0x65b8bdc
        public BlackboardVariable<T> Acquire<T>(string key)
        {
            BlackboardVariable<T> variable;
            if (_pools.TryGetValue(typeof(T), out Stack<BlackboardVariable> stack) && stack.Count > 0)
            {
                variable = (BlackboardVariable<T>)stack.Pop();
            }
            else
            {
                variable = new BlackboardVariable<T>();
            }

            variable.Key = key;
            return variable;
        }

        // PORTED_RVA: 0x88a7a40
        public void Release(BlackboardVariable variable)
        {
            if (variable == null)
            {
                return;
            }

            Type valueType = variable.ValueType;
            variable.Reset();
            if (!_pools.TryGetValue(valueType, out Stack<BlackboardVariable> stack))
            {
                stack = new Stack<BlackboardVariable>();
                _pools[valueType] = stack;
            }

            stack.Push(variable);
        }
    }

    public sealed class Blackboard : IBlackboardValues
    {
        // PORTED_RVA: 0x88a7b6c
        private static readonly string[] _emptyKeys = Array.Empty<string>();

        // PORTED_RVA: 0x88a6d14
        // PORTED_RVA: 0x88a6d6c
        public static Action<string> TypeMismatchSink { get; set; }

        private readonly Dictionary<string, BlackboardVariable> _variables =
            new Dictionary<string, BlackboardVariable>();
        private readonly BlackboardVariablePool _pool;
        private IBlackboardValues _parent;
        private HashSet<string> _inheritedReads;
        private HashSet<string> _borrowed;

        // PORTED_RVA: 0x88a6dcc
        public Blackboard()
            : this(new BlackboardVariablePool())
        {
        }

        // PORTED_RVA: 0x88a6eac
        public Blackboard(BlackboardVariablePool pool)
        {
            _pool = pool ?? new BlackboardVariablePool();
        }

        // PORTED_RVA: 0x88a6f70
        public Dictionary<string, BlackboardVariable>.ValueCollection Variables => _variables.Values;

        // PORTED_RVA: 0x88a6fc0
        public IReadOnlyCollection<string> Keys => _variables.Keys;

        // PORTED_RVA: 0x88a7010
        // PORTED_RVA: 0x88a7018
        public IBlackboardValues Parent
        {
            get => _parent;
            set
            {
                for (IBlackboardValues cur = value; cur is Blackboard bb; cur = bb._parent)
                {
                    if (bb == this)
                    {
                        throw new InvalidOperationException("Blackboard parent chain must not contain a cycle");
                    }
                }

                _parent = value;
            }
        }

        // PORTED_RVA: 0x88a70d8
        public IReadOnlyCollection<string> InheritedReadKeys =>
            (IReadOnlyCollection<string>)_inheritedReads ?? _emptyKeys;

        // PORTED_RVA: 0x88a713c
        public bool HasLocal(string key)
        {
            return _variables.ContainsKey(key);
        }

        // PORTED_RVA: 0x88a7194
        public void Share(BlackboardVariable variable)
        {
            if (variable == null)
            {
                throw new ArgumentNullException("variable");
            }

            Remove(variable.Key);
            _variables[variable.Key] = variable;
            if (_borrowed == null)
            {
                _borrowed = new HashSet<string>();
            }

            _borrowed.Add(variable.Key);
        }

        // PORTED_RVA: 0x88a72c4
        public void Remove(string key)
        {
            if (_variables.Remove(key, out BlackboardVariable variable))
            {
                Release(key, variable);
            }
        }

        // PORTED_RVA: 0x88a7344
        public bool Has(string key)
        {
            return _variables.ContainsKey(key) || ParentHas(key);
        }

        // PORTED_RVA: 0x88a73bc
        private bool ParentHas(string key)
        {
            IBlackboardValues cur = _parent;
            while (cur != null)
            {
                if (cur is Blackboard bb)
                {
                    if (bb._variables.ContainsKey(key))
                    {
                        return true;
                    }

                    cur = bb._parent;
                }
                else
                {
                    return cur.TryGetBoxed(key, out _);
                }
            }

            return false;
        }

        // PORTED_RVA: 0x88a74e4
        public bool TryGetBoxed(string key, out object value)
        {
            if (_variables.TryGetValue(key, out BlackboardVariable variable))
            {
                value = variable.BoxedValue;
                return true;
            }

            value = null;
            return false;
        }

        // PORTED_RVA: 0x88a758c
        public BlackboardVariable GetVariable(string key)
        {
            return _variables.TryGetValue(key, out BlackboardVariable variable) ? variable : null;
        }

        // PORTED_RVA: 0x65b261c
        public T GetValue<T>(string key, T fallback = default)
        {
            return TryGetValue(key, out T value) ? value : fallback;
        }

        // PORTED_RVA: 0x65b63d4
        public bool TryGetValue<T>(string key, out T value)
        {
            value = default;
            if (_variables.TryGetValue(key, out BlackboardVariable variable))
            {
                if (variable is BlackboardVariable<T> typed)
                {
                    value = typed.Value;
                    return true;
                }

                return false;
            }

            return TryGetInherited(key, out value);
        }

        // PORTED_RVA: 0x65b5190
        private bool TryGetInherited<T>(string key, out T value)
        {
            value = default;
            IBlackboardValues cur = _parent;
            while (cur != null)
            {
                if (cur is Blackboard bb)
                {
                    if (bb._variables.TryGetValue(key, out BlackboardVariable variable))
                    {
                        MarkInheritedRead(key);
                        if (variable is BlackboardVariable<T> typed)
                        {
                            value = typed.Value;
                            return true;
                        }

                        return false;
                    }

                    cur = bb._parent;
                }
                else
                {
                    if (!cur.TryGetBoxed(key, out object boxed))
                    {
                        return false;
                    }

                    MarkInheritedRead(key);
                    if (boxed is T typedValue)
                    {
                        value = typedValue;
                        return true;
                    }

                    return false;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x65b2950
        public BlackboardVariable SetValue<T>(string key, T value)
        {
            return SetValueInternal(key, value, null);
        }

        // PORTED_RVA: 0x65b2ca0
        public BlackboardVariable SetValue<T>(string key, T value, BlackboardScope scope)
        {
            return SetValueInternal(key, value, scope);
        }

        // PORTED_RVA: 0x65b3208
        private BlackboardVariable SetValueInternal<T>(string key, T value, BlackboardScope? scope)
        {
            if (_variables.TryGetValue(key, out BlackboardVariable existing))
            {
                if (existing is BlackboardVariable<T> typed)
                {
                    if (scope.HasValue)
                    {
                        typed.Scope = scope.Value;
                    }

                    typed.Value = value;
                    return typed;
                }

                TypeMismatchSink?.Invoke(
                    "key '" + key + "': cell holds " + existing.ValueType.Name +
                    ", write of " + typeof(T).Name + " rejected");
                return existing;
            }

            BlackboardVariable<T> created = _pool.Acquire<T>(key);
            if (scope.HasValue)
            {
                created.Scope = scope.Value;
            }

            created.SetValueSilent(value);
            _variables[key] = created;
            return created;
        }

        // PORTED_RVA: 0x88a7604
        private void MarkInheritedRead(string key)
        {
            if (_inheritedReads == null)
            {
                _inheritedReads = new HashSet<string>();
            }

            _inheritedReads.Add(key);
        }

        // PORTED_RVA: 0x88a76b0
        private void Release(string key, BlackboardVariable variable)
        {
            if (_borrowed != null && _borrowed.Remove(key))
            {
                return;
            }

            _pool.Release(variable);
        }

        // PORTED_RVA: 0x88a7738
        public void ClearTransient()
        {
            List<string> toRemove = null;
            foreach (KeyValuePair<string, BlackboardVariable> kvp in _variables)
            {
                if (kvp.Value.Scope == BlackboardScope.Transient)
                {
                    if (toRemove == null)
                    {
                        toRemove = new List<string>();
                    }

                    toRemove.Add(kvp.Key);
                }
            }

            if (toRemove == null)
            {
                return;
            }

            for (int i = 0; i < toRemove.Count; i++)
            {
                string key = toRemove[i];
                if (_variables.Remove(key, out BlackboardVariable variable))
                {
                    Release(key, variable);
                }
            }
        }
    }
}
