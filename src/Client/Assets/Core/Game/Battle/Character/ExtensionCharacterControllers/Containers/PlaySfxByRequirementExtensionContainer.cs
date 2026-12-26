// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers.PlaySfxByRequirementExtensionContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers
{
    public class PlaySfxByRequirementExtensionContainer : global::UnityEngine.MonoBehaviour, global::Assets.Core.Models.Identified.IIdentified
    {
        // PORTED_RVA: 0x4bdc174
        // PORTED_RVA: 0x4bdc17c
        [field: global::UnityEngine.SerializeField]
        public string Id { get; private set; }

        // PORTED_RVA: 0x4bdc184
        // PORTED_RVA: 0x4bdc18c
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Any.SfxInstanceController Sfx { get; private set; }

        // PORTED_RVA: 0x4bdc194
        public PlaySfxByRequirementExtensionContainer()
        {
        }
    }
}
