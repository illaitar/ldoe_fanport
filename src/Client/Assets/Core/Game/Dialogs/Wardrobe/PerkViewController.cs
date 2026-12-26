// PORTED_CLASS: Assets.Core.Game.Dialogs.Wardrobe.PerkViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats;
using Assets.Core.Manager;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Wardrobe
{
    public class PerkViewController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly PerkViewContainer _container;
        private PerkDescription _description;

        // PORTED_RVA: 0x4f081c0
        public PerkViewController(GameManager manager, PerkViewContainer container)
        {
            _manager = manager;
            _container = container;
        }

        // PORTED_RVA: 0x4f08204
        public void Draw(PerkDescription description)
        {
            if (description == null)
            {
                _container.SetActive(false);
                return;
            }

            _description = description;
            _container.SetActive(true);
            _container.SetLabel(LocalizationManager.GetTermTranslation(description.TitleTerm));
            _container.SetDescription(LocalizationManager.GetTermTranslation(description.DescriptionTerm));
            _container.SetIcon(_manager.LoadManager.GetSprite(description.IconPath));
            _container.SetLockState(description.AccessRequirement.Check(_manager.Player, _manager.EntityContext.Arguments));
        }

        // PORTED_RVA: 0x4f0844c
        private void OnPointerDowned()
        {
            if (_description == null)
            {
                return;
            }

            RectTransform rectTransform = _container.Icon.rectTransform;
            _manager.ModelView.TooltipModelView.ShowTooltip(
                _description.TitleTerm,
                _description.DescriptionTerm,
                rectTransform.position,
                Vector3.up * (rectTransform.rect.height * 0.5f) - Vector3.forward * 300f);
        }

        // PORTED_RVA: 0x4f08620
        private void OnPointerUpped()
        {
            if (_description != null)
            {
                _manager.ModelView.TooltipModelView.HideTooltip();
            }
        }

        // PORTED_RVA: 0x4f0865c
        protected override void OnActivate()
        {
            _container.PointerUpped += OnPointerUpped;
            _container.PointerDowned += OnPointerDowned;
        }

        // PORTED_RVA: 0x4f0872c
        protected override void OnDeactivate()
        {
            _container.PointerUpped -= OnPointerUpped;
            _container.PointerDowned -= OnPointerDowned;
        }
    }
}
