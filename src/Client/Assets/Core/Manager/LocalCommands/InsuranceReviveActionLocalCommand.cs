// PORTED_CLASS: Assets.Core.Manager.LocalCommands.InsuranceReviveActionLocalCommand
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Manager.LocalCommands
{
    public class InsuranceReviveActionLocalCommand : ActionLocalCommand
    {
        private readonly string _locationId;
        private readonly string _corpseUId;

        // PORTED_RVA: 0x585c7b8
        public override string Type => "insurance_revive_local_command";

        // PORTED_RVA: 0x585c7f8
        public InsuranceReviveActionLocalCommand(GameManager manager, IDictionary<string, object> initNode) : base(manager, initNode)
        {
            _locationId = initNode.GetString("location", "");
            _corpseUId = initNode.GetString("corpse_uid", "");
        }

        // PORTED_RVA: 0x585c8cc
        public InsuranceReviveActionLocalCommand(IEntity entity, string actionDescriptionId, string locationId) : base(entity, actionDescriptionId)
        {
            _locationId = locationId;
            _corpseUId = entity.Context.Player.Stash.GetCorpses(locationId).FirstOrDefault()?.UId ?? string.Empty;
        }

        // PORTED_RVA: 0x585ca18
        protected override bool CanExecute()
        {
            if (string.IsNullOrEmpty(_corpseUId))
            {
                return false;
            }
            Player player = Entity.Context.Player;
            if (!player.Character.IsDead)
            {
                return false;
            }
            LocationModel location = Entity.Context.Location;
            if (location == null || location.Id != _locationId)
            {
                return false;
            }
            return player.Stash.GetCorpses(_locationId).Any(corpse => corpse.UId == _corpseUId);
        }

        // PORTED_RVA: 0x585cc1c
        protected override (IEntity, IArguments) GetParamsForActionReward()
        {
            Arguments arguments = new Arguments();
            if (Entity.Context.GlobalMap.TryGetLocation(_locationId, out LocationModel locationModel))
            {
                arguments.AddObject("location", locationModel);
            }
            return (Entity, arguments);
        }

        // PORTED_RVA: 0x585cd74
        protected override void OnSerialize(ISerializeWriter writer)
        {
            base.OnSerialize(writer);
            writer.NextValue();
            writer.WriteKeyValue("location", _locationId);
            writer.NextValue();
            writer.WriteKeyValue("corpse_uid", _corpseUId);
        }
    }
}
