// PORTED_CLASS: Assets.Core.Models.Weapon.Views.WeaponViews
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.Weapon.Views
{
    public class WeaponViews : DebugDictionary<string, WeaponView>
    {
        // PORTED_RVA: 0x5b7b810
        public WeaponViews(IDictionary<string, object> node)
        {
            foreach (KeyValuePair<string, object> pair in node)
            {
                Add(pair.Key, new WeaponView(pair.Key, (IDictionary<string, object>)pair.Value));
            }
        }
    }
}
