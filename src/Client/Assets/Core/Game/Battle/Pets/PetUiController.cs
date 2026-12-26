// PORTED_CLASS: Assets.Core.Game.Battle.Pets.PetUiController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.GameCache;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;

namespace Assets.Core.Game.Battle.Pets
{
    public abstract class PetUiController : SinglePoolItemController
    {
        public GameObject Root;
        public Transform Transform;
        public Animator Animator;
        public SkinnedMeshRenderer Renderer;
        protected IInventoryStack Stack;
        protected CharacterGenerationContainerSO GenerationContainer;

        protected abstract string AnimationTriggerName { get; }

        // PORTED_RVA: 0x4a7e824
        public virtual void Init(IInventoryStack stack, GameManager manager, bool undefinedGenderColor = false)
        {
            Stack = stack;
            ManagerInit(manager);
            GenerationContainer = Manager.GameSceneManager.CurrentScene.SceneController.CharacterGeneration.GenerationContainer;
            if (!string.IsNullOrEmpty(AnimationTriggerName))
            {
                Animator.SetTrigger(AnimationTriggerName);
            }
        }

        protected abstract DogMaterialProperties GetProperties(int propertiesIndex);

        // PORTED_RVA: 0x4a7f6c4
        public override void Prepare()
        {
            Transform.localPosition = Vector3.zero;
            Transform.localRotation = Quaternion.identity;
            Transform.localScale = Vector3.one;
            base.Prepare();
        }

        // PORTED_RVA: 0x4a7ec8c
        protected PetUiController()
        {
        }
    }
}
