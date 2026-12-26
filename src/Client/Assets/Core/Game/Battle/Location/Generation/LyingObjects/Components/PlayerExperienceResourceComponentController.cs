// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.PlayerExperienceResourceComponentController
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class PlayerExperienceResourceComponentController : LocationObjectModelComponentController<ResourceComponentDescription>
    {
        private IExperienceResource _resource;
        private readonly ILocationLimitedResourceComponentContainer _container;
        private double _prevRatio;
        private double _ratioMax;

        // PORTED_RVA: 0x4b164fc
        public PlayerExperienceResourceComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, ResourceComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _ratioMax = 4.0;
            _container = container as ILocationLimitedResourceComponentContainer;
        }

        // PORTED_RVA: 0x4b16568
        protected override void OnInit()
        {
            if (_container == null)
            {
                return;
            }
            _resource = _context.Player.Resources.Get<IExperienceResource>(ComponentDescription.GetResourceId());
            if (_resource != null)
            {
                double ratio = CalculateRatioBetweenCurrentAndTopLevels(_resource);
                _prevRatio = ratio;
                _container.InitLocationLimitedResource(ratio, _ratioMax);
                _resource.LevelChanged += OnLevelChanged;
            }
        }

        // PORTED_RVA: 0x4b16ac0
        private void OnLevelChanged(IResource resource, int oldValue, int newValue)
        {
            double ratio = CalculateRatioBetweenCurrentAndTopLevels(_resource);
            _container.UpdateLocationLimitedResource(_prevRatio, ratio, _ratioMax);
            _prevRatio = ratio;
        }

        // PORTED_RVA: 0x4b167c0
        private double CalculateRatioBetweenCurrentAndTopLevels(IExperienceResource resource)
        {
            int curIdx = resource.CurrentLevelIndex;
            int topIdx = resource.Levels.Count - 1;
            int topExp = resource.GetExperienceAmount(topIdx);
            if (curIdx > topIdx)
            {
                return _ratioMax;
            }
            return _ratioMax * resource.Levels[curIdx].ExperienceAmount / topExp;
        }

        // PORTED_RVA: 0x4b16b9c
        protected override void OnDispose()
        {
            if (_resource != null)
            {
                _resource.LevelChanged -= OnLevelChanged;
            }
        }
    }
}
