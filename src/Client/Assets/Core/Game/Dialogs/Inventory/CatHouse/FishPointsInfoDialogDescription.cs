// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.FishPointsInfoDialogDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class FishPointsInfoDialogDescription : Description
    {
        public string Title;
        public string CellPrefab;

        // PORTED_RVA: 0x51664c0
        public FishPointsInfoDialogDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Title = descrNode.GetString("title", string.Empty);
            CellPrefab = descrNode.GetString("cell_prefab", string.Empty);
        }
    }
}
