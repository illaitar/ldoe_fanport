// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.RoadmapTooltipContainer
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public sealed class RoadmapTooltipContainer : MonoBehaviour
    {
        [SerializeField]
        private StateElementBase _enabledState;
        [SerializeField]
        private StateGraphic _grayscaleState;
        [SerializeField]
        private Image _backgroundImage;
        [SerializeField]
        private Image _iconImage;
        [SerializeField]
        private Localize _titleText;
        [SerializeField]
        private Localize _descriptionText;
        [SerializeField]
        private CustomText _lockedText;
        [SerializeField]
        private GameObject _root;

        // PORTED_RVA: 0x52e2b6c
        public StateElementBase EnabledState => _enabledState;

        // PORTED_RVA: 0x52e2b74
        public StateGraphic GrayScaleState => _grayscaleState;

        // PORTED_RVA: 0x52e2b7c
        public Image BackgroundImage => _backgroundImage;

        // PORTED_RVA: 0x52e2b84
        public Image IconImage => _iconImage;

        // PORTED_RVA: 0x52e2b8c
        public GameObject Root => _root;

        // PORTED_RVA: 0x52e2b94
        public Localize TitleText => _titleText;

        // PORTED_RVA: 0x52e2b9c
        public Localize DescriptionText => _descriptionText;

        // PORTED_RVA: 0x52e2ba4
        public CustomText LockedText => _lockedText;

        // PORTED_RVA: 0x52e2bac
        public RoadmapTooltipContainer()
        {
        }
    }
}
