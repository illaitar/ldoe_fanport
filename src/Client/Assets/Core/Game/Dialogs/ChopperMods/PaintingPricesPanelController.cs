// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.PaintingPricesPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.PaintPatterns.View;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class PaintingPricesPanelController : ControllerBase
    {
        public PaintingPricesPanelContainer Container;

        // PORTED_RVA: 0x5273a68
        public void Init(PaintPatternView patternView, Player player, string inventoriesGetterId)
        {
            int index = 0;
            foreach (KeyValuePair<string, int> paint in patternView.Paints)
            {
                Container.PriceControllers[index].Init(paint, player, inventoriesGetterId);
                index++;
            }
        }

        // PORTED_RVA: 0x52741bc
        public override void Dispose()
        {
            foreach (PaintingPricePanelController priceController in Container.PriceControllers)
            {
                priceController.Dispose();
            }
        }

        // PORTED_RVA: 0x52742f8
        public PaintingPricesPanelController()
        {
        }
    }
}
