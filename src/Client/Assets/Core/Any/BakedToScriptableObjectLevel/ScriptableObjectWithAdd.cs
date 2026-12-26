// PORTED_CLASS: Assets.Core.Any.BakedToScriptableObjectLevel.ScriptableObjectWithAdd
using UnityEngine;

namespace Assets.Core.Any.BakedToScriptableObjectLevel
{
    public abstract class ScriptableObjectWithAdd : ScriptableObject
    {
        public abstract void Add(object value);

        // PORTED_RVA: 0x534aa3c
        protected ScriptableObjectWithAdd()
        {
        }
    }
}
