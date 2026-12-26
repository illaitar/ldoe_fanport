// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.HasClanRequirementObserver
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class HasClanRequirementObserver : RequirementObserver<HasClanRequirement>
    {
        // PORTED_RVA: 0x47af4e8
        public HasClanRequirementObserver(IEntity entity, HasClanRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47af548
        protected override void OnAttach()
        {
            _entity.Context.SyncContext.SyncGameManager.Models.UserModel.ClanJoined += ClanChanged;
            _entity.Context.SyncContext.SyncGameManager.Models.UserModel.ClanLeft += ClanChanged;
        }

        // PORTED_RVA: 0x47af970
        private void ClanChanged()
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

        // PORTED_RVA: 0x47afa04
        protected override void OnDetach()
        {
            _entity.Context.SyncContext.SyncGameManager.Models.UserModel.ClanJoined -= ClanChanged;
            _entity.Context.SyncContext.SyncGameManager.Models.UserModel.ClanLeft -= ClanChanged;
        }
    }
}
