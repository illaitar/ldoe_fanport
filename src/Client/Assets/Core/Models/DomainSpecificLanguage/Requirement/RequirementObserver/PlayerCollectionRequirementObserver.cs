// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.PlayerCollectionRequirementObserver
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class PlayerCollectionRequirementObserver : RequirementObserver<PlayerCollectionRequirement>
    {
        private readonly IBuildingCollection _collection;

        // PORTED_RVA: 0x47b9bf4
        public PlayerCollectionRequirementObserver(IEntity entity, PlayerCollectionRequirement requirement)
            : base(entity, requirement)
        {
            _collection = entity.Context.Player.Collections.Get<IBuildingCollection>(_requirement.Collection);
        }

        // PORTED_RVA: 0x47b9d18
        protected override void OnAttach()
        {
            _collection.Changed += OnChanged;
        }

        // PORTED_RVA: 0x47b9e0c
        private void OnChanged(IBuildingCollection collection)
        {
            if (Check())
            {
                CallCompleted();
            }
            else
            {
                CallIncompleted();
            }
        }

        // PORTED_RVA: 0x47b9ea0
        protected override void OnDetach()
        {
            _collection.Changed -= OnChanged;
        }
    }
}
