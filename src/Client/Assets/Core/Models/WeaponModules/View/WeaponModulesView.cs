// PORTED_CLASS: Assets.Core.Models.WeaponModules.View.WeaponModulesView
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.WeaponModules.View
{
    public class WeaponModulesView : DebugDictionary<string, WeaponModuleView>
    {
        public List<string> Weapons { get; private set; }

        // PORTED_RVA: 0x5b77f6c
        public WeaponModulesView(IDictionary<string, object> node)
        {
            Weapons = node.GetStringList("weapons");
            IDictionary<string, object> modulesNode = node.GetNode("modules");
            foreach (KeyValuePair<string, object> pair in modulesNode)
            {
                Add(pair.Key, new WeaponModuleView((IDictionary<string, object>)pair.Value));
            }
        }
    }
}
