// PORTED_CLASS: Assets.Core.Game.Battle.Builder.WatchtowerCollectionStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class WatchtowerCollectionStructureController : global::Assets.Core.Game.Battle.Builder.CollectionStructureController
    {
        private static readonly int Working;
        private static readonly int Drop;
        private global::Assets.Core.Game.Battle.Builder.GeneratorCollectionStructureContainer _generatorContainer;
        private global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell _dragCell;
        private global::UnityEngine.Coroutine _playSoundCoroutine;
        private global::Assets.Core.Manager.Audio.ISoundUnit _sound;

        // PORTED_RVA: 0x4c52604
        static WatchtowerCollectionStructureController()
        {
            Working = global::UnityEngine.Animator.StringToHash("Working");
            Drop = global::UnityEngine.Animator.StringToHash("Drop");
        }

        // PORTED_RVA: 0x4c51d54
        public override string ControllerTag
        {
            get => "watch_tower";
        }

        // PORTED_RVA: 0x4c51d94
        protected override void OnInit()
        {
            Container.MiniMapIconLive.SetActive(false);
            base.OnInit();
            _generatorContainer = (global::Assets.Core.Game.Battle.Builder.GeneratorCollectionStructureContainer)Container;
            _dragCell = Manager.Player.Character.DragBox.InventoryParts[0].Cells[0];
        }

        // PORTED_RVA: 0x4c51fdc
        public override void UpdateView()
        {
            if (!IsBuilt && !IsCompleted)
            {
                return;
            }

            OnCollectionIsCompleted();
        }

        // PORTED_RVA: 0x4c52020
        protected override void OnCollectionIsCompleted()
        {
            PlayWorkingSound();
        }

        // PORTED_RVA: 0x4c52024
        public void PlayWorkingSound()
        {
            StopWorkingSound();
            _playSoundCoroutine = StartCoroutine(PlaySoundAndFx());
        }

        // PORTED_RVA: 0x4c5205c
        public void StopWorkingSound()
        {
            if (_playSoundCoroutine != null)
            {
                StopCoroutine(_playSoundCoroutine);
                _playSoundCoroutine = null;
            }

            if (_sound == null)
            {
                return;
            }

            _sound.Stop(0.3f);
            _sound = null;
        }

        // PORTED_RVA: 0x4c52144
        private global::System.Collections.IEnumerator PlaySoundAndFx()
        {
            foreach (var fx in _generatorContainer.FxObjects)
            {
                fx.Play();
            }

            _generatorContainer.GeneratorAnimator.SetTrigger(Working);
            StartCoroutine(DelayPlaySound(2f, "sounds_other_horde_incoming"));
            var audioView = Manager.References.AudioViews["sounds_other_diesel_generator_start"];
            _sound = Manager.SoundManager.PlaySound("sounds_other_diesel_generator_start", Container.Transform, true, 0f);
            yield return new global::UnityEngine.WaitForSeconds((float)audioView.Length);
            _sound = Manager.SoundManager.PlaySound("sounds_other_diesel_generator_loop", Container.Transform, true, 0f);
        }

        // PORTED_RVA: 0x4c521d8
        private global::System.Collections.IEnumerator DelayPlaySound(float time, string clip)
        {
            yield return new global::UnityEngine.WaitForSeconds(time);
            _sound = Manager.SoundManager.PlaySound(clip, Container.Transform, true, 0f);
        }

        // PORTED_RVA: 0x4c52298
        public override bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            bool isCompleted = BuildingCollection.IsCompleted;
            if (isCompleted || _dragCell.IsEmpty())
            {
                return !isCompleted;
            }

            return _dragCell.Stack.Id == "watch_tower_generator";
        }

        // PORTED_RVA: 0x4c524d8
        public void SetTheBox(global::Assets.Core.Game.Battle.Character.CharacterController controller)
        {
            controller.CharacterContainer.AnimatorController.DropTheBox(0);
            StartCoroutine(DelayedSetBox(0.22f, 0.85f));
        }

        // PORTED_RVA: 0x4c52530
        private global::System.Collections.IEnumerator DelayedSetBox(float delay, float timeAnimation)
        {
            yield return new global::UnityEngine.WaitForSeconds(delay);
            _generatorContainer.CollectionObjects[0].SetActive(true);
            _generatorContainer.Renderers[0].enabled = true;
            _generatorContainer.GeneratorAnimator.SetTrigger(Drop);
            if (_generatorContainer.SfxInstanceController != null)
            {
                _generatorContainer.SfxInstanceController.Play();
            }

            var character = BuilderController.BattleController.Character;
            var dragBoxCell = character.DragBox.InventoryParts[0].Cells[0];
            var collection = BuildingCollection;
            if (collection.CheckCollect(character.DragBox, dragBoxCell.Stack))
            {
                collection.Collect(character.DragBox, dragBoxCell.Stack);
            }

            if (Manager.SoundManager != null)
            {
                Manager.SoundManager.PlaySound("sounds_other_chest_zombie_downfall");
            }

            yield return new global::UnityEngine.WaitForSeconds(timeAnimation);
            if (collection.CheckToComplete(Manager.Player))
            {
                var arguments = new global::Assets.Core.Models.Arguments.Arguments();
                arguments.AddEntity("player", Manager.Player);
                arguments.AddEntity("location", Manager.LocationsManager.Current);
                collection.StartComplete(Manager.Player, arguments);
                Manager.AnalyticsManager.CollectionFinalize(collection.Description.Id);
            }
        }

        // PORTED_RVA: 0x4c525dc
        public override void Dispose()
        {
            base.Dispose();
            StopAllCoroutines();
        }

        // PORTED_RVA: 0x4c525fc
        public WatchtowerCollectionStructureController()
        {
        }
    }
}
