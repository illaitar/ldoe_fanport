// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial.TutorialSpeechCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Resources;

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial
{
    public class TutorialSpeechCharacterExtension : CharacterExtensionBase<ExtensionControllerDescription>
    {
        private IResource _tutorialResource;
        private bool _tutorialActive;
        private bool _inited;
        private int _currentStep;
        private TutorialDescription _tutorialDescription;
        private List<TutorialNotifObserver> _notifObservers;

        // PORTED_RVA: 0x4bdb3f4
        public TutorialSpeechCharacterExtension(GameManager manager, BattleController battleController, CharacterController controller, ExtensionControllerDescription description)
            : base(manager, battleController, controller, description)
        {
            _notifObservers = new List<TutorialNotifObserver>();
            _tutorialDescription = _manager.References.TutorialDescription;
            _tutorialResource = _manager.Player.Resources[_tutorialDescription.ResourceId];
        }

        // PORTED_RVA: 0x4bdb594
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

        // PORTED_RVA: 0x4bdbd80
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4bdb70c
        private void UpdateTutorialActive()
        {
            _currentStep = (int)_tutorialResource.GetAmount();
            _tutorialActive = _currentStep < _tutorialDescription.EndAmount;
        }

        // PORTED_RVA: 0x4bdb7e8
        private void AttachModelEvent()
        {
            _tutorialResource.AmountChanged += OnAmountChanged;
            foreach (string key in _tutorialDescription.TutorSpeech.Keys)
            {
                IDictionary<string, object> node = _tutorialDescription.TutorSpeech.GetNode(key);
                TutorialNotifObserver observer = node.GetString("type", string.Empty) == "dialog"
                    ? new TutorialDialogNotifObserver(_manager, _battleController, _controller, key, node)
                    : new TutorialNotifObserver(_manager, _battleController, _controller, key, node);
                observer.Init();
                _notifObservers.Add(observer);
            }
        }

        // PORTED_RVA: 0x4bdbd84
        private void DettachModelEvent()
        {
            _tutorialResource.AmountChanged -= OnAmountChanged;
            foreach (TutorialNotifObserver observer in _notifObservers)
            {
                observer.Dispose();
            }
        }

        // PORTED_RVA: 0x4bdbf78
        private void OnAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            UpdateTutorialActive();
            if (!_tutorialActive)
            {
                OnDeactivate();
            }
        }

        // PORTED_RVA: 0x4bdbfa8
        protected override void OnDeactivate()
        {
            if (!_inited)
            {
                return;
            }
            _inited = false;
            DettachModelEvent();
        }
    }
}
