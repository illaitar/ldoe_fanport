// PORTED_CLASS: Assets.Core.Models.Effect.Views.ViewDescriptions.CameraEffectViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Effect.Views.ViewDescriptions
{
    public class CameraEffectViewDescription : EffectViewDescription
    {
        // PORTED_RVA: 0x5df8c00
        public string PrefabId { get; }

        // PORTED_RVA: 0x5df8c08
        public bool IsCanvasEffect { get; }

        // PORTED_RVA: 0x5df8c10
        public double Delay { get; }

        // PORTED_RVA: 0x5df8c18
        public CameraEffectViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PrefabId = descrNode.GetString("camera_effect_addressables", "");
            Delay = descrNode.GetDouble("delay", 0.0);
            IsCanvasEffect = descrNode.GetBool("is_canvas_effect", false);
        }

        // PORTED_RVA: 0x5df8d1c
        private void DebugAddressables()
        {
        }
    }
}
