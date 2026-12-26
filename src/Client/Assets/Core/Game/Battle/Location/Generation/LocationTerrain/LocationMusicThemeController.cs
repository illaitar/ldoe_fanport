// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationMusicThemeController
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public class LocationMusicThemeController : global::Assets.Core.Any.BaseCoreController
    {
        private readonly global::Assets.Core.Models.Entity.EntityContext _context;
        private readonly global::Assets.Core.Game.Battle.Location.Sounds.LocationSoundsController _soundController;
        private readonly global::Assets.Core.Models.Location.LocationViewDescription _locationViewDescription;
        private global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IRequirementObserver _requirementObserver;
        private string _currentTheme;

        // PORTED_RVA: 0x4b62fb8
        public LocationMusicThemeController(global::Assets.Core.Models.Entity.EntityContext context, global::Assets.Core.Game.Battle.Location.Sounds.LocationSoundsController soundController, global::Assets.Core.Models.Location.LocationViewDescription locationViewDescription)
        {
            _context = context;
            _soundController = soundController;
            _locationViewDescription = locationViewDescription;
            _requirementObserver = new EmptyRequirementObserver(_context.Player, new TrueRequirement(Consts.TrueRequirementNode));
        }

        // PORTED_RVA: 0x4b630ec
        protected override void OnActivate()
        {
            ChangeMusicTheme(_locationViewDescription.MusicTheme.GetLabel(_context.Player, _context.Arguments));
            if (_locationViewDescription.MusicTheme is ConditionLabel conditionLabel)
            {
                _requirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(conditionLabel.Requirement.Type, _context.Player, conditionLabel.Requirement);
            }
            _requirementObserver.Attach();
            _requirementObserver.Changed += OnChanged;
        }

        // PORTED_RVA: 0x4b634fc
        private void ChangeMusicTheme(string musicTheme)
        {
            if (_currentTheme != musicTheme)
            {
                _currentTheme = musicTheme;
                _soundController.SetDefaultMusic(_currentTheme);
            }
        }

        // PORTED_RVA: 0x4b6355c
        private void OnChanged(global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IRequirementObserver observer)
        {
            ChangeMusicTheme(_locationViewDescription.MusicTheme.GetLabel(_context.Player, _context.Arguments));
        }

        // PORTED_RVA: 0x4b6364c
        protected override void OnDeactivate()
        {
            _requirementObserver.Changed -= OnChanged;
            _requirementObserver.Detach();
        }
    }
}
