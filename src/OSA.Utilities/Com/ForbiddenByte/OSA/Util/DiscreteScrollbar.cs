// PORTED_CLASS: Com.ForbiddenByte.OSA.Util.DiscreteScrollbar
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using frame8.Logic.Misc.Other.Extensions;

namespace Com.ForbiddenByte.OSA.Util
{
    public class DiscreteScrollbar : global::UnityEngine.MonoBehaviour
    {
        [global::System.Serializable]
        public class UnityIntEvent : global::UnityEngine.Events.UnityEvent<int>
        {
            // PORTED_RVA: 0x903a65c
            public UnityIntEvent()
            {
            }
        }

        public global::UnityEngine.RectTransform slotPrefab;
        public global::UnityEngine.RectTransform slotsParent;
        public global::Com.ForbiddenByte.OSA.Util.DiscreteScrollbar.UnityIntEvent OnSlotSelected;
        public global::System.Func<int> getItemsCountFunc;
        private global::UnityEngine.UI.Scrollbar _Scrollbar;
        private global::UnityEngine.RectTransform[] slots = new global::UnityEngine.RectTransform[0];
        private global::UnityEngine.RectTransform _ScrollbarPanelRT;
        private global::frame8.Logic.Misc.Visual.UI.IScrollRectProxy _ScrollRectProxy;
        private int _OneIfVert_ZeroIfHor;
        private const int MAX_COUNT = 100;
        private bool _UpdatePending;

        // PORTED_RVA: 0x9039f40
        private void Awake()
        {
            _ScrollRectProxy = transform.parent.GetComponentInParent<global::frame8.Logic.Misc.Visual.UI.IScrollRectProxy>();
            if (_ScrollRectProxy == null)
                throw new global::Com.ForbiddenByte.OSA.Core.OSAException(GetType().Name + ": No IScrollRectProxy component found in parent");

            _Scrollbar = GetComponent<global::UnityEngine.UI.Scrollbar>();
            _ScrollbarPanelRT = _Scrollbar.transform as global::UnityEngine.RectTransform;
            _OneIfVert_ZeroIfHor = _ScrollRectProxy.IsHorizontal ? 0 : 1;
        }

        // PORTED_RVA: 0x903a164
        private void OnEnable()
        {
            _UpdatePending = false;
        }

        // PORTED_RVA: 0x903a16c
        public void OnScrollbarSizeChanged()
        {
            StartCoroutine(UpdateSize());
        }

        // PORTED_RVA: 0x903a18c
        private global::System.Collections.IEnumerator UpdateSize()
        {
            while (_UpdatePending)
                yield return null;

            _UpdatePending = true;
            yield return null;

            if (getItemsCountFunc == null)
                throw new global::Com.ForbiddenByte.OSA.Core.OSAException(GetType().Name + "getItemsCountFunc==null. Please specify a count provider");

            _UpdatePending = true;
            int count = getItemsCountFunc();
            if (count > MAX_COUNT)
                throw new global::Com.ForbiddenByte.OSA.Core.OSAException(GetType().Name + ": count is " + count + ". Bigger than MAX_COUNT=" + MAX_COUNT + ". Are you sure you want to use a discrete scrollbar?");

            Rebuild(count);
            _UpdatePending = false;
        }

        // PORTED_RVA: 0x903a220
        public void Rebuild(int numSlots)
        {
            slotPrefab.gameObject.SetActive(true);
            if (slots != null)
            {
                for (int i = 0; i < slots.Length; ++i)
                    global::UnityEngine.Object.Destroy(slots[i].gameObject);
            }

            slots = new global::UnityEngine.RectTransform[numSlots];
            float totalSize = _ScrollbarPanelRT.rect.size[_OneIfVert_ZeroIfHor];
            float slotSize = totalSize / numSlots;
            var edge = _OneIfVert_ZeroIfHor == 1 ? global::UnityEngine.RectTransform.Edge.Top : global::UnityEngine.RectTransform.Edge.Left;

            for (int i = 0; i < numSlots; ++i)
            {
                var rt = global::UnityEngine.Object.Instantiate(slotPrefab.gameObject).GetComponent<global::UnityEngine.RectTransform>();
                slots[i] = rt;
                rt.SetParent(slotsParent, false);
                rt.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(edge, i * slotSize, slotSize);
                int copyOfI = i;
                rt.GetComponentInChildren<global::UnityEngine.UI.Button>().onClick.AddListener(() =>
                {
                    if (OnSlotSelected != null)
                        OnSlotSelected.Invoke(copyOfI);
                });
            }

            slotPrefab.gameObject.SetActive(false);
        }

        // PORTED_RVA: 0x903a5f8
        public DiscreteScrollbar()
        {
        }
    }
}
