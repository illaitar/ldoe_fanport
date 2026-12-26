// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.EmotionLocationAction
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class EmotionLocationAction : DelayLocationAction<DelayLocationActionDescription>
    {
        private readonly EmotionLocationActionDescription _emotionDescription;
        private readonly IState _cancelled;
        private bool _firstOhaseCompleted;
        private double _firstPhaseTimer;

        // PORTED_RVA: 0x4555d24
        // PORTED_RVA: 0x4555dc0
        public event Action CompleteFirstPhase;

        public string EmotionId
        {
            // PORTED_RVA: 0x4555e5c
            get => Description.Id;
        }

        // PORTED_RVA: 0x4555ea4
        public EmotionLocationAction(EmotionLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _emotionDescription = description;
            _cancelled = _character.States["cancel_action"];
        }

        // PORTED_RVA: 0x4555fec
        protected override void OnStart()
        {
            _character.States.Activate(_emotionDescription.EmotionStateId);
            _cancelled.Changed += OnCancelled;
            _character.States.Deactivate("player_stealth");
            _firstPhaseTimer = 0.0;
            if (_target is CharacterModel targetCharacter && !string.IsNullOrEmpty(_emotionDescription.TargetEmotionStateId))
            {
                targetCharacter.States.Activate(_emotionDescription.TargetEmotionStateId);
            }
            if (_target != null)
            {
                LookAtTarget();
            }
            base.OnStart();
        }

        // PORTED_RVA: 0x45562f8
        private void LookAtTarget()
        {
            Vector3 direction = (_target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - Owner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value).normalized;
            ((CharacterModel)Owner).SetRotation(direction.RotationVector(), true);
        }

        // PORTED_RVA: 0x4556670
        public override void Update(double deltaTime)
        {
            if (!_emotionDescription.UpdateRequirement.Check(_character))
            {
                return;
            }
            _firstPhaseTimer += deltaTime;
            if (!_firstOhaseCompleted && _firstPhaseTimer >= _emotionDescription.FirstPhaseDelay)
            {
                _firstOhaseCompleted = true;
                CallCompleteFirstPhase();
            }
            base.Update(deltaTime);
        }

        // PORTED_RVA: 0x45567c0
        private void CallCompleteFirstPhase()
        {
            CompleteFirstPhase?.Invoke();
        }

        // PORTED_RVA: 0x45567dc
        private void OnCancelled(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x4556824
        protected override void Completed()
        {
            _character.States.Deactivate(_emotionDescription.EmotionStateId);
            if (_target is CharacterModel targetCharacter && !string.IsNullOrEmpty(_emotionDescription.TargetEmotionStateId))
            {
                targetCharacter.States.Deactivate(_emotionDescription.TargetEmotionStateId);
            }
            base.Completed();
        }

        // PORTED_RVA: 0x45569d8
        protected override void Disposed()
        {
            if (_cancelled != null)
            {
                _cancelled.Changed -= OnCancelled;
            }
            base.Disposed();
        }
    }
}
