// PORTED_CLASS: Assets.Core.Any.GameObjectsFactory`1
using System;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Assets.Core.Any
{
    public class GameObjectsFactory<TInstance> where TInstance : UnityEngine.Object
    {
        private IdentifiedInstanceCache<string, TInstance> _cache;
        private string _defaultNameParserRegEx = "[ ]*[(][0-9a-zA-Z]*[)]";
        private readonly Action<TInstance> _disposer;
        private readonly Func<TInstance, string> _instanceIdParser;

        // PORTED_RVA: 0x6bdef18
        public GameObjectsFactory(Action<TInstance> disposer, Func<TInstance, string> instanceIdParser = null)
        {
            _disposer = disposer;
            _instanceIdParser = instanceIdParser;
            _cache = new IdentifiedInstanceCache<string, TInstance>(_disposer);
        }

        // PORTED_RVA: 0x6bdeffc
        public TInstance Create(TInstance prefab, Transform parent)
        {
            TInstance instance = _cache.Get(ParseId(prefab));
            if (instance == null)
            {
                return UnityEngine.Object.Instantiate(prefab, parent);
            }

            GameObject go = (instance as MonoBehaviour).gameObject;
            if (go.GetInstanceID() != parent.GetInstanceID())
            {
                go.transform.SetParent(parent, false);
            }

            return instance;
        }

        // PORTED_RVA: 0x6bdf18c
        public void Release(TInstance instance)
        {
            string id = ParseId(instance);
            _disposer(instance);
            _cache.Release(id, instance);
        }

        // PORTED_RVA: 0x6bdf204
        private string ParseId(TInstance instance)
        {
            return _instanceIdParser != null ? _instanceIdParser(instance) : RoundedBracketsRemover(instance);
        }

        // PORTED_RVA: 0x6bdf220
        private string RoundedBracketsRemover(TInstance instance)
        {
            return Regex.Replace(instance.name, _defaultNameParserRegEx, string.Empty);
        }
    }
}
