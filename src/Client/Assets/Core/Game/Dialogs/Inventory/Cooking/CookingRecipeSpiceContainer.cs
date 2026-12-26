// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingRecipeSpiceContainer
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingRecipeSpiceContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private Image _icon;
        [SerializeField]
        private CustomText _currentAmount;
        [SerializeField]
        private StateCustomTextColor _amountState;
        [SerializeField]
        private GameObject _selectionGo;
        [SerializeField]
        private Button _buttonBuy;

        // PORTED_RVA: 0x5102980
        public GameObject Root => _root;

        // PORTED_RVA: 0x5102988
        public Image Icon => _icon;

        // PORTED_RVA: 0x5102990
        public CustomText CurrentAmount => _currentAmount;

        // PORTED_RVA: 0x5102998
        public StateCustomTextColor AmountState => _amountState;

        // PORTED_RVA: 0x51029a0
        public GameObject SelectionGo => _selectionGo;

        // PORTED_RVA: 0x51029a8
        public Button ButtonBuy => _buttonBuy;

        // PORTED_RVA: 0x51029b0
        public CookingRecipeSpiceContainer()
        {
        }
    }
}
