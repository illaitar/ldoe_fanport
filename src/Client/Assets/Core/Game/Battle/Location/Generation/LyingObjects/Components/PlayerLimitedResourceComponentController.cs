// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.PlayerLimitedResourceComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class PlayerLimitedResourceComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.ResourceComponentDescription>
    {
        private global::Assets.Core.Models.Resources.LimitedResource _resource;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILimitedResourceComponentController _container;

        // PORTED_RVA: 0x4b170e0
        public PlayerLimitedResourceComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.ResourceComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILimitedResourceComponentController)container;
        }

        // PORTED_RVA: 0x4b171c0
        protected override void OnInit()
        {
            _resource = _context.Player.Resources.Get<global::Assets.Core.Models.Resources.LimitedResource>(ComponentDescription.GetResourceId());
            _resource.AmountChanged += OnChange;
            _container.InitResource(_resource.Id, _resource.Maximum, _resource.GetAmount());
        }

        // PORTED_RVA: 0x4b173f4
        private void OnChange(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            _container.UpdateResource(resource.Id, _resource.Maximum, oldValue, newValue);
        }

        // PORTED_RVA: 0x4b17550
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
