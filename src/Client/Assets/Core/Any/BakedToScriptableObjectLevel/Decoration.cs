// PORTED_CLASS: Assets.Core.Any.BakedToScriptableObjectLevel.Decoration
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.Core.Any.BakedToScriptableObjectLevel
{
    [Serializable]
    public class Decoration : IComparable<Decoration>
    {
        public string Name;
        public int Layer;
        public Mesh Mesh;
        public Material[] Materials;
        public Vector3 Position;
        public Vector3 Scale;
        public Quaternion Rotation;
        public bool HasShadowSettings;
        public ShadowCastingMode ShadowCastingMode;
        public bool ReceiveShadows;
        public List<DecorationMaterialVariant> MaterialVariants;
        public IDictionary<Material, List<Material>> _materialVariantsDict;

        // PORTED_RVA: 0x534aa44
        public bool TryGetMaterialVariant(Material sourceMaterial, out List<Material> materialVariants)
        {
            if (_materialVariantsDict == null)
            {
                InitDict();
            }

            return _materialVariantsDict.TryGetValue(sourceMaterial, out materialVariants);
        }

        // PORTED_RVA: 0x534ab10
        private void InitDict()
        {
            _materialVariantsDict = new Dictionary<Material, List<Material>>(MaterialVariants.Count);
            foreach (DecorationMaterialVariant variant in MaterialVariants)
            {
                _materialVariantsDict[variant.SourceMaterial] = variant.MaterialVariants;
            }
        }

        // PORTED_RVA: 0x534ad3c
        public int CompareTo(Decoration other)
        {
            return Name.CompareTo(other.Name);
        }

        // PORTED_RVA: 0x534ad60
        public Decoration()
        {
            ShadowCastingMode = ShadowCastingMode.On;
            ReceiveShadows = true;
        }
    }
}
