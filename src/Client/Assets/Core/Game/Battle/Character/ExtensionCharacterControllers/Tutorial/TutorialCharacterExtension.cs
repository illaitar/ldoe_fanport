// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial.TutorialCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial
{
    public class TutorialCharacterExtension : global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CharacterExtensionBase<global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription>
    {
        private readonly global::Assets.Core.Models.Resources.IResource _tutorialResource;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Models.BoolFlags.BoolFlag> _tutorFlags = new global::System.Collections.Generic.List<global::Assets.Core.Models.BoolFlags.BoolFlag>();
        private bool _tutorialActive;
        private bool _inited;
        private int _currentStep;
        private global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial.TutorialDescription _tutorialDescription;

        // PORTED_RVA: 0x4bd5d60
        public TutorialCharacterExtension(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription description)
            : base(manager, battleController, controller, description)
        {
            _tutorialDescription = _manager.References.TutorialDescription;
            _tutorialResource = _manager.Player.Resources[_tutorialDescription.ResourceId];
        }

        // PORTED_RVA: 0x4bd5f00
        protected override void OnActivate()
        {
            foreach (string flagId in _tutorialDescription.TutorFlagIds)
            {
                _tutorFlags.Add(_manager.Player.BoolFlags[flagId]);
            }

            BoolFlagChanged();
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

        // PORTED_RVA: 0x4bd6554
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4bd63c8
        private void AttachModelEvent()
        {
            foreach (global::Assets.Core.Models.BoolFlags.BoolFlag flag in _tutorFlags)
            {
                flag.Changed += BoolFlagChanged;
            }
        }

        // PORTED_RVA: 0x4bd6558
        private void DetachModelEvent()
        {
            foreach (global::Assets.Core.Models.BoolFlags.BoolFlag flag in _tutorFlags)
            {
                flag.Changed -= BoolFlagChanged;
            }
        }

        // PORTED_RVA: 0x4bd625c
        private void BoolFlagChanged()
        {
            while (_currentStep < _tutorFlags.Count && _tutorFlags[_currentStep].IsActive)
            {
                _currentStep++;
            }

            _tutorialResource.SetAmount(_currentStep);
            _tutorialActive = _currentStep < _tutorialDescription.EndAmount;
            if (!_tutorialActive)
            {
                OnDeactivate();
            }
        }

        // PORTED_RVA: 0x4bd66e4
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
