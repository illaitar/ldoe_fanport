// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingDishContainer
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Craft.Controllers;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingDishContainer : MonoBehaviour
    {
        [SerializeField]
        private Button _skipButton;
        [SerializeField]
        private Button _startButton;
        [SerializeField]
        private Button _useButton;
        [SerializeField]
        private Button _takeButton;
        [SerializeField]
        private AdsButtonContainer _adsButton;
        [SerializeField]
        private StateGroup _buttonsState;
        [SerializeField]
        private StateGroup _messageState;
        [SerializeField]
        private CustomText _messageText;
        [SerializeField]
        private LabelNotifyController _notify;
        [SpaceAttribute]
        [SerializeField]
        private StateGroup _cookingStateGroup;
        [SerializeField]
        private StateGroup _cookingSelectStateGroup;
        [SpaceAttribute]
        [SerializeField]
        private CookingSaucepanController _saucepan;
        [SerializeField]
        private CustomText _saucepanTimer;
        [SerializeField]
        private Image _saucepanTimerImage;
        [SpaceAttribute]
        [SerializeField]
        private CustomText _recipeName;
        [SerializeField]
        private CustomText _foodDescriptionLabel;
        [SerializeField]
        private CustomText _successChanceLabel;
        [SerializeField]
        private CustomText _timer;
        [SerializeField]
        private CustomText _unlockTip;
        [SerializeField]
        private List<CookingRecipeSpiceController> _spiceItems;
        [SerializeField]
        private List<CookingRecipeItemController> _priceItems;
        [SerializeField]
        private StateGroup _priceCountState;
        [SerializeField]
        private Image _unlockStackImage;
        [SpaceAttribute]
        [SerializeField]
        private CustomText _resultText;
        [SerializeField]
        private Image _resultImage;
        [SerializeField]
        private GameObject _resultCellGo;

        // PORTED_RVA: 0x50fb1f8
        public LabelNotifyController Notify => _notify;

        // PORTED_RVA: 0x50fb200
        public Button SkipButton => _skipButton;

        // PORTED_RVA: 0x50fb208
        public Button StartButton => _startButton;

        // PORTED_RVA: 0x50fb210
        public Button UseButton => _useButton;

        // PORTED_RVA: 0x50fb218
        public Button TakeButton => _takeButton;

        // PORTED_RVA: 0x50fb220
        public AdsButtonContainer AdsButton => _adsButton;

        // PORTED_RVA: 0x50fb228
        public StateGroup ButtonsState => _buttonsState;

        // PORTED_RVA: 0x50fb230
        public StateGroup MessageState => _messageState;

        // PORTED_RVA: 0x50fb238
        public CustomText MessageText => _messageText;

        // PORTED_RVA: 0x50fb240
        public StateGroup CookingStateGroup => _cookingStateGroup;

        // PORTED_RVA: 0x50fb248
        public StateGroup CookingSelectStateGroup => _cookingSelectStateGroup;

        // PORTED_RVA: 0x50fb250
        public CookingSaucepanController Saucepan => _saucepan;

        // PORTED_RVA: 0x50fb258
        public CustomText SaucepanTimer => _saucepanTimer;

        // PORTED_RVA: 0x50fb260
        public Image SaucepanTimerImage => _saucepanTimerImage;

        // PORTED_RVA: 0x50fb268
        public CustomText RecipeName => _recipeName;

        // PORTED_RVA: 0x50fb270
        public CustomText FoodDescriptionLabel => _foodDescriptionLabel;

        // PORTED_RVA: 0x50fb278
        public CustomText SuccessChanceLabel => _successChanceLabel;

        // PORTED_RVA: 0x50fb280
        public CustomText Timer => _timer;

        // PORTED_RVA: 0x50fb288
        public CustomText UnlockTip => _unlockTip;

        // PORTED_RVA: 0x50fb290
        public List<CookingRecipeSpiceController> SpiceItems => _spiceItems;

        // PORTED_RVA: 0x50fb298
        public List<CookingRecipeItemController> PriceItems => _priceItems;

        // PORTED_RVA: 0x50fb2a0
        public StateGroup PriceCountState => _priceCountState;

        // PORTED_RVA: 0x50fb2a8
        public Image UnlockStackImage => _unlockStackImage;

        // PORTED_RVA: 0x50fb2b0
        public CustomText ResultText => _resultText;

        // PORTED_RVA: 0x50fb2b8
        public Image ResultImage => _resultImage;

        // PORTED_RVA: 0x50fb2c0
        public GameObject ResultCellGo => _resultCellGo;

        // PORTED_RVA: 0x50fb2c8
        public CookingDishContainer()
        {
        }
    }
}
