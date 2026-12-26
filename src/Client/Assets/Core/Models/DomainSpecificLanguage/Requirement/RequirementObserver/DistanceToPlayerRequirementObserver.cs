// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.DistanceToPlayerRequirementObserver
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class DistanceToPlayerRequirementObserver : RequirementObserver<DistanceToPlayerRequirement>
    {
        private readonly CharacterModel _owner;

        // PORTED_RVA: 0x478c2f4
        public DistanceToPlayerRequirementObserver(IEntity entity, DistanceToPlayerRequirement requirement)
            : base(entity, requirement)
        {
            _owner = entity as CharacterModel;
        }

        // PORTED_RVA: 0x478c3a0
        protected override void OnAttach()
        {
            if (_owner != null)
            {
                _owner.OnChangePosition += OnPositionChanged;
            }
            _entity.Context.Player.Character.OnChangePosition += OnPositionChanged;
        }

        // PORTED_RVA: 0x478c4e8
        private void OnPositionChanged(Vector3 arg1, Vector3 arg2, bool arg3, bool arg4)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x478c530
        protected override void OnDetach()
        {
            if (_owner != null)
            {
                _owner.OnChangePosition -= OnPositionChanged;
            }
            _entity.Context.Player.Character.OnChangePosition -= OnPositionChanged;
        }
    }
}
