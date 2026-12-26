// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors.PriceBuildButtonContainer
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors
{
    public class PriceBuildButtonContainer : BuildButtonContainer
    {
        public Color ActiveColor;
        public Color InActiveColor;
        [Space]
        public List<PriceItemController> PriceItems;

        // PORTED_RVA: 0x4cc5510
        public PriceBuildButtonContainer()
        {
        }
    }
}
