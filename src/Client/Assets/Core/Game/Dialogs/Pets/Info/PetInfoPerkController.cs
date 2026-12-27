// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.Info.PetInfoPerkController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Pets.DogsAbilities;
using Assets.Core.Manager;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Pets.Info
{
    public class PetInfoPerkController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [Space]
        public GameObject RootGo;
        public GameObject ActiveGo;
        public RectTransform Root;

        [Space]
        public Image Icon;
        public Image Background;
        public Image Border;

        private GameManager _manager;
        private PerkViewDescription _view;
        private DogRarityColorsViewDescription _rarityColorSet;

        // PORTED_RVA: 0x4ef21c4
        public void Init(GameManager manager, PerkViewDescription view, DogPerkRarityColorSetViewDescription colorSetView)
        {
            _view = view;
            _manager = manager;
            _rarityColorSet = colorSetView.RarityColorSets[_view.RarityColorSetName];
            Border.SetPreparedColor(_rarityColorSet.Ring);
            Background.SetPreparedColor(_rarityColorSet.Background);
            Icon.sprite = manager.LoadManager.GetSprite(_view.IconName);
            Icon.SetNativeSize();
            if (!RootGo.activeSelf)
            {
                RootGo.SetActive(true);
            }
        }

        // PORTED_RVA: 0x4ef2308
        public void Animate(bool state)
        {
            if (ActiveGo != null && ActiveGo.activeSelf != state)
            {
                ActiveGo.SetActive(state);
            }
        }

        // PORTED_RVA: 0x4ef2398
        public void OnPointerDown(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.ShowColoredTooltip(
                LocalizationManager.GetTermTranslation(_view.Title, true),
                _view.Description.GetLabel(_manager.Player, _manager.EntityContext.Arguments),
                _rarityColorSet.Title);
        }

        // PORTED_RVA: 0x4ef2548
        public void OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4ef2574
        public override void Dispose()
        {
            Animate(false);
            if (RootGo.activeSelf)
            {
                RootGo.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4ef2598
        public PetInfoPerkController()
        {
        }
    }
}
