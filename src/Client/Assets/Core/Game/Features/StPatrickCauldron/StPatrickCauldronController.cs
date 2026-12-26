// PORTED_CLASS: Assets.Core.Game.Features.StPatrickCauldron.StPatrickCauldronController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Features.StPatrickCauldron
{
    public sealed class StPatrickCauldronController : BaseCoreController
    {
        public enum CauldronStates
        {
            Default = 0,
            Working = 1,
            Loot = 2,
        }

        private readonly LocationModel _location;
        private readonly StPatrickCauldronStructureContainer _container;
        private CauldronStates _currentState;
        private ISoundUnit _sound;

        // PORTED_RVA: 0x485e8cc
        public StPatrickCauldronController(LocationModel location, StPatrickCauldronStructureContainer container)
        {
            _location = location;
            _container = container;
        }

        // PORTED_RVA: 0x485e910
        protected override void OnActivate()
        {
            Attach();
            ApplyState(_currentState);
        }

        // PORTED_RVA: 0x485e92c
        private void Attach()
        {
            _location.Context.ModelView.BuilderModeModelView.OnOpenBuilderMode += OnOpenBuilderMode;
            _location.Context.ModelView.BuilderModeModelView.OnCloseBuilderMode += OnCloseBuilderMode;
        }

        // PORTED_RVA: 0x485ee90
        private void Detach()
        {
            _location.Context.ModelView.BuilderModeModelView.OnOpenBuilderMode -= OnOpenBuilderMode;
            _location.Context.ModelView.BuilderModeModelView.OnCloseBuilderMode -= OnCloseBuilderMode;
        }

        // PORTED_RVA: 0x485ef98
        private void OnOpenBuilderMode()
        {
            SetAllVisuals(false);
        }

        // PORTED_RVA: 0x485f0e0
        private void OnCloseBuilderMode()
        {
            ApplyState(_currentState);
        }

        // PORTED_RVA: 0x485f0e8
        public void SetState(CauldronStates state, bool force = false)
        {
            if (force || _currentState != state)
            {
                _currentState = state;
                ApplyState(state);
            }
        }

        // PORTED_RVA: 0x485ea34
        private void ApplyState(CauldronStates state)
        {
            if (_location.Context.ModelView.BuilderModeModelView.IsBuilderMode)
            {
                return;
            }

            if (_container.ViewState != null)
            {
                _container.ViewState.State = (int)state;
            }

            SetAllVisuals(false);

            if (state == CauldronStates.Loot)
            {
                if (_container.LootVisual != null)
                {
                    _container.LootVisual.SetActive(true);
                }

                _sound?.Stop();
                _sound = GameManager.Instance.SoundManager.PlaySound(_container.OpenDoorSFX, _container.Transform);
                return;
            }

            if (state == CauldronStates.Working)
            {
                if (_container.WorkingVisual != null)
                {
                    _container.WorkingVisual.SetActive(true);
                }

                GameManager.Instance.SoundManager.PlaySound(_container.StartSFX, _container.Transform);
                _sound?.Stop();
                _sound = GameManager.Instance.SoundManager.PlaySound(_container.MixingSFX, _container.Transform, 1f);
                return;
            }

            if (_container.DefaultVisual != null)
            {
                _container.DefaultVisual.SetActive(true);
            }

            if (_sound != null)
            {
                _sound.Stop();
                _sound = GameManager.Instance.SoundManager.PlaySound(_container.CloseDoorSFX, _container.Transform);
            }
        }

        // PORTED_RVA: 0x485efa0
        private void SetAllVisuals(bool enabled)
        {
            if (_container.DefaultVisual != null)
            {
                _container.DefaultVisual.SetActive(enabled);
            }

            if (_container.WorkingVisual != null)
            {
                _container.WorkingVisual.SetActive(enabled);
            }

            if (_container.LootVisual != null)
            {
                _container.LootVisual.SetActive(enabled);
            }
        }

        // PORTED_RVA: 0x485f104
        protected override void OnDeactivate()
        {
            Detach();
            _sound?.Stop();
        }
    }
}
