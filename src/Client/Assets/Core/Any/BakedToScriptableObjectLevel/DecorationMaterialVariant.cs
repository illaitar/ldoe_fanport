// PORTED_CLASS: Assets.Core.Any.BakedToScriptableObjectLevel.DecorationMaterialVariant
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Any.BakedToScriptableObjectLevel
{
    [Serializable]
    public class DecorationMaterialVariant
    {
        public Material SourceMaterial;
        public List<Material> MaterialVariants;

        // PORTED_RVA: 0x534ad74
        public DecorationMaterialVariant()
        {
        }
    }
}
