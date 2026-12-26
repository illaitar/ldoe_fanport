// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PlaceItemLocationAction
using Assets.Core.Models.Actions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Client.Models.References;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PlaceItemLocationAction : DelayLocationAction<DelayLocationActionDescription>
    {
        private readonly Player _player;
        private readonly LocationModel _location;
        private readonly PlaceItemLocationActionDescription _description;
        private readonly IActionDescription _completeActionDescription;

        // PORTED_RVA: 0x4586a90
        public PlaceItemLocationAction(PlaceItemLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _player = context.Player;
            _location = context.LocationModel;
            _description = description;
            _completeActionDescription = References.Instance.Actions[_description.CompleteAction];
        }

        // PORTED_RVA: 0x4586bbc
        protected override void OnStart()
        {
            _character.States.Deactivate("player_stealth");
            base.OnStart();
        }

        // PORTED_RVA: 0x4586cb8
        protected override void Completed()
        {
            base.Completed();
            Vector3 position = _character.Position + Quaternion.Euler(_character.Rotation) * _description.PlaceOffset;
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("player", _player);
            arguments.AddEntity("location", _location);
            arguments.AddEntity("character", _character);
            arguments.AddDouble("x", position.x);
            arguments.AddDouble("y", position.y);
            arguments.AddDouble("z", position.z);
            if (_completeActionDescription.Check(_player, arguments))
            {
                _completeActionDescription.Make(_player, arguments);
            }
        }
    }
}
