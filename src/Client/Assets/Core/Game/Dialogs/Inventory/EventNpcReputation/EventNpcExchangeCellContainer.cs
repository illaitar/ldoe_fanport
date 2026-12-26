// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EventNpcReputation.EventNpcExchangeCellContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.EventNpcReputation
{
    public class EventNpcExchangeCellContainer : MonoBehaviour
    {
        [Space]
        public RectTransform CellTransform;
        [Space]
        public Image Icon;
        public Image BlockIcon;
        [Space]
        public SpriteFeelAnimation Bar;

        // PORTED_RVA: 0x50daa08
        public EventNpcExchangeCellContainer()
        {
        }
    }
}
