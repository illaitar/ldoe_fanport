// PORTED_CLASS: Assets.Core.Any.BattlerHud.UiEffectsHudBattlerController
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Effect;
using Assets.Core.Models.Effect.Views.ViewDescriptions;
using Assets.Core.Models.Effects;
using Assets.Core.Models.Resources;
using UnityEngine;

namespace Assets.Core.Any.BattlerHud
{
    public class UiEffectsHudBattlerController : UiHudBattlerController
    {
        [SerializeField]
        private List<UiEffectItem> _uiEffectItems;

        private UIHudItemDescription _description;
        private GameManager _manager;
        private CharacterModel _characterModel;
        private IResource _healthResource;
        private BoolFlag _showBoolFlag;

        // PORTED_RVA: 0x5349030
        public void Init(UIHudItemDescription description, GameManager manager, CharacterModel characterModel)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _description = description;
            _manager = manager;
            _characterModel = characterModel;
            _healthResource = _characterModel.Stats.Get<LimitedResource>("health");
            _showBoolFlag = _manager.Player.BoolFlags[_description.BoolFlagId];
            SetVisibleState(_showBoolFlag.IsActive);
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x534a174
        private void Attach()
        {
            _characterModel.Effects.Changed += OnCharacterEffectsChanged;
            _healthResource.AmountChanged += OnHealthChanged;
            _showBoolFlag.Changed += OnBoolFlagChanged;
        }

        // PORTED_RVA: 0x534a324
        private void Detach()
        {
            _characterModel.Effects.Changed -= OnCharacterEffectsChanged;
            _healthResource.AmountChanged -= OnHealthChanged;
            _showBoolFlag.Changed -= OnBoolFlagChanged;
        }

        // PORTED_RVA: 0x534a4d8
        private void OnBoolFlagChanged()
        {
            if (_showBoolFlag.IsActive)
            {
                AnimateShow(_description.ShowSettings.Item1, _description.ShowSettings.Item2);
            }
            else
            {
                AnimateHide(_description.HideSettings.Item1, _description.HideSettings.Item2);
            }
        }

        // PORTED_RVA: 0x534a534
        private void OnCharacterEffectsChanged(IEffects effects)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x5349aec
        private void UpdateView()
        {
            int index = 0;
            foreach (IEffect effect in _characterModel.Effects)
            {
                if (index >= _uiEffectItems.Count)
                {
                    break;
                }

                if (_manager.References.EffectViews.TryGetValue(effect.Description.Id, out IEffectViewDescription viewDescription)
                    && viewDescription.UiDescription.ShowRequirement.Check(_characterModel, _manager.EntityContext.Arguments))
                {
                    _uiEffectItems[index].Show(_manager.Player, viewDescription.UiDescription);
                    index++;
                }
            }

            for (; index < _uiEffectItems.Count; index++)
            {
                _uiEffectItems[index].Hide();
            }
        }

        // PORTED_RVA: 0x534a538
        private void OnHealthChanged(IResource resource, double oldValue, double newValue)
        {
            if (newValue <= 0.0)
            {
                foreach (UiEffectItem item in _uiEffectItems)
                {
                    item.Hide();
                }

                Detach();
            }
        }

        // PORTED_RVA: 0x534a694
        private void InnerDispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x534a698
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            InnerDispose();
        }

        // PORTED_RVA: 0x534a6c0
        public UiEffectsHudBattlerController()
        {
        }
    }
}
