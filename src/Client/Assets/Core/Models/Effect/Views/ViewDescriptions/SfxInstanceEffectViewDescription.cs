// PORTED_CLASS: Assets.Core.Models.Effect.Views.ViewDescriptions.SfxInstanceEffectViewDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Effect.Views.ViewDescriptions
{
    public class SfxInstanceEffectViewDescription : EffectViewDescription
    {
        // PORTED_RVA: 0x5df8e48
        public string PrefabId { get; }

        // PORTED_RVA: 0x5df8e50
        public bool SkinnedMeshRendererShape { get; }

        // PORTED_RVA: 0x5df8e58
        public Vector3 Offset { get; }

        // PORTED_RVA: 0x5df8e64
        public float MaxPlayTimeAfterRemoveEffect { get; }

        // PORTED_RVA: 0x5df8e6c
        public bool LoopWhileActive { get; }

        // PORTED_RVA: 0x5df8e74
        public SfxInstanceEffectViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PrefabId = descrNode.GetString("prefab_addressables", "");
            SkinnedMeshRendererShape = descrNode.GetBool("skinned_mesh_renderer_shape", false);
            Offset = descrNode.GetVector3("offset", Vector3.zero);
            MaxPlayTimeAfterRemoveEffect = descrNode.GetFloat("max_play_time_after_remove_effect", 0f);
            LoopWhileActive = descrNode.GetBool("loop_while_active", false);
        }

        // PORTED_RVA: 0x5df9010
        private void DebugAddressables()
        {
        }
    }
}
