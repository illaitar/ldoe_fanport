// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.SyncBuffRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using LdoeClient.Models;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class SyncBuffRequirementObserver : RequirementObserver<SyncBuffRequirement>
    {
        private CharacterBuffsModel _buffsModel;

        // PORTED_RVA: 0x47c27c4
        public SyncBuffRequirementObserver(IEntity entity, SyncBuffRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47c2824
        protected override void OnAttach()
        {
            _buffsModel = ((Player)_entity).Context.SyncModels.UserModel.BuffsModel;
            _buffsModel.Updated += OnBuffsUpdated;
        }

        // PORTED_RVA: 0x47c2a0c
        private void OnBuffsUpdated()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47c2a54
        protected override void OnDetach()
        {
            if (_buffsModel != null)
            {
                _buffsModel.Updated -= OnBuffsUpdated;
            }
        }
    }
}
