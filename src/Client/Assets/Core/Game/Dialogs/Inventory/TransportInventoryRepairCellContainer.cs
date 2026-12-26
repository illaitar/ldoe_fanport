// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.TransportInventoryRepairCellContainer
using Assets.Core.Any.Tween;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class TransportInventoryRepairCellContainer : MonoBehaviour
    {
        public GameObject Root;
        public GameObject Highlight;
        public Image Icon;
        public TweenAnimation DropAnimation;

        // PORTED_RVA: 0x5084864
        public TransportInventoryRepairCellContainer()
        {
        }
    }
}
