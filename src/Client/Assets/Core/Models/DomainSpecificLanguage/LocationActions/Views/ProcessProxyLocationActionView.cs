// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ProcessProxyLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Tool;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;
using Random = UnityEngine.Random;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ProcessProxyLocationActionView : UseProcessLocationActionView<ProcessProxyLocationAction, ProcessLocationActionViewDescription>
    {
        private CharacterController _character;
        private ISoundUnit _barSound;

        // PORTED_RVA: 0x4642924
        public ProcessProxyLocationActionView(GameManager manager, BattleController battleController, ProcessProxyLocationAction action)
            : base(manager, battleController, action)
        {
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x4642a10
        protected override bool CheckAttachProgress()
        {
            return true;
        }

        // PORTED_RVA: 0x4642a18
        protected override void OnStart()
        {
            _character = BattleController.Characters[Action.Character];
            LootProgressBarScale = ViewDescription.BarScale;
            LootProgressBarOffset = ViewDescription.BarOffset;
            CharacterAnimatorController animator = _character.CharacterContainer.AnimatorController;
            if (string.IsNullOrEmpty(ViewDescription.AnimationId))
            {
                animator.UseContainer();
            }
            else if (!string.IsNullOrEmpty(ViewDescription.AnimatedToolId))
            {
                ToolDescription tool = Manager.References.Tools[ViewDescription.AnimatedToolId];
                _character.CharacterContainer.AnimatorController.Gather(tool, 0, null, null, ViewDescription.ToolOffset);
            }
            else
            {
                animator.ActivateWeapon(false);
                animator.ActivateTool(false);
                animator.StartAction(Animator.StringToHash(ViewDescription.AnimationId), 0, 1f);
            }

            if (ViewDescription.BarSounds.Count > 0)
            {
                string soundId = ViewDescription.BarSounds[Random.Range(0, ViewDescription.BarSounds.Count)];
                _barSound = Manager.SoundManager.PlaySound(soundId);
            }
        }

        // PORTED_RVA: 0x4642cdc
        private void OnUpdate(double deltaTime)
        {
            _character.UpdateSpeed();
        }

        // PORTED_RVA: 0x4642cf4
        protected override double GetDuration()
        {
            return Action.Description.Duration;
        }

        // PORTED_RVA: 0x4642d48
        protected override IFollowTarget GetProgressFollowTarget()
        {
            Vector3 position = Action.Target.TryGetProperty("position", out IPrimitiveProperty<Vector3> posProp) ? posProp.Value : Vector3.zero;
            return new FollowPersistentTarget(() => position, true);
        }

        // PORTED_RVA: 0x4642fb4
        protected override void OnActionComplete(ILocationAction action)
        {
            base.OnActionComplete(action);
            if (!string.IsNullOrEmpty(ViewDescription.ToolWorkSfxOnComplete))
            {
                _character.CharacterContainer.AnimatorController.PlayToolSfx(false, ViewDescription.ToolWorkSfxOnComplete);
            }
            if (Action.IsCanceled || ViewDescription.StopActionStance)
            {
                _character.CharacterContainer.AnimatorController.StopActionStance(true);
            }
            if (_barSound != null)
            {
                _barSound.Stop();
            }
        }

        // PORTED_RVA: 0x4643130
        protected override void OnDispose()
        {
            Action.OnUpdate -= OnUpdate;
            base.OnDispose();
        }
    }
}
