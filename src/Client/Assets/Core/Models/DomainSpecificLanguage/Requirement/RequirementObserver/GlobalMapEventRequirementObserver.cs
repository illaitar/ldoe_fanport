// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.GlobalMapEventRequirementObserver
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class GlobalMapEventRequirementObserver : RequirementObserver<GlobalMapEventRequirement>
    {
        private double _eventTs;

        // PORTED_RVA: 0x47ae938
        public GlobalMapEventRequirementObserver(IEntity entity, GlobalMapEventRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47ae998
        protected override void OnAttach()
        {
            IGlobalMapEvent globalMapEvent = _entity.Context.Player.GlobalMapMovement.Events[_requirement.Event];
            globalMapEvent.Started += OnEventStarted;
            globalMapEvent.Ended += OnEventEnded;
        }

        // PORTED_RVA: 0x47aec4c
        private void OnEventStarted(IGlobalMapEvent eventModel, GlobalMapLocationDescription mapLocation, double ts)
        {
            if (mapLocation.Id == _requirement.Location)
            {
                CallCompleted();
            }
        }

        // PORTED_RVA: 0x47aecc8
        private void OnEventEnded(IGlobalMapEvent eventModel, GlobalMapLocationDescription mapLocation)
        {
            if (mapLocation.Id == _requirement.Location)
            {
                CallIncompleted();
            }
        }

        // PORTED_RVA: 0x47aed44
        protected override void OnDetach()
        {
            IGlobalMapEvent globalMapEvent = _entity.Context.Player.GlobalMapMovement.Events[_requirement.Event];
            globalMapEvent.Started -= OnEventStarted;
            globalMapEvent.Ended -= OnEventEnded;
        }
    }
}
