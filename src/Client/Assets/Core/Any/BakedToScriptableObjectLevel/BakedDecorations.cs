// PORTED_CLASS: Assets.Core.Any.BakedToScriptableObjectLevel.BakedDecorations
using System;
using System.Collections.Generic;

namespace Assets.Core.Any.BakedToScriptableObjectLevel
{
    [Serializable]
    public class BakedDecorations : ScriptableObjectWithAdd
    {
        public List<Decoration> Objects;

        // PORTED_RVA: 0x534a6c8
        public override void Add(object value)
        {
            Objects.Add((Decoration)value);
        }

        // PORTED_RVA: 0x534a7c0
        private void OnValidate()
        {
            foreach (Decoration decoration in Objects)
            {
                decoration.Name = decoration.Mesh ? decoration.Mesh.name : "Empty";
            }

            Objects.Sort();
        }

        // PORTED_RVA: 0x534a9b4
        public BakedDecorations()
        {
            Objects = new List<Decoration>();
        }
    }
}
