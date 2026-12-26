// PORTED_CLASS: Assets.Core.Game.Dialogs.Raids.TransportStatusDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Raids
{
    public class TransportStatusDescription
    {
        private readonly Dictionary<string, ModuleViewDescription> _modules;
        private readonly Dictionary<string, Color> _colors;

        // PORTED_RVA: 0x4ec5fd8
        public TransportStatusDescription(IDictionary<string, object> descrNode)
        {
            IDictionary<string, object> modulesNode = descrNode.GetNode("modules");
            _modules = new Dictionary<string, ModuleViewDescription>(modulesNode.Count);
            foreach (string key in modulesNode.Keys)
            {
                _modules.Add(key, new ModuleViewDescription(modulesNode.GetNode(key)));
            }

            IDictionary<string, object> colorsNode = descrNode.GetNode("colors");
            _colors = new Dictionary<string, Color>(colorsNode.Count);
            foreach (string key in colorsNode.Keys)
            {
                _colors.Add(key, colorsNode.GetColor32(key));
            }
        }

        // PORTED_RVA: 0x4ec79fc
        public bool TryGetIconIdAndColor(string moduleId, out string iconId, out Color color)
        {
            iconId = string.Empty;
            color = Color.white;
            if (!_modules.TryGetValue(moduleId, out ModuleViewDescription view))
            {
                return false;
            }

            iconId = view.Icon;
            return _colors.TryGetValue(view.ColorId, out color);
        }
    }
}
