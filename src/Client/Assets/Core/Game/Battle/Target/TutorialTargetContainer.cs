// PORTED_CLASS: Assets.Core.Game.Battle.Target.TutorialTargetContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class TutorialTargetContainer : global::Assets.Core.Game.Battle.Target.TargetContainer
    {
        public global::TMPro.TextMeshPro Text;
        public global::UnityEngine.GameObject ArrowGo;
        public global::UnityEngine.SpriteRenderer ArrowRenderer;
        public global::UnityEngine.Transform RootView;
        public global::UnityEngine.Animation ArrowAnimation;

        // PORTED_RVA: 0x4a75cb4
        public TutorialTargetContainer()
        {
        }
    }
}
