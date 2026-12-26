// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltip.WeaponModulesTooltipRarityViewDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.Tooltip
{
    public class WeaponModulesTooltipRarityViewDescription
    {
        // PORTED_RVA: 0x4c9393c
        // PORTED_RVA: 0x4c93944
        public Dictionary<string, WeaponModuleRarityViewDescription> ViewDescriptions { get; private set; }

        // PORTED_RVA: 0x4c9394c
        // PORTED_RVA: 0x4c93958
        public Color EmptyCellColor { get; private set; }

        // PORTED_RVA: 0x4c93964
        public WeaponModulesTooltipRarityViewDescription(IDictionary<string, object> viewNode)
        {
            ViewDescriptions = new Dictionary<string, WeaponModuleRarityViewDescription>();
            foreach (var pair in viewNode.GetNode("rarity"))
            {
                ViewDescriptions.Add(pair.Key, new WeaponModuleRarityViewDescription((IDictionary<string, object>)pair.Value));
            }

            EmptyCellColor = viewNode.GetColor32("empty_cell_color", default);
        }
    }
}
