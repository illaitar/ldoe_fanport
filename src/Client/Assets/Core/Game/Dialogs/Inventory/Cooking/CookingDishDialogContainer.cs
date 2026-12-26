// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingDishDialogContainer
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingDishDialogContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private CookingDishContainer _dishContainer;
        [SerializeField]
        private Button _closeButton;
        [HeaderAttribute("Menu")]
        [SerializeField]
        private Transform _menuScrollRect;

        // PORTED_RVA: 0x50fbfc8
        public Transform MenuScrollRect => _menuScrollRect;

        // PORTED_RVA: 0x50fbfd0
        public CookingDishContainer DishContainer => _dishContainer;

        // PORTED_RVA: 0x50fbfd8
        public GameObject Root => _root;

        // PORTED_RVA: 0x50fbfe0
        public Button CloseButton => _closeButton;

        // PORTED_RVA: 0x50fbfe8
        public CookingDishDialogContainer()
        {
        }
    }
}
