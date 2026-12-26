// PORTED_CLASS: Assets.Core.Game.Battle.Builder.UsableDecorationStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class UsableDecorationStructureController : global::Assets.Core.Game.Battle.Builder.DecorationStructureController, global::Assets.Core.Game.Battle.Builder.IUsedStructureController
    {
        private global::Assets.Core.Manager.Audio.ISoundUnit _sound;
        private global::Assets.Core.Game.Battle.Builder.IAnimatedContainer _animatedContainer;
        private global::Assets.Core.Models.Builder.Building.Views.StructureView _viewDescription;

        // PORTED_RVA: 0x4c4e514
        protected override void OnInit()
        {
            base.OnInit();
            _animatedContainer = Container as global::Assets.Core.Game.Battle.Builder.IAnimatedContainer;
            _animatedContainer?.Stop();
        }

        // PORTED_RVA: 0x4c4e5f8
        protected override void OnAttach()
        {
            base.OnAttach();
            _viewDescription = Manager.References.FurnitureViews[Building.Description.Id];
        }

        // PORTED_RVA: 0x4c4e76c
        public override bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            if (!IsSiege)
            {
                return true;
            }

            return _damageRequirement.Check(Building, _arguments);
        }

        // PORTED_RVA: 0x4c4e834
        public void StartFx()
        {
            _animatedContainer?.Play();
            PlaySound();
        }

        // PORTED_RVA: 0x4c4e8d8
        private void PlaySound()
        {
            StopSound();
            if (_viewDescription == null)
            {
                return;
            }

            var sounds = _viewDescription.FxSounds;
            if (sounds.Count < 1)
            {
                return;
            }

            string soundName = sounds[global::UnityEngine.Random.Range(0, sounds.Count)];
            _sound = Manager.SoundManager.PlaySound(soundName, Container.Transform);
        }

        // PORTED_RVA: 0x4c4ea74
        public void StopFx()
        {
            _animatedContainer?.Stop();
            StopSound();
        }

        // PORTED_RVA: 0x4c4e9b0
        private void StopSound()
        {
            if (_sound == null)
            {
                return;
            }

            _sound.Stop(0.1f);
            _sound = null;
        }

        // PORTED_RVA: 0x4c4eb1c
        public UsableDecorationStructureController()
        {
        }
    }
}
