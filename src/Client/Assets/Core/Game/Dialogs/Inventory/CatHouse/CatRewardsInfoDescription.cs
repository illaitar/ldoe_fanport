// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.CatRewardsInfoDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class CatRewardsInfoDescription : Description
    {
        public string Title;

        // PORTED_RVA: 0x5163870
        public CatRewardsInfoDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Title = descrNode.GetString("title", string.Empty);
        }
    }
}
