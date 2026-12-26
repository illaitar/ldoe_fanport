// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.BunkerComputerLocationAction
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.CodeLocations;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class BunkerComputerLocationAction : LocationActionBase<BunkerComputerLocationActionDescription>
    {
        private BattleContext _battleContext;
        private ILocationObject _target;
        private CharacterModel _character;

        // PORTED_RVA: 0x45298b8
        public BunkerComputerLocationAction(
            BunkerComputerLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _battleContext = context;
            _target = target;
            _character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x45299a0
        protected override void OnInit()
        {
            Dictionary<string, object> data = new Dictionary<string, object>
            {
                { "code_location", _target.GetProperty<CodeLocation>("code_location") }
            };
            _battleContext.ManagerModelView.DialogsModel.ShowDialogAsync(new DialogParams("terminal", data));

            IActionDescription action = _battleContext.References.Actions["bunker_terminal_touch"];
            if (action.Requirement.Check(_battleContext.Player))
            {
                action.Make(_battleContext.Player);
                GameManager.Instance.AnalyticsManager.BunkerTouchTerminal();
            }

            Vector3 direction = (_target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector());
            _character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x452a05c
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x452a0a4
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x452a0a8
        protected override void Disposed()
        {
        }
    }
}
