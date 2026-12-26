// PORTED_CLASS: UnityEngine.UI.Extensions.ReorderableListContent
using System.Collections;
using System.Collections.Generic;

namespace UnityEngine.UI.Extensions
{
    public class ReorderableListContent : MonoBehaviour
    {
        private List<Transform> _cachedChildren;
        private List<ReorderableListElement> _cachedListElement;
        private ReorderableListElement _ele;
        private ReorderableList _extList;
        private RectTransform _rect;

        // PORTED_RVA: 0x9571688
        public void OnTransformChildrenChanged()
        {
            StartCoroutine(RefreshChildren());
        }

        // PORTED_RVA: 0x9571378
        public void Init(ReorderableList extList)
        {
            _extList = extList;
            _rect = GetComponent<RectTransform>();
            _cachedChildren = new List<Transform>();
            _cachedListElement = new List<ReorderableListElement>();
            StartCoroutine(RefreshChildren());
        }

        // PORTED_RVA: 0x95716a8
        // PORTED_RVA: 0x9571714
        // PORTED_RVA: 0x9571744
        // PORTED_RVA: 0x9571748
        // PORTED_RVA: 0x9571b68
        // PORTED_RVA: 0x9571b70
        // PORTED_RVA: 0x9571ba8
        private IEnumerator RefreshChildren()
        {
            for (int i = 0; i < _rect.childCount; i++)
            {
                if (!_cachedChildren.Contains(_rect.GetChild(i)))
                {
                    _ele = _rect.GetChild(i).gameObject.GetComponent<ReorderableListElement>() ?? _rect.GetChild(i).gameObject.AddComponent<ReorderableListElement>();
                    _ele.Init(_extList);
                    _cachedChildren.Add(_rect.GetChild(i));
                    _cachedListElement.Add(_ele);
                }
            }
            yield return 0;
            for (int num = _cachedChildren.Count - 1; num >= 0; num--)
            {
                if (_cachedChildren[num] == null)
                {
                    _cachedChildren.RemoveAt(num);
                    _cachedListElement.RemoveAt(num);
                }
            }
        }

        // PORTED_RVA: 0x957173c
        public ReorderableListContent()
        {
        }
    }
}
