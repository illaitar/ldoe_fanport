// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.TagViewSlot
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    [Serializable]
    public sealed class TagViewSlot
    {
        public GameObject Root;
        public Image Icon;

        // PORTED_RVA: 0x5144520
        public TagViewSlot()
        {
        }
    }
}
