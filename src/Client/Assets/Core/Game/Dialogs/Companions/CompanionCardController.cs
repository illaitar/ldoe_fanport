// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionCardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.Companions;
using Common.ReactCore;
using I2.Loc;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionCardController : IController
    {
        private const string ClickSound = "sounds_interface_main_click";
        private readonly GameManager _manager;
        private readonly CompanionDialogModel _model;
        private readonly string _companionId;
        private readonly CompanionCardContainer _view;
        private CompanionElementalAttack _attack;

        // PORTED_RVA: 0x52ff144
        public CompanionCardController(GameManager manager, CompanionDialogModel model, string companionId, CompanionCardContainer view)
        {
            _manager = manager;
            _model = model;
            _companionId = companionId;
            _view = view;
        }

        // PORTED_RVA: 0x52ff1b8
        public void Activate()
        {
            if (_model.Views.TryGet(_companionId, out CompanionViewDescription view))
            {
                UiToolkitViewUtils.SetText(_view.Name, LocalizationManager.GetTermTranslation(view.Name, true));
                _view.Portrait.style.backgroundImage = new StyleBackground(Background.FromSprite(_manager.LoadManager.GetSprite(view.Portrait)));
            }

            _attack = new CompanionElementalAttack();
            _view.clicked += OnClicked;
            _model.Changed.OnCall += Draw;
            Draw();
        }

        // PORTED_RVA: 0x52ff744
        public void Deactivate()
        {
            _view.clicked -= OnClicked;
            _model.Changed.OnCall -= Draw;
            _view.RemoveFromHierarchy();
        }

        // PORTED_RVA: 0x52ff834
        private void OnClicked()
        {
            if (_model.CompanionId == _companionId)
            {
                return;
            }

            _manager.SoundManager.PlaySound(ClickSound);
            _model.Select(_companionId);
        }

        // PORTED_RVA: 0x52ff48c
        private void Draw()
        {
            CompanionService companions = _model.Companions;
            double stamina = companions.GetStamina(_companionId);
            double maxStamina = companions.GetMaxStamina(_companionId);
            _view.EnableInClassList("merc-card--selected", _model.CompanionId == _companionId);
            _view.EnableInClassList("merc-card--locked", !companions.IsUnlocked(_companionId));
            _view.EnableInClassList("merc-card--upgrade", companions.CanUpgrade(_companionId));
            UiToolkitViewUtils.SetText(_view.Level, CompanionTexts.Level(companions.GetLevel(_companionId)));
            float percent = maxStamina > 0.0 ? Mathf.Clamp01((float)(stamina / maxStamina)) * 100f : 0f;
            _view.EnergyFill.style.width = Length.Percent(percent);
            if (_attack.Refresh(_manager, companions, _companionId))
            {
                _attack.DrawIcon(_view.Buff, _view.BuffIcon);
                _attack.DrawFire(_view.FireBuff);
            }
        }
    }
}
