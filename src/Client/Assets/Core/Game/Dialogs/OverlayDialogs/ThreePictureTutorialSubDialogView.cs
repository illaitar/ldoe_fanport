// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ThreePictureTutorialSubDialogView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialog;
using Assets.Core.Manager;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class ThreePictureTutorialSubDialogView : BaseTutorialSubDialogView
    {
        [Space]
        [SerializeField]
        private Localize _firstText;

        [SerializeField]
        private Image _firstImage;

        [Space]
        [SerializeField]
        private Localize _secondText;

        [SerializeField]
        private Image _secondImage;

        [Space]
        [SerializeField]
        private Localize _thirdText;

        [SerializeField]
        private Image _thirdImage;

        // PORTED_RVA: 0x4f1c700
        public override void UpdatePage(GameManager manager, ITutorialSubDialogPageDescription page)
        {
            base.UpdatePage(manager, page);

            var threePicturePage = (ThreePictureTutorialSubDialogPageDescription)page;
            _firstText.Term = threePicturePage.FirstTerm;
            _firstImage.sprite = manager.LoadManager.GetSprite(threePicturePage.FirstImage);
            _secondText.Term = threePicturePage.SecondTerm;
            _secondImage.sprite = manager.LoadManager.GetSprite(threePicturePage.SecondImage);
            _thirdText.Term = threePicturePage.ThirdTerm;
            _thirdImage.sprite = manager.LoadManager.GetSprite(threePicturePage.ThirdImage);
        }

        // PORTED_RVA: 0x4f1c864
        public ThreePictureTutorialSubDialogView()
        {
        }
    }
}
