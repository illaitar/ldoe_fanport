// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.LocationTriggerController
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public abstract class LocationTriggerController : ControllerBase
    {
        protected GameManager Manager;
        private IRequirement _requirement;
        private IRequirement _playerRequirement;
        private ILocationObject _locationObject;
        protected int Coords;

        // PORTED_RVA: 0x4ac2414
        public string Trigger { get; private set; }

        // PORTED_RVA: 0x4ac2424
        public string RequirementId { get; private set; }

        // PORTED_RVA: 0x4ac2434
        public string PlayerRequirementId { get; private set; }

        // PORTED_RVA: 0x4ac2444
        public LocationModel Location { get; private set; }

        // PORTED_RVA: 0x4ac2454
        public virtual ILocationObject LocationObject => _locationObject;

        // PORTED_RVA: 0x4ac245c
        public IRequirement Requirement => _requirement;

        // PORTED_RVA: 0x4ac2464
        public IRequirement PlayerRequirement => _playerRequirement;

        // PORTED_RVA: 0x4abf0fc
        public virtual void Init(GameManager manager, BattleController battleController, LocationModel location, string triggerId, string requirementId, string playerRequirementId, int coords)
        {
            Manager = manager;
            Location = location;
            _locationObject = new SimpleLocationObject("location_trigger");
            Trigger = triggerId;
            RequirementId = requirementId;
            PlayerRequirementId = playerRequirementId;
            Coords = coords;
            if (!string.IsNullOrEmpty(RequirementId))
            {
                _requirement = Manager.References.Requirements[RequirementId].Requirement;
            }
            if (!string.IsNullOrEmpty(PlayerRequirementId))
            {
                _playerRequirement = Manager.References.Requirements[PlayerRequirementId].Requirement;
            }
        }

        public abstract bool CheckUse(CharacterModel model = default);

        // PORTED_RVA: 0x4abf648
        protected LocationTriggerController()
        {
        }
    }
}
