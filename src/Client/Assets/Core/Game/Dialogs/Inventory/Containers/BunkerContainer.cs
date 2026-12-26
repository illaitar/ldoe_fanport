// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.BunkerContainer
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class BunkerContainer : BaseCollectionContainer
    {
        [SpaceAttribute]
        public List<Image> Lights;
        [SpaceAttribute]
        public CustomText AccessDeniedLabel;
        public CustomText AccessGrantedLabel;

        // PORTED_RVA: 0x5143ca8
        public BunkerContainer()
        {
        }
    }
}
