// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.PaintingPricesPanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class PaintingPricesPanelContainer : MonoBehaviour
    {
        public GameObject Root;
        public List<PaintingPricePanelController> PriceControllers;

        // PORTED_RVA: 0x52741b4
        public PaintingPricesPanelContainer()
        {
        }
    }
}
