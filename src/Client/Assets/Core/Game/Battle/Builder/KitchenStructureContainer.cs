// PORTED_CLASS: Assets.Core.Game.Battle.Builder.KitchenStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class KitchenStructureContainer : global::Assets.Core.Game.Battle.Builder.WorkbenchStructureContainer
    {
        public global::UnityEngine.GameObject Cap;
        public global::UnityEngine.GameObject BadDish;
        public global::UnityEngine.GameObject GoodDish;
        public global::UnityEngine.GameObject CookingFX;
        public global::Assets.Core.Any.Tween.TweenAnimation CapAnimator;

        // PORTED_RVA: 0x4c39ec8
        public KitchenStructureContainer()
        {
        }
    }
}
