// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.PlayerResourceComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class PlayerResourceComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.ResourceComponentDescription>
    {
        private global::Assets.Core.Models.Resources.IResource _resource;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IResourceComponentController _container;

        // PORTED_RVA: 0x4b17604
        public PlayerResourceComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.ResourceComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IResourceComponentController)container;
        }

        // PORTED_RVA: 0x4b176e4
        protected override void OnInit()
        {
            _resource = _context.Player.Resources[ComponentDescription.GetResourceId()];
            _resource.AmountChanged += OnChange;
            _container.InitResource(_resource.Id, _resource.GetAmount());
        }

        // PORTED_RVA: 0x4b179e0
        private void OnChange(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            _container.UpdateResource(resource.Id, oldValue, newValue);
        }

        // PORTED_RVA: 0x4b17b18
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
