// PORTED_CLASS: Assets.Core.Models.Users.Migrations.WeaponItemWithSlots
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Assets.Core.Models.Users.Migrations
{
    public class WeaponItemWithSlots
    {
        private readonly string _id;
        private readonly IList<string> _slotsMask;

        // PORTED_RVA: 0x602457c
        public WeaponItemWithSlots(string id, IList<string> slotsMask)
        {
            _id = id;
            _slotsMask = slotsMask;
        }

        // PORTED_RVA: 0x6024728
        public bool CheckModules(string id, string slots)
        {
            if (_id != id)
            {
                return false;
            }

            for (int i = 0; i < _slotsMask.Count; i++)
            {
                if (Regex.IsMatch(slots, _slotsMask[i]))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
