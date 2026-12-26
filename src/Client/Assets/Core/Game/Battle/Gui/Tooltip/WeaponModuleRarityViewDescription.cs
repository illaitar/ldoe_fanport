// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltip.WeaponModuleRarityViewDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.Tooltip
{
    public class WeaponModuleRarityViewDescription
    {
        // PORTED_RVA: 0x4c937f0
        // PORTED_RVA: 0x4c937fc
        public Color PointColor { get; private set; }

        // PORTED_RVA: 0x4c93808
        // PORTED_RVA: 0x4c93814
        public Color FontColor { get; private set; }

        // PORTED_RVA: 0x4c93820
        public WeaponModuleRarityViewDescription(IDictionary<string, object> viewNode)
        {
            PointColor = viewNode.GetColor32("color", default);
            FontColor = viewNode.GetColor32("font_color", default);
        }
    }
}
