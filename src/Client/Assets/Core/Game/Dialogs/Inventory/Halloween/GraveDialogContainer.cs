// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Halloween.GraveDialogContainer
using Assets.Core.Game.Dialogs.Inventory.HardMode;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Halloween
{
    public class GraveDialogContainer : MonoBehaviour
    {
        [Space]
        public GameObject Root;
        [Space]
        public Image CellIcon;
        [Space]
        public Sprite DefaultSprite;
        [Space]
        public StackDropController StackDropController;
        [Space]
        public CustomText AmountLabel;
        [Space]
        public Animation Animation;

        // PORTED_RVA: 0x50c98dc
        public GraveDialogContainer()
        {
        }
    }
}
