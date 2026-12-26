// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial.TutorialProgressCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial
{
    public class TutorialProgressCharacterExtension : global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CharacterExtensionBase<global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription>
    {
        private readonly global::Assets.Core.Models.Resources.IResource _tutorialResource;
        private bool _tutorialActive;
        private int _currentStep;
        private readonly global::Assets.Core.Models.Resources.IExperienceResource _experienceResource;
        private bool _inited;
        private double _currentExpirience;
        private global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial.TutorialDescription _tutorialDescription;
        private global::Assets.Core.Models.BoolFlags.BoolFlag _playerBoolFlag;

        // PORTED_RVA: 0x4bdab18
        public TutorialProgressCharacterExtension(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription description)
            : base(manager, battleController, controller, description)
        {
            _tutorialDescription = _manager.References.TutorialDescription;
            _tutorialResource = _manager.Player.Resources[_tutorialDescription.ResourceId];
            _playerBoolFlag = _manager.Player.BoolFlags[_tutorialDescription.ForestExperienceFlag];
            _experienceResource = _manager.Player.Resources.Get<global::Assets.Core.Models.Resources.IExperienceResource>("experience");
        }

        // PORTED_RVA: 0x4bdad8c
        protected override void OnActivate()
        {
            UpdateTutorialActive();
            if (!_tutorialActive)
            {
                return;
            }

            if (_controller.Model.Stats["health"].GetAmount() <= 0.0)
            {
                return;
            }

            _inited = true;
            AttachModelEvent();
        }

        // PORTED_RVA: 0x4bdb1c0
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4bdb034
        private void AttachModelEvent()
        {
            _tutorialResource.AmountChanged += OnTutorialChanged;
            _experienceResource.AmountChanged += OnExperienceChanged;
        }

        // PORTED_RVA: 0x4bdb1c4
        private void DetachModelEvent()
        {
            _tutorialResource.AmountChanged -= OnTutorialChanged;
            _experienceResource.AmountChanged -= OnExperienceChanged;
        }

        // PORTED_RVA: 0x4bdb358
        private void OnTutorialChanged(global::Assets.Core.Models.Resources.IResource resource, double oldvalue, double newvalue)
        {
            UpdateTutorialActive();
            if (!_tutorialActive)
            {
                OnDeactivate();
            }
        }

        // PORTED_RVA: 0x4bdb388
        private void OnExperienceChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            _currentExpirience += newValue - oldValue;
            if (_currentExpirience > _tutorialDescription.ForestExperienceAmount && !_playerBoolFlag.IsActive)
            {
                _playerBoolFlag.SetActive(true);
            }
        }

        // PORTED_RVA: 0x4bdaf04
        private void UpdateTutorialActive()
        {
            _currentStep = (int)_tutorialResource.GetAmount();
            _tutorialActive = _currentStep < _tutorialDescription.EndAmount
                && _battleController.Location.Id == "easy_forest"
                && !_playerBoolFlag.IsActive;
        }

        // PORTED_RVA: 0x4bdb3e0
        protected override void OnDeactivate()
        {
            if (!_inited)
            {
                return;
            }

            _inited = false;
            DetachModelEvent();
        }
    }
}
