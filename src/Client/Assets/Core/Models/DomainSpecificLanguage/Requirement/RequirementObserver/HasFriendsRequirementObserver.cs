// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.HasFriendsRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using LdoeClient.Models.Friends;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class HasFriendsRequirementObserver : RequirementObserver<HasFriendsRequirement>
    {
        private IFriendsModel _friendsModel;

        // PORTED_RVA: 0x47afe30
        public HasFriendsRequirementObserver(IEntity entity, HasFriendsRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47afe90
        protected override void OnAttach()
        {
            _friendsModel = ((Player)_entity).Context.SyncModels.FriendsModel;
            _friendsModel.Added += OnFriendsChanged;
            _friendsModel.Removed += OnFriendsChanged;
        }

        // PORTED_RVA: 0x47b00f0
        private void OnFriendsChanged(IFriendModel friend)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47b0138
        protected override void OnDetach()
        {
            if (_friendsModel != null)
            {
                _friendsModel.Added -= OnFriendsChanged;
                _friendsModel.Removed -= OnFriendsChanged;
            }
        }
    }
}
