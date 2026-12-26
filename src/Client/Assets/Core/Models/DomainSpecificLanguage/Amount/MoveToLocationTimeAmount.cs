// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.MoveToLocationTimeAmount
using System.Collections.Generic;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public abstract class MoveToLocationTimeAmount : Amount
    {
        private readonly string _location;

        public string Location
        {
            // PORTED_RVA: 0x47db870
            get => _location;
        }

        // PORTED_RVA: 0x47db878
        public MoveToLocationTimeAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _location = descrNode.GetString("location", string.Empty);
        }

        // PORTED_RVA: 0x47db908
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            GlobalMapMovement globalMap = entity.Get<GlobalMapMovement>("global_map");
            GlobalMapDescription description = globalMap.GlobalMapDescription;
            GlobalMapLocationDescription to = description.Locations[_location];
            float speed = GetSpeed(entity, description);
            return globalMap.TimeBetweenLocations(globalMap.GlobalMapLocationDescription, to, speed);
        }

        protected abstract float GetSpeed(IEntity entity, GlobalMapDescription globalMapDescription);
    }
}
