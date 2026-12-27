// PORTED_CLASS: Assets.Core.Game.Dialogs.BirthdayWindow.BirthdayDialogUpgradeSkinWindowContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Dialogs.Wardrobe;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.BirthdayWindow
{
    public sealed class BirthdayDialogUpgradeSkinWindowContainer : MonoBehaviour
    {
        [SerializeField]
        private CustomText _progressText;
        [SerializeField]
        private Image _progressImage;
        [SerializeField]
        private Image _progressResourceImage;
        [SerializeField]
        private Button _getSkinButton;
        [Space]
        [SerializeField]
        private StateElementBase _gradeState;
        [SerializeField]
        private StateElementBase _completedGradeState;
        [SerializeField]
        private StateElementBase _enableProgressState;
        [Space]
        [SerializeField]
        private Button _firstGradeButton;
        [SerializeField]
        private Button _secondGradeButton;
        [SerializeField]
        private Button _thirdGradeButton;
        [Space]
        [SerializeField]
        private SkinPreviewDialog _skinPreview;
        [SerializeField]
        private BirthdaySkinIconContainer _skinButton;
        [SerializeField]
        private PerkViewContainer _perkViewContainer;

        public StateElementBase SelectedGradeState
        {
            // PORTED_RVA: 0x52a5498
            get => _gradeState;
        }

        public StateElementBase CompletedGradeState
        {
            // PORTED_RVA: 0x52a54a0
            get => _completedGradeState;
        }

        public StateElementBase EnableProgressState
        {
            // PORTED_RVA: 0x52a54a8
            get => _enableProgressState;
        }

        public Button GetSkinButton
        {
            // PORTED_RVA: 0x52a54b0
            get => _getSkinButton;
        }

        public Image ProgressResourceImage
        {
            // PORTED_RVA: 0x52a54b8
            get => _progressResourceImage;
        }

        public CustomText ProgressText
        {
            // PORTED_RVA: 0x52a54c0
            get => _progressText;
        }

        public Image ProgressImage
        {
            // PORTED_RVA: 0x52a54c8
            get => _progressImage;
        }

        public SkinPreviewDialog SkinPreview
        {
            // PORTED_RVA: 0x52a54d0
            get => _skinPreview;
        }

        public PerkViewContainer PerkViewContainer
        {
            // PORTED_RVA: 0x52a54d8
            get => _perkViewContainer;
        }

        public BirthdaySkinIconContainer SkinIconContainer
        {
            // PORTED_RVA: 0x52a54e0
            get => _skinButton;
        }

        public Button FirstGradeButton
        {
            // PORTED_RVA: 0x52a54e8
            get => _firstGradeButton;
        }

        public Button SecondGradeButton
        {
            // PORTED_RVA: 0x52a54f0
            get => _secondGradeButton;
        }

        public Button ThirdGradeButton
        {
            // PORTED_RVA: 0x52a54f8
            get => _thirdGradeButton;
        }

        // PORTED_RVA: 0x52a5500
        public BirthdayDialogUpgradeSkinWindowContainer()
        {
        }
    }
}
