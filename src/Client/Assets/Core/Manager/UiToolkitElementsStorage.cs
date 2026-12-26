using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Assets.Core.Manager
{
    public sealed class UiToolkitElementsStorage
    {
        private readonly Dictionary<string, HashSet<VisualElement>> _elements = new Dictionary<string, HashSet<VisualElement>>();

        public event Action<string, VisualElement> OnElementsAdd;
        public event Action<string, VisualElement> OnElementsRemove;

        public void Register(string id, VisualElement element)
        {
            if (element == null || string.IsNullOrEmpty(id))
            {
                return;
            }
            if (!_elements.TryGetValue(id, out HashSet<VisualElement> set))
            {
                set = new HashSet<VisualElement>();
                _elements.Add(id, set);
            }
            if (set.Add(element))
            {
                OnElementsAdd?.Invoke(id, element);
            }
        }

        public void UnRegister(string id, VisualElement element)
        {
            if (element == null || string.IsNullOrEmpty(id))
            {
                return;
            }
            if (_elements.TryGetValue(id, out HashSet<VisualElement> set) && set.Remove(element))
            {
                OnElementsRemove?.Invoke(id, element);
            }
        }

        public ICollection<VisualElement> Get(string id)
        {
            if (!string.IsNullOrEmpty(id) && _elements.TryGetValue(id, out HashSet<VisualElement> set))
            {
                return set;
            }
            return Array.Empty<VisualElement>();
        }

        public UiToolkitElementsStorage()
        {
        }
    }
}
