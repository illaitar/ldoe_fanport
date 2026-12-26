// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.SwampMineOreObjectComponentController
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class SwampMineOreObjectComponentController : LocationObjectModelComponentController<ResourceComponentDescription>
    {
        private readonly SwampRigLyingObjectContainer _container;
        private IResource _resource;

        // PORTED_RVA: 0x4b1e5b8
        public SwampMineOreObjectComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, ResourceComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (SwampRigLyingObjectContainer)_locationObjectContainer;
        }

        // PORTED_RVA: 0x4b1e6b8
        protected override void OnInit()
        {
            _resource = _context.LocationModel.Resources[ComponentDescription.GetResourceId()];
            _resource.AmountChanged += ResourceChanged;
            if (_resource.GetAmount() == 2.0)
            {
                _resource.SetAmount(1.0);
            }
            SetView(_resource.GetAmount());
        }

        // PORTED_RVA: 0x4b1ea0c
        private void ResourceChanged(IResource resource, double oldvalue, double newvalue)
        {
            SetView(newvalue);
        }

        // PORTED_RVA: 0x4b1e994
        private void SetView(double getAmount)
        {
            if (getAmount == 0.0 || getAmount == 4.0)
            {
                _container.HideBox();
            }
            else if (getAmount == 1.0)
            {
                _container.SetMineProgress(0.0);
            }
            else if (getAmount == 3.0)
            {
                _container.SetMineProgress(1.0);
            }
        }

        // PORTED_RVA: 0x4b1ea14
        protected override void OnDispose()
        {
            _resource.AmountChanged -= ResourceChanged;
        }
    }
}
