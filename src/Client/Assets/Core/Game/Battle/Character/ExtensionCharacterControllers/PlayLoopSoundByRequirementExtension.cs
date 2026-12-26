// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.PlayLoopSoundByRequirementExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class PlayLoopSoundByRequirementExtension : global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.RequirementExtension
    {
        private readonly global::Assets.Core.Models.Avatar.View.PlayLoopSoundByRequirementExtensionDescription _soundDescription;
        private global::Assets.Core.Manager.Audio.ISoundUnit _sound;

        // PORTED_RVA: 0x4bd4530
        public PlayLoopSoundByRequirementExtension(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.Avatar.View.PlayLoopSoundByRequirementExtensionDescription description)
            : base(manager, battleController, controller, description)
        {
            _soundDescription = description;
        }

        // PORTED_RVA: 0x4bd455c
        protected override void UpdateState(bool immediate)
        {
            if (string.IsNullOrEmpty(_soundDescription.Sound))
            {
                return;
            }

            if (_soundDescription.Requirement.Check(_controller.Model, _manager.EntityContext.Arguments))
            {
                Play();
            }
            else
            {
                Stop();
            }
        }

        // PORTED_RVA: 0x4bd4790
        protected override void OnDeactivate()
        {
            Stop();
            base.OnDeactivate();
        }

        // PORTED_RVA: 0x4bd4688
        private void Play()
        {
            if (_sound == null)
            {
                _sound = _controller.PlaySound(_soundDescription.Sound, false);
            }
        }

        // PORTED_RVA: 0x4bd46d8
        private void Stop()
        {
            if (_sound != null)
            {
                _sound.Stop();
                _sound = null;
            }
        }
    }
}
