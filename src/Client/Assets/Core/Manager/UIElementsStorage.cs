using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Manager
{
    public static class UIElementsStorage
    {
        private static readonly Dictionary<string, HashSet<UIElementObject>> Dictionary = new Descriptions<HashSet<UIElementObject>>();

        public static event Action<UIElementObject> OnElementsAdd;
        public static event Action<UIElementObject> OnElementsRemove;
        public static event Action<UIElementObject, UIElementState> OnElementsStateChange;

        public static void Register(UIElementObject uiElement)
        {
            if (string.IsNullOrEmpty(uiElement.Id))
            {
                return;
            }
            if (!Dictionary.TryGetValue(uiElement.Id, out HashSet<UIElementObject> set))
            {
                set = new HashSet<UIElementObject>();
                Dictionary.Add(uiElement.Id, set);
            }
            uiElement.OnStateUpdate += UIElementOnStateUpdate;
            set.Add(uiElement);
            CallElementsAdd(uiElement);
        }

        private static void CallElementsAdd(UIElementObject uiElement)
        {
            OnElementsAdd?.Invoke(uiElement);
        }

        public static void UnRegister(UIElementObject uiElement)
        {
            if (string.IsNullOrEmpty(uiElement.Id))
            {
                return;
            }
            if (Dictionary.TryGetValue(uiElement.Id, out HashSet<UIElementObject> set))
            {
                set.Remove(uiElement);
                uiElement.OnStateUpdate -= UIElementOnStateUpdate;
                CallElementsRemove(uiElement);
            }
        }

        public static ICollection<UIElementObject> Get(string key)
        {
            if (!Dictionary.TryGetValue(key, out HashSet<UIElementObject> set))
            {
                set = new HashSet<UIElementObject>();
                Dictionary.Add(key, set);
            }
            ValidateUIElements(set);
            return set;
        }

        private static void ValidateUIElements(HashSet<UIElementObject> hashSet)
        {
            hashSet.RemoveWhere(item => item == null);
        }

        private static void CallElementsRemove(UIElementObject uiElement)
        {
            OnElementsRemove?.Invoke(uiElement);
        }

        private static void UIElementOnStateUpdate(UIElementObject element, UIElementState state)
        {
            OnElementsStateChange?.Invoke(element, state);
        }

        private static void ResetStatics()
        {
            Dictionary.Clear();
            OnElementsAdd = null;
            OnElementsRemove = null;
            OnElementsStateChange = null;
        }
    }
}
