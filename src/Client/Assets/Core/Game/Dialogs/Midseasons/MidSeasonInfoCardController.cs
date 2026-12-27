// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.MidSeasonInfoCardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Midseasons
{
    public class MidSeasonInfoCardController : ControllerBase
    {
        private GameManager _manager;
        private MidSeasonInfoCardViewDescription _description;
        [SerializeField]
        protected MidSeasonInfoCardContainer _container;

        // PORTED_RVA: 0x4fbdab4
        public void Init(GameManager manager, MidSeasonInfoCardViewDescription description)
        {
            _manager = manager;
            _description = description;
        }

        // PORTED_RVA: 0x4fbdae4
        public void Show()
        {
            _container.Image.sprite = _manager.LoadManager.GetSprite(_description.ImageId);
            _container.DescriptionText.text = LocalizationManager.GetTermTranslation(_description.DescriptionId);
        }

        // PORTED_RVA: 0x4fbdbd0
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4fbdbd4
        public MidSeasonInfoCardController()
        {
        }
    }
}
