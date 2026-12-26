// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.LadderClimbingLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Gui;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public sealed class LadderClimbingLocationActionView : UseProcessLocationActionView<LadderClimbingLocationAction, LadderClimbingLocationActionViewDescription>
    {
        private readonly BlackVignetteController _vignette;
        private CharacterController _character;
        private LyingObjectController _lyingObject;
        private ISoundUnit _barSound;

        // PORTED_RVA: 0x4614fd4
        public LadderClimbingLocationActionView(GameManager manager, BattleController battleController, LadderClimbingLocationAction action)
            : base(manager, battleController, action)
        {
            _vignette = battleController.BattleUiController.Vignette;
            Action.OnUpdate += OnUpdate;
            Action.Climbed += OnClimbed;
        }

        // PORTED_RVA: 0x46151a4
        protected override bool CheckAttachProgress()
        {
            return true;
        }

        // PORTED_RVA: 0x46151ac
        protected override void OnStart()
        {
            _lyingObject = (LyingObjectController)BattleController.LocationController.ObjectsCollection.GetLyingLocationObjectPair((LocationObjectModel)Action.Target).Value;
            _character = BattleController.Characters[Action.Character];
            LootProgressBarScale = ViewDescription.BarScale;
            LootProgressBarOffset = ViewDescription.BarOffset;

            CharacterAnimatorController animatorController = _character.CharacterContainer.AnimatorController;
            if (!string.IsNullOrEmpty(ViewDescription.AnimationId))
            {
                animatorController.ActivateWeapon(false);
                animatorController.ActivateTool(false);
                animatorController.StartAction(Animator.StringToHash(ViewDescription.AnimationId), 0, 1f);
            }
            else
            {
                animatorController.UseContainer();
            }

            if (ViewDescription.BarSounds.Count > 0)
            {
                string sound = ViewDescription.BarSounds[Random.Range(0, ViewDescription.BarSounds.Count)];
                _barSound = Manager.SoundManager.PlaySound(sound);
            }
        }

        // PORTED_RVA: 0x46154f0
        private void OnClimbed()
        {
            _vignette.Play(ViewDescription.VignetteInDuration);
        }

        // PORTED_RVA: 0x4615544
        private void OnUpdate(double deltaTime)
        {
            _character.UpdateSpeed();
        }

        // PORTED_RVA: 0x461555c
        protected override double GetDuration()
        {
            return Action.Description.Duration;
        }

        // PORTED_RVA: 0x46155b0
        protected override IFollowTarget GetProgressFollowTarget()
        {
            return new FollowTransformTarget(_lyingObject.LyingContainer.RootTransform, true);
        }

        // PORTED_RVA: 0x4615628
        protected override void OnActionComplete(ILocationAction action)
        {
            base.OnActionComplete(action);
            if (Action.IsClimbed)
            {
                _vignette.PlayInvert(ViewDescription.VignetteOutDuration);
            }
            if (!Action.IsCancelled)
            {
                _character.CharacterContainer.AnimatorController.StopActionStance(true);
            }
            if (_barSound != null)
            {
                _barSound.Stop(0.2f);
            }
        }

        // PORTED_RVA: 0x4615788
        protected override void OnDispose()
        {
            Action.Climbed -= OnClimbed;
            Action.OnUpdate -= OnUpdate;
            base.OnDispose();
        }
    }
}
