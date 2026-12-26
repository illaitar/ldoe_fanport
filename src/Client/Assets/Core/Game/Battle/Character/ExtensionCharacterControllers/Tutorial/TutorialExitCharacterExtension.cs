// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial.TutorialExitCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Resources;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial
{
    public class TutorialExitCharacterExtension : CharacterExtensionBase<ExtensionControllerDescription>
    {
        private IResource _tutorialResource;
        private bool _tutorialActive;
        private bool _inited;
        private int _currentStep;
        private GameObject _gameObjectLabelTargetController;
        private TutorialExitLabelTargetController _targetLabelController;
        private SecondsRateModelView _tickModel;
        private Vector3 _exitLabelPosition;
        private bool _activeLabel;
        private Vector2 _size;
        private TutorialDescription _tutorialDescription;

        // PORTED_RVA: 0x4bd7680
        public TutorialExitCharacterExtension(GameManager manager, BattleController battleController, CharacterController controller, ExtensionControllerDescription description)
            : base(manager, battleController, controller, description)
        {
            _tutorialDescription = _manager.References.TutorialDescription;
            _tutorialResource = _manager.Player.Resources[_tutorialDescription.ResourceId];
            _tickModel = _manager.ModelView.SecondsRate;
        }

        // PORTED_RVA: 0x4bd77f0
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
            _exitLabelPosition = Vector3.positiveInfinity;
            Location.Generation.LocationTerrain.LocationController locationController = _battleController.LocationController;
            _size = new Vector2(locationController.LocationScaleX, locationController.LocationScaleZ);
            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Character).Get<GameObject>("prefab_tutorial_exit_notify_controller");
            _gameObjectLabelTargetController = Object.Instantiate(prefab, locationController.LocationContainer.LocationTransform);
            _targetLabelController = _gameObjectLabelTargetController.GetComponent<TutorialExitLabelTargetController>();
            _targetLabelController.SetText(_tutorialDescription.LocationExitTerm);
            _targetLabelController.Show(Vector3.forward * 50f);
            UpdateTargetController();
            AttachModelEvent();
        }

        // PORTED_RVA: 0x4bd7e68
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4bd7b40
        private void UpdateTutorialActive()
        {
            _currentStep = (int)_tutorialResource.GetAmount();
            _tutorialActive = _currentStep < _tutorialDescription.EndAmount;
        }

        // PORTED_RVA: 0x4bd7ca0
        private void AttachModelEvent()
        {
            LocalizationManager.OnLocalizeEvent += OnLocalizeEvent;
            _tutorialResource.AmountChanged += OnAmountChanged;
            _tickModel.OnTick += TickModelOnOnTick;
        }

        // PORTED_RVA: 0x4bd7e6c
        private void OnLocalizeEvent()
        {
            _targetLabelController.SetText(_tutorialDescription.LocationExitTerm);
        }

        // PORTED_RVA: 0x4bd7e94
        private void DettachModelEvent()
        {
            LocalizationManager.OnLocalizeEvent -= OnLocalizeEvent;
            _tutorialResource.AmountChanged -= OnAmountChanged;
            _tickModel.OnTick -= TickModelOnOnTick;
        }

        // PORTED_RVA: 0x4bd8060
        private void TickModelOnOnTick()
        {
            if (!_activeLabel)
            {
                return;
            }
            Vector3 position = _controller.Model.Position;
            if ((double)Vector3.Distance(position, _exitLabelPosition) <= _targetLabelController.Delta)
            {
                return;
            }
            float dx = Mathf.Abs(Mathf.Abs(position.x) - _size.x);
            float dz = Mathf.Abs(Mathf.Abs(position.z) - _size.y);
            if ((double)dx >= _targetLabelController.Delta && (double)dz >= _targetLabelController.Delta)
            {
                return;
            }
            if (dx < dz)
            {
                float x = _size.x + 4f;
                position.x = position.x < 0f ? -x : x;
                _targetLabelController.Rotate(-90);
            }
            else
            {
                float z = _size.y + 4f;
                position.z = position.z < 0f ? -z : z;
                _targetLabelController.Rotate(0);
            }
            _exitLabelPosition = new Vector3(position.x, 0f, position.z);
            _targetLabelController.PlayAnimation();
            _targetLabelController.Show(_exitLabelPosition);
        }

        // PORTED_RVA: 0x4bd8200
        private void OnAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            UpdateTutorialActive();
            UpdateTargetController();
            if (!_tutorialActive)
            {
                OnDeactivate();
            }
        }

        // PORTED_RVA: 0x4bd7c1c
        private void UpdateTargetController()
        {
            _activeLabel = _tutorialDescription.ExitSteps.Contains(_currentStep);
            if (!_activeLabel)
            {
                _targetLabelController.Hide();
            }
        }

        // PORTED_RVA: 0x4bd8238
        protected override void OnDeactivate()
        {
            if (!_inited)
            {
                return;
            }
            _inited = false;
            DettachModelEvent();
            _targetLabelController.Dispose();
            Object.Destroy(_gameObjectLabelTargetController);
        }
    }
}
