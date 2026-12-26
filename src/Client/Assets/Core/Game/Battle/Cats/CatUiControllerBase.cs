// PORTED_CLASS: Assets.Core.Game.Battle.Cats.CatUiControllerBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.GameCache;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;

namespace Assets.Core.Game.Battle.Cats
{
    public abstract class CatUiControllerBase : SinglePoolItemController
    {
        public GameObject Root;
        public Transform Transform;
        public Animator Animator;
        public SkinnedMeshRenderer Renderer;
        protected ICatInventoryStack CatStack;
        private CatGenerationController _generator;

        // PORTED_RVA: 0x4bec424
        public virtual void Init(ICatInventoryStack catStack, GameManager manager)
        {
            Prepare();
            CatStack = catStack;
            ManagerInit(manager);
            _generator = new CatGenerationController(manager.LoadManager.GetLoader(LoaderType.CharacterParts));
            _generator.Activate();
            GenerateBody(_generator);
        }

        protected abstract void GenerateBody(CatGenerationController generator);

        // PORTED_RVA: 0x4bec518
        public void SetSitAnimation()
        {
            Animator.Play("Sitting_Idle");
        }

        // PORTED_RVA: 0x4bec56c
        public override void Prepare()
        {
            Transform.localPosition = Vector3.zero;
            Transform.localRotation = Quaternion.identity;
            Transform.localScale = Vector3.one;
            base.Prepare();
        }

        // PORTED_RVA: 0x4bec674
        public override void Dispose()
        {
            if (_generator != null)
            {
                _generator.Deactivate();
            }
            base.Dispose();
        }

        // PORTED_RVA: 0x4bec41c
        protected CatUiControllerBase()
        {
        }
    }
}
