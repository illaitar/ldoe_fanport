// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.BuildingHealthSpeechComponentController
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public sealed class BuildingHealthSpeechComponentController : ObjectComponentControllerBase<BuildingHealthSpeechComponentDescription, ILocationObject>
    {
        private IBuilding _building;
        private int _lastHealth;

        // PORTED_RVA: 0x4b064f8
        public BuildingHealthSpeechComponentController(BattleContext context, ILocationObjectContainer container, ILocationObject locationObject, BuildingHealthSpeechComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
        }

        // PORTED_RVA: 0x4b06500
        protected override void OnInit()
        {
            if (_locationObject is IBuilding building)
            {
                _building = building;
                _lastHealth = building.GetHealth(_context.LocationModel);
                _building.HealthChanged += OnHealthChanged;
            }
        }

        // PORTED_RVA: 0x4b066b0
        protected override void OnDispose()
        {
            if (_building != null)
            {
                _building.HealthChanged -= OnHealthChanged;
                _building = null;
            }
        }

        // PORTED_RVA: 0x4b067c4
        private void OnHealthChanged(IBuilding building)
        {
            int health = building.GetHealth(_context.LocationModel);
            if (_lastHealth > health && IsThresholdCrossed(_lastHealth, health))
            {
                ShowSpeech();
            }
            _lastHealth = health;
        }

        // PORTED_RVA: 0x4b068bc
        private bool IsThresholdCrossed(int oldHealth, int newHealth)
        {
            int maxHealth = _building.GetMaxHealth(_context.LocationModel);
            int step = ComponentDescription.Step;
            int oldThreshold = (int)((float)oldHealth / maxHealth * 100f) / step;
            int newThreshold = (int)((float)newHealth / maxHealth * 100f) / step;
            return oldThreshold != newThreshold;
        }

        // PORTED_RVA: 0x4b069f0
        private void ShowSpeech()
        {
            if (!string.IsNullOrEmpty(ComponentDescription.Speech))
            {
                if (_context.ManagerModelView.ViewContext.SceneController is BattleController battleController)
                {
                    if (battleController.Characters.TryGetValue(battleController.Character, out var characterController))
                    {
                        battleController.BattleUiController.Speech(
                            characterController.CachedTransform,
                            NotifyHudType.Neutral,
                            NotifyHudPriority.Great,
                            ComponentDescription.Speech,
                            ComponentDescription.Duration);
                    }
                }
            }
        }
    }
}
