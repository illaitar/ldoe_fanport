// PORTED_CLASS: Assets.Core.Manager.LocalCommands.LocationActionAdsLocalCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Manager.LocalCommands
{
    public class LocationActionAdsLocalCommand : ActionLocalCommand
    {
        private readonly string _locationId;

        // PORTED_RVA: 0x585d2a0
        public override string Type => "location_action_ads_command";

        // PORTED_RVA: 0x585d2e0
        public override bool ExecuteOnSceneRestart => true;

        // PORTED_RVA: 0x585d2e8
        public LocationActionAdsLocalCommand(GameManager manager, IDictionary<string, object> initNode) : base(manager, initNode)
        {
            _locationId = initNode.GetString("location", "");
        }

        // PORTED_RVA: 0x585d384
        public LocationActionAdsLocalCommand(IEntity entity, string actionDescriptionId, string locationId) : base(entity, actionDescriptionId)
        {
            _locationId = locationId;
        }

        // PORTED_RVA: 0x585d3c4
        protected override (IEntity, IArguments) GetParamsForActionReward()
        {
            Arguments arguments = new Arguments();
            if (Entity.Context.GlobalMap.TryGetLocation(_locationId, out LocationModel locationModel))
            {
                arguments.AddEntity("location", locationModel);
            }
            return (Entity, arguments);
        }

        // PORTED_RVA: 0x585d51c
        protected override void OnSerialize(ISerializeWriter writer)
        {
            base.OnSerialize(writer);
            writer.NextValue();
            writer.WriteKeyValue("location", _locationId);
        }
    }
}
