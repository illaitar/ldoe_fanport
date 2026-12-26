// PORTED_CLASS: Assets.Core.Curves.CurvesReferences
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Curves
{
    [CreateAssetMenu(fileName = "Assets/Resources/Other/Curves.asset", menuName = "CurveReferences", order = 9999)]
    public class CurvesReferences : ScriptableObject, ISerializationCallbackReceiver
    {
        public List<CustomViewCurveItem> CurveItems;
        private Dictionary<string, AnimationCurve> _items;

        // PORTED_RVA: 0x5b6b104
        public void OnBeforeSerialize()
        {
        }

        // PORTED_RVA: 0x5b6b108
        public void OnAfterDeserialize()
        {
            _items = new Dictionary<string, AnimationCurve>();
            foreach (CustomViewCurveItem item in CurveItems)
            {
                _items.Add(item.Id, item.Curve);
            }
        }

        // PORTED_RVA: 0x5b6b2a4
        public AnimationCurve GetByKey(string key)
        {
            return _items[key];
        }

        // PORTED_RVA: 0x5b6b2fc
        public CurvesReferences()
        {
        }
    }
}
