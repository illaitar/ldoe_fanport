// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.ActionRunnerComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class ActionRunnerComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.ActionRunnerComponentDescription>, global::Assets.Core.Models.Users.ObjectComponents.IActionRunnerComponentController
    {
        // PORTED_RVA: 0x4b04e44
        public ActionRunnerComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.ActionRunnerComponentDescription description)
            : base(context, container, locationObject, description)
        {
        }

        // PORTED_RVA: 0x4b04ebc
        protected override void OnInit()
        {
            _locationObject.SetProperty(ComponentDescription.RegisterKey, new global::Assets.Core.Models.Property.NonSerializableProperty<global::Assets.Core.Models.Users.ObjectComponents.IActionRunnerComponentController>(this));
        }

        // PORTED_RVA: 0x4b04f6c
        public void Run(global::Assets.Core.Models.Users.LocationObject.ILocationObject owner = default)
        {
            if (owner == null)
            {
                owner = _context.Player.Character;
            }
            foreach (string actionId in ComponentDescription.ActionIds)
            {
                if (_context.References.LocationActions.TryGetValue(actionId, out global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.LocationActionDescriptionBase description))
                {
                    global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.ILocationAction action = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.ILocationAction>(
                        description.Type,
                        description,
                        _context,
                        owner,
                        _locationObject);
                    _context.LocationModel.Actions.AddAction(action);
                }
            }
        }

        // PORTED_RVA: 0x4b05360
        protected override void OnDispose()
        {
        }
    }
}
