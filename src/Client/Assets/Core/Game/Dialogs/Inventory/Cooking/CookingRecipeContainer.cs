// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingRecipeContainer
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingRecipeContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private Image _icon;
        [SerializeField]
        private StateGroup _selectionStateGroup;
        [SerializeField]
        private StateGroup _cookingStateGroup;
        [SerializeField]
        private TextMeshProUGUI _cookingTimeLabel;
        [SerializeField]
        private Image _timerImage;

        // PORTED_RVA: 0x5101720
        public Image Icon => _icon;

        // PORTED_RVA: 0x5101728
        public GameObject Root => _root;

        // PORTED_RVA: 0x5101730
        public StateGroup SelectionStateGroup => _selectionStateGroup;

        // PORTED_RVA: 0x5101738
        public StateGroup CookingStateGroup => _cookingStateGroup;

        // PORTED_RVA: 0x5101740
        public TextMeshProUGUI CookingTimeLabel => _cookingTimeLabel;

        // PORTED_RVA: 0x5101748
        public Image TimerImage => _timerImage;

        // PORTED_RVA: 0x5101750
        public CookingRecipeContainer()
        {
        }
    }
}
