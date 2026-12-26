// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.BattlePassSelectableRewardsBoxClaimedRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class BattlePassSelectableRewardsBoxClaimedRequirementObserver : RequirementObserver<BattlePassSelectableRewardsBoxClaimedRequirement>
    {
        private const string BattlePassStorageId = "seasons_battle_pass";
        private readonly PlayerStorageModel _storage;

        // PORTED_RVA: 0x4784e58
        public BattlePassSelectableRewardsBoxClaimedRequirementObserver(IEntity entity, BattlePassSelectableRewardsBoxClaimedRequirement requirement) : base(entity, requirement)
        {
            _storage = _entity.Context.Player.PlayerStorages.GetModel(BattlePassStorageId);
        }

        // PORTED_RVA: 0x4784f78
        protected override void OnAttach()
        {
            _storage.StorageChanged += OnStorageChanged;
        }

        // PORTED_RVA: 0x4785008
        protected override void OnDetach()
        {
            _storage.StorageChanged -= OnStorageChanged;
        }

        // PORTED_RVA: 0x4785098
        private void OnStorageChanged()
        {
            UpdateCompletedState();
        }
    }
}
