// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.GlobalMapPointListView`1
using System.Collections.Generic;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint
{
    public class GlobalMapPointListView<T> : MonoBehaviour, IGlobalMapPointListView where T : Component, IGlobalMapPointContainer
    {
        [SerializeField]
        protected List<T> _items;

        private readonly Stack<T> _stackItems = new Stack<T>();

        // PORTED_RVA: 0x6c09e68
        public virtual void Init(GameManager manager)
        {
            foreach (T item in _items)
            {
                _stackItems.Push(item);
            }
        }

        // PORTED_RVA: 0x6c09f78
        public virtual T Get(string id = null)
        {
            if (_stackItems.Count > 0)
            {
                return _stackItems.Pop();
            }
            T val = Object.Instantiate(_items[0], _items[0].transform.parent);
            _items.Add(val);
            return val;
        }

        // PORTED_RVA: 0x6c0a0cc
        public IGlobalMapPointContainer GetView(string id = null)
        {
            return Get(id);
        }

        // PORTED_RVA: 0x6c0a0d8
        public void Free(IGlobalMapPointContainer item)
        {
            _stackItems.Push((T)item);
        }

        // PORTED_RVA: 0x6c0a164
        public GlobalMapPointListView()
        {
        }
    }
}
