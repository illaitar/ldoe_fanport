// PORTED_CLASS: Assets.Core.Models.WeaponSlots.View.WeaponSlotView
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.WeaponSlots.View
{
    public class WeaponSlotView : IDescription, IIdentified
    {
        public string Id { get; private set; }
        public string Icon { get; private set; }
        public string Caption { get; private set; }

        // PORTED_RVA: 0x5b75a6c
        public WeaponSlotView(string id, IDictionary<string, object> descrNode)
        {
            Id = id;
            Icon = descrNode.GetString("icon");
            Caption = descrNode.GetString("caption");
        }
    }
}
