// PORTED_CLASS: Assets.Core.Game.Battle.Cats.CatView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Cats
{
    public class CatView
    {
        private readonly CatAnimationsController _catViewAnimatorController;

        // PORTED_RVA: 0x4be8d34
        public CatDescription Description { get; }

        // PORTED_RVA: 0x4be8d3c
        public CatPoolItemController Controller { get; }

        // PORTED_RVA: 0x4be8d44
        public CatView(CatDescription description, CatPoolItemController controller, CatAnimationsController catViewAnimatorController)
        {
            Description = description;
            Controller = controller;
            _catViewAnimatorController = catViewAnimatorController;
        }

        // PORTED_RVA: 0x4be8da4
        public void Play()
        {
            _catViewAnimatorController.UpdateAnimations();
        }
    }
}
