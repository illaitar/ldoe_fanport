// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.RequirementElseBehaviour
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class RequirementElseBehaviour : Behaviour<RequirementElseBehaviourDescription>
    {
        private readonly ITargetSelector _requirementTarget;
        private readonly IBehaviour _regular;
        private readonly IBehaviour _critical;

        // PORTED_RVA: 0x467b0d4
        public override bool RunOnPlayerDeath
        {
            get { return _regular.RunOnPlayerDeath || _critical.RunOnPlayerDeath; }
        }

        // PORTED_RVA: 0x467ae08
        public RequirementElseBehaviour(RequirementElseBehaviourDescription description)
            : base(description)
        {
            _requirementTarget = FactoryManager.Factory.Build<ITargetSelector>(Description.RequirementTarget.Type, Description.RequirementTarget);
            _regular = Description.Regular.GetBehaviour();
            _critical = Description.Critical.GetBehaviour();
        }

        // PORTED_RVA: 0x467b1f0
        public override void Update(double dt, Player player, LocationModel location, CharacterModel character, BattleContext battleContext)
        {
            _requirementTarget.Update(dt, player, location, character);
            if (_requirementTarget.Target == null)
            {
                return;
            }

            IBehaviour behaviour = Description.Requirement.Check(_requirementTarget.Target)
                ? _critical
                : _regular;

            if (player.IsAlive() || behaviour.RunOnPlayerDeath)
            {
                behaviour.Update(dt, player, location, character, battleContext);
            }
        }

        // PORTED_RVA: 0x467b564
        public override void Skip()
        {
            _critical.Skip();
            _regular.Skip();
        }

        // PORTED_RVA: 0x467b66c
        public override void UnSkip()
        {
            _critical.UnSkip();
            _regular.UnSkip();
        }

        // PORTED_RVA: 0x467b774
        public override void Reset()
        {
            _critical.Reset();
            _regular.Reset();
        }
    }
}
