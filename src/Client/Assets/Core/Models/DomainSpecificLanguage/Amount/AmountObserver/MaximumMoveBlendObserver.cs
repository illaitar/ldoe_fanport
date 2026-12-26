// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.MaximumMoveBlendObserver
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.Transport;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public sealed class MaximumMoveBlendObserver : AmountObserver<MaximumMoveBlendAmount>
    {
        private readonly List<IResource> _stats = new List<IResource>();
        private readonly List<IState> _states = new List<IState>();
        private bool _isAttached;

        // PORTED_RVA: 0x47f3c90
        public MaximumMoveBlendObserver(IEntity entity, MaximumMoveBlendAmount amount)
            : base(entity, amount)
        {
            IResourceCollection stats = entity.Get<IResourceCollection>("stats");
            foreach (string stat in amount.Stats)
            {
                _stats.Add(stats[stat]);
            }
            States.States states = entity.Get<States.States>("states");
            foreach (string state in amount.States)
            {
                _states.Add(states[state]);
            }
        }

        // PORTED_RVA: 0x47f4244
        public override void Attach()
        {
            if (_isAttached)
            {
                return;
            }
            _isAttached = true;
            foreach (IState state in _states)
            {
                state.Changed += OnStateActivationChanged;
            }
            foreach (IResource stat in _stats)
            {
                stat.AmountChanged += OnStatChanged;
            }
            if (_entity is CharacterModel characterModel && characterModel.SurfaceModifiersApplicator != null)
            {
                characterModel.SurfaceModifiersApplicator.SurfaceChanged += OnModifiersSurfaceChanged;
            }
        }

        // PORTED_RVA: 0x47f4694
        private void OnStatChanged(IResource resource, double oldValue, double newValue)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x47f46dc
        private void OnStateActivationChanged(IState state)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x47f4724
        private void OnModifiersSurfaceChanged(SurfaceDescription surface)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x47f476c
        public override void Detach()
        {
            if (!_isAttached)
            {
                return;
            }
            _isAttached = false;
            foreach (IState state in _states)
            {
                state.Changed -= OnStateActivationChanged;
            }
            foreach (IResource stat in _stats)
            {
                stat.AmountChanged -= OnStatChanged;
            }
            if (_entity is CharacterModel characterModel && characterModel.SurfaceModifiersApplicator != null)
            {
                characterModel.SurfaceModifiersApplicator.SurfaceChanged -= OnModifiersSurfaceChanged;
            }
        }
    }
}
