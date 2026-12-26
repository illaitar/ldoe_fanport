// PORTED_CLASS: Assets.Core.Models.Location.GroundSettingsDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public sealed class GroundSettingsDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5cf3e5c
        public static readonly Color32 DefaultBorderColor = new Color32(0, 38, 0, byte.MaxValue);

        private readonly IAmount _noiseShiftA_x;
        private readonly IAmount _noiseShiftA_y;
        private readonly IAmount _noiseShiftA_z;
        private readonly IAmount _noiseScaleA;
        private readonly IAmount _noiseShiftB_x;
        private readonly IAmount _noiseShiftB_y;
        private readonly IAmount _noiseShiftB_z;
        private readonly IAmount _noiseScaleB;
        private readonly IAmount _noiseShiftC_x;
        private readonly IAmount _noiseShiftC_y;
        private readonly IAmount _noiseShiftC_z;
        private readonly IAmount _noiseScaleC;

        // PORTED_RVA: 0x5cf2d58
        public GroundMaterialSettings MaterialSettings { get; }

        // PORTED_RVA: 0x5cf2d60
        public GrassSettings GrassSettings { get; }

        // PORTED_RVA: 0x5cf2d68
        public Color32 BorderColor { get; }

        // PORTED_RVA: 0x5cf2d70
        public GroundSettingsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MaterialSettings = new GroundMaterialSettings(descrNode.GetNode("material_settings"));
            GrassSettings = new GrassSettings(descrNode.GetNode("grass_settings"));
            List<byte> colorBytes = descrNode.GetByteList("border_color");
            if (colorBytes.Count == 0)
            {
                BorderColor = DefaultBorderColor;
            }
            else
            {
                BorderColor = new Color32(colorBytes[0], colorBytes[1], colorBytes[2], colorBytes.Count < 4 ? byte.MaxValue : colorBytes[3]);
            }
            _noiseShiftA_x = BuildTypedDescription<IAmount>(descrNode.GetValue("noise_shift_a_x", 0));
            _noiseShiftA_y = BuildTypedDescription<IAmount>(descrNode.GetValue("noise_shift_a_y", 0));
            _noiseShiftA_z = BuildTypedDescription<IAmount>(descrNode.GetValue("noise_shift_a_z", 0));
            _noiseScaleA = BuildTypedDescription<IAmount>(descrNode.GetValue("noise_scale_a", 0));
            _noiseShiftB_x = BuildTypedDescription<IAmount>(descrNode.GetValue("noise_shift_b_x", 0));
            _noiseShiftB_y = BuildTypedDescription<IAmount>(descrNode.GetValue("noise_shift_b_y", 0));
            _noiseShiftB_z = BuildTypedDescription<IAmount>(descrNode.GetValue("noise_shift_b_z", 0));
            _noiseScaleB = BuildTypedDescription<IAmount>(descrNode.GetValue("noise_scale_b", 0));
            _noiseShiftC_x = BuildTypedDescription<IAmount>(descrNode.GetValue("noise_shift_c_x", 0));
            _noiseShiftC_y = BuildTypedDescription<IAmount>(descrNode.GetValue("noise_shift_c_y", 0));
            _noiseShiftC_z = BuildTypedDescription<IAmount>(descrNode.GetValue("noise_shift_c_z", 0));
            _noiseScaleC = BuildTypedDescription<IAmount>(descrNode.GetValue("noise_scale_c", 0));
        }

        // PORTED_RVA: 0x5cf3734
        private void DebugAddressables()
        {
            _ = MaterialSettings;
        }

        // PORTED_RVA: 0x5cf3748
        public Vector3 GenerateNoiseShiftA(IEntity location)
        {
            return new Vector3((float)_noiseShiftA_x.Generate(location), (float)_noiseShiftA_y.Generate(location), (float)_noiseShiftA_z.Generate(location));
        }

        // PORTED_RVA: 0x5cf38f0
        public float GenerateNoiseScaleA(IEntity location)
        {
            return (float)_noiseScaleA.Generate(location);
        }

        // PORTED_RVA: 0x5cf39a4
        public Vector3 GenerateNoiseShiftB(IEntity location)
        {
            return new Vector3((float)_noiseShiftB_x.Generate(location), (float)_noiseShiftB_y.Generate(location), (float)_noiseShiftB_z.Generate(location));
        }

        // PORTED_RVA: 0x5cf3b4c
        public float GenerateNoiseScaleB(IEntity location)
        {
            return (float)_noiseScaleB.Generate(location);
        }

        // PORTED_RVA: 0x5cf3c00
        public Vector3 GenerateNoiseShiftC(IEntity location)
        {
            return new Vector3((float)_noiseShiftC_x.Generate(location), (float)_noiseShiftC_y.Generate(location), (float)_noiseShiftC_z.Generate(location));
        }

        // PORTED_RVA: 0x5cf3da8
        public float GenerateNoiseScaleC(IEntity location)
        {
            return (float)_noiseScaleC.Generate(location);
        }
    }
}
