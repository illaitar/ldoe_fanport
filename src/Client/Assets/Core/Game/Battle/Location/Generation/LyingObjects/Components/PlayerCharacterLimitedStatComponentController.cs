// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.PlayerCharacterLimitedStatComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class PlayerCharacterLimitedStatComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.ResourceComponentDescription>
    {
        private global::Assets.Core.Models.Resources.LimitedResource _resource;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationLimitedResourceComponentContainer _container;

        // PORTED_RVA: 0x4b15840
        public PlayerCharacterLimitedStatComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.ResourceComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationLimitedResourceComponentContainer)container;
        }

        // PORTED_RVA: 0x4b15920
        protected override void OnInit()
        {
            _resource = _context.Player.Character.Stats.Get<global::Assets.Core.Models.Resources.LimitedResource>(ComponentDescription.GetResourceId());
            _resource.AmountChanged += OnChange;
            _container.InitLocationLimitedResource(_resource.GetAmount(), _resource.Maximum);
        }

        // PORTED_RVA: 0x4b15b48
        private void OnChange(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            _container.UpdateLocationLimitedResource(oldValue, newValue, _resource.Maximum);
        }

        // PORTED_RVA: 0x4b15c24
        protected override void OnDispose()
        {
            if (_resource != null)
            {
                _resource.AmountChanged -= OnChange;
            }
            _resource = null;
        }
    }
}
