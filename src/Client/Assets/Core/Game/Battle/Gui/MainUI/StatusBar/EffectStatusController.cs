// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.StatusBar.EffectStatusController
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Effect;
using Assets.Core.Models.Effects;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.StatusBar
{
    public class EffectStatusController : MonoBehaviour
    {
        [SerializeField]
        private StatusItemContainer Container;

        [SerializeField]
        private string EffectTag;

        private GameManager _manager;
        private Effects _effects;
        private ITimeEffect _effect;
        private double _effectProgress;

        // PORTED_RVA: 0x4ccb82c
        public void Init(GameManager manager)
        {
            _manager = manager;
            _effects = _manager.Player.Character.Effects;
            _effect = _effects.EffectsData.FirstOrDefault(effect => effect is ITimeEffect && effect.Description.Tags.Contains(EffectTag)) as ITimeEffect;
            if (_effect != null)
            {
                _effectProgress = _effect.Progress;
                Container.DrawProgressImmediate(GetNormalizedEffectProgress(_effectProgress));
                Container.Root.SetSafeActive(true);
                Container.ResetAnimations();
            }

            _effects.OnAdded += OnEffectsAdded;
            _effects.OnRemoved += OnEffectsRemoved;
            _effects.OnEffectReset += OnEffectReset;
        }

        // PORTED_RVA: 0x4ccbd0c
        public void Dispose()
        {
            _effects.OnAdded -= OnEffectsAdded;
            _effects.OnRemoved -= OnEffectsRemoved;
            _effects.OnEffectReset -= OnEffectReset;
            _effects = null;
        }

        // PORTED_RVA: 0x4ccbe48
        private void OnEffectReset(IEffect effect)
        {
            if (_effect == effect)
            {
                _effectProgress = 0;
            }
        }

        // PORTED_RVA: 0x4ccbe60
        private void OnEffectsRemoved(IEffect effect)
        {
            if (_effect != effect)
            {
                return;
            }

            _effect = null;
            if (Container.Root.activeSelf)
            {
                Container.Root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4ccbea8
        private void OnEffectsAdded(IEffect effect)
        {
            if (!(effect is ITimeEffect timeEffect) || !effect.Description.Tags.Contains(EffectTag))
            {
                return;
            }

            _effect = timeEffect;
            _effectProgress = 0;
            Container.DrawProgressImmediate(GetNormalizedEffectProgress(0));
            Container.Root.SetSafeActive(true);
            Container.ResetAnimations();
        }

        // PORTED_RVA: 0x4ccc088
        public void UpdateStatus(double deltaTime)
        {
            if (_effect == null)
            {
                return;
            }

            _effectProgress += deltaTime;
            Container.DrawProgress(GetNormalizedEffectProgress(_effectProgress));
        }

        // PORTED_RVA: 0x4ccbb38
        private float GetNormalizedEffectProgress(double effectProgress)
        {
            if (_effect.Duration == 0f)
            {
                return 1f;
            }

            return (float)(_effect.Duration - effectProgress) / _effect.Duration;
        }

        // PORTED_RVA: 0x4ccc1ec
        public EffectStatusController()
        {
        }
    }
}
