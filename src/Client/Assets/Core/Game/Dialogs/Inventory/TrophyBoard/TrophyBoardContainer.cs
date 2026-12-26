// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.TrophyBoard.TrophyBoardContainer
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.TrophyBoard
{
    public class TrophyBoardContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x508ee60
        [field: SerializeField]
        public GameObject Root { get; private set; }

        // PORTED_RVA: 0x508ee70
        [field: SerializeField]
        public Localize Title { get; private set; }

        // PORTED_RVA: 0x508ee80
        [field: SerializeField]
        public Localize Description { get; private set; }

        // PORTED_RVA: 0x508ee90
        [field: SerializeField]
        public Image IconForDescription { get; private set; }

        // PORTED_RVA: 0x508eea0
        [field: SerializeField]
        public InventoryCellController Cell { get; private set; }

        // PORTED_RVA: 0x508eeb0
        public TrophyBoardContainer()
        {
        }
    }
}
