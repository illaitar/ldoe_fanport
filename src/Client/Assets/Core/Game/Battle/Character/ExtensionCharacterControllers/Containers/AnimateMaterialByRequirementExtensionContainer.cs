// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers.AnimateMaterialByRequirementExtensionContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers
{
    public class AnimateMaterialByRequirementExtensionContainer : global::UnityEngine.MonoBehaviour, global::Assets.Core.Models.Identified.IIdentified
    {
        // PORTED_RVA: 0x4bdbfbc
        // PORTED_RVA: 0x4bdbfc4
        [field: global::UnityEngine.SerializeField]
        public string Id { get; private set; }

        // PORTED_RVA: 0x4bdbfcc
        // PORTED_RVA: 0x4bdbfd4
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Any.Tween.RendererFloatParamAnimation FadeInOutCurve { get; private set; }

        // PORTED_RVA: 0x4bdbfdc
        // PORTED_RVA: 0x4bdbfe4
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Any.Tween.RendererFloatParamAnimation LoopAnimation { get; private set; }

        // PORTED_RVA: 0x4bdbfec
        public AnimateMaterialByRequirementExtensionContainer()
        {
        }
    }
}
