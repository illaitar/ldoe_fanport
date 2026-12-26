using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.PcSettings;
using Extensions;
using UnityEngine.InputSystem;

namespace Core.Game.Input
{
    public class InputBindingsSaveHandler : ISaveableSettings
    {
        private readonly InputRebinder _inputRebinder;
        private readonly InputActionAsset _asset;

        public string SaveNodeName => "bindings_overrides";

        public InputBindingsSaveHandler(InputRebinder inputRebinder, InputActionAsset asset)
        {
            _inputRebinder = inputRebinder;
            _asset = asset;
        }

        public void Save(ISerializeWriter writer)
        {
            Dictionary<string, string> overrides = CollectBindingsOverrides(_asset);
            writer.WriteDictionaryStart();
            bool flag = false;
            foreach (KeyValuePair<string, string> pair in overrides)
            {
                if (flag)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(pair.Key, pair.Value);
                flag = true;
            }
            writer.WriteDictionaryEnd();
        }

        public void Load(IDictionary<string, object> saveDictionary)
        {
            IDictionary<string, object> node = saveDictionary.GetNode("bindings_overrides");
            foreach (InputActionMap actionMap in _asset.actionMaps)
            {
                foreach (InputAction action in actionMap.actions)
                {
                    for (int i = 0; i < action.bindings.Count; i++)
                    {
                        string key = BindingToHumanReadableString(actionMap.name, action.name, i);
                        if (node.TryGetValue(key, out object value))
                        {
                            _inputRebinder.ApplyBindingOverride(action, i, value.ToString());
                        }
                    }
                }
            }
        }

        private Dictionary<string, string> CollectBindingsOverrides(InputActionAsset actionAsset)
        {
            Dictionary<string, string> overrides = new Dictionary<string, string>();
            foreach (InputActionMap actionMap in actionAsset.actionMaps)
            {
                foreach (InputAction action in actionMap.actions)
                {
                    for (int i = 0; i < action.bindings.Count; i++)
                    {
                        InputBinding binding = action.bindings[i];
                        if (binding.hasOverrides)
                        {
                            string key = BindingToHumanReadableString(actionMap.name, action.name, i);
                            overrides[key] = binding.overridePath;
                        }
                    }
                }
            }
            return overrides;
        }

        private string BindingToHumanReadableString(string actionMap, string action, int bindingIndex)
        {
            return string.Format("{0}/{1}/Binding[{2}]", actionMap, action, bindingIndex);
        }
    }
}
