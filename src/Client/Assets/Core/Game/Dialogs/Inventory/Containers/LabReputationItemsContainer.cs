// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.LabReputationItemsContainer
using Assets.Core.Any.Tween;
using Assets.Core.Game.Dialogs.Inventory.HardMode;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class LabReputationItemsContainer : MonoBehaviour
    {
        public GameObject Root;
        public StackDropController StackDropController;
        [SpaceAttribute]
        public CustomText UpLevelText;
        public OverflowSpriteFeelAnimation OverflowSpriteFeelAnimation;
        public AlphaAnimation UpLevelNotifyAnimation;
        public ColorAnimation CurrentLevelColorAnimation;
        public ScaleAnimation CurrentLevelScaleAnimation;
        [RangeAttribute(0f, 1f)]
        public float AnimateLevelUpAt;
        [SpaceAttribute]
        public Image TitleIcon;
        public Localize TitleLabel;
        [SpaceAttribute]
        [SerializeField]
        private GameObject _descriptionIconGo;
        public Localize DescriptionTitle;
        public Localize DescriptionText;
        public Image DescriptionIcon;
        [SpaceAttribute]
        public GameObject RewardAvailableGO;
        public Localize RewardAvailableLabel;
        public Transform NotifyTransform;
        [SpaceAttribute]
        public Image[] StackImages;
        [SpaceAttribute]
        [SerializeField]
        private GameObject _progressGo;
        [SerializeField]
        private Image _progress;
        [SpaceAttribute]
        [SerializeField]
        private CustomText _amountText;
        [SerializeField]
        private CustomText _amountSeparatorText;
        [SerializeField]
        private CustomText _maxAmountText;
        [SerializeField]
        private CustomText _reputationLevelText;
        [SpaceAttribute]
        [SerializeField]
        private GameObject _buttonGo;
        [SerializeField]
        private Button _button;
        [SerializeField]
        private Localize _buttonText;

        public Button Button
        {
            // PORTED_RVA: 0x5144540
            get => _button;
        }

        // PORTED_RVA: 0x5144548
        public void SetStateByResourceType(bool isExperienceResource)
        {
            _descriptionIconGo.SetSafeActive(!isExperienceResource);
            _progressGo.SetSafeActive(isExperienceResource);
            _reputationLevelText.gameObject.SetSafeActive(isExperienceResource);
        }

        // PORTED_RVA: 0x51445a4
        public void SetProgress(double currentValue, double maxValue)
        {
            _amountText.text = ((int)currentValue).ToString();
            _maxAmountText.text = ((int)maxValue).ToString();
        }

        // PORTED_RVA: 0x5144648
        public void SetLevel(string level)
        {
            _reputationLevelText.text = level;
        }

        // PORTED_RVA: 0x5144660
        public void SetActiveButton(bool isActive)
        {
            _buttonGo.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x514466c
        public void SetButtonTerm(string term)
        {
            _buttonText.SetTerm(term);
        }

        // PORTED_RVA: 0x5144684
        public void SetAvailableButton(bool isAvailable)
        {
            _button.interactable = isAvailable;
        }

        // PORTED_RVA: 0x51446a0
        public void SetProgressBarColor(Color color)
        {
            _progress.color = color;
        }

        // PORTED_RVA: 0x51446c0
        public void SetProgressTextColor(Color color)
        {
            _amountText.color = color;
            _maxAmountText.color = color;
            _amountSeparatorText.color = color;
        }

        // PORTED_RVA: 0x5144740
        public LabReputationItemsContainer()
        {
            AnimateLevelUpAt = 0.9f;
        }
    }
}
