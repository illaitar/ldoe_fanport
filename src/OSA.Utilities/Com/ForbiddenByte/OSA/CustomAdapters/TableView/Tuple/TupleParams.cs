// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Tuple.TupleParams
using System;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using UnityEngine;
using UnityEngine.UI;

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Tuple
{
    [Serializable]
    public class TupleParams : BaseParamsWithPrefab
    {
        [SerializeField]
        private RectTransform _EdgeDragger;
        [SerializeField]
        private TableResizingMode _ResizingMode;

        public RectTransform EdgeDragger
        {
            // PORTED_RVA: 0x9045614
            get => _EdgeDragger;
            // PORTED_RVA: 0x904561c
            set => _EdgeDragger = value;
        }

        public TableResizingMode ResizingMode
        {
            // PORTED_RVA: 0x9045624
            get => _ResizingMode;
            // PORTED_RVA: 0x904562c
            set => _ResizingMode = value;
        }

        // PORTED_RVA: 0x9045634
        public override void InitIfNeeded(IOSA iAdapter)
        {
            if (ItemPrefab == null || !ItemPrefab.gameObject.activeInHierarchy)
                throw new OSAException("A Tuple's value prefab should be non-null, and a scene object (i.e. not directly assigned from project view) active in hierarchy.This error may be caused by the Tuple prefab itself not being an object present in scene");

            base.InitIfNeeded(iAdapter);

            var tupleAdapter = iAdapter as ITupleAdapter;
            if (tupleAdapter == null)
                throw new OSAException(typeof(TupleParams).Name + ": No script implementing " + typeof(ITupleAdapter).Name + " found on TuplePrefab");

            InitResizingNeeded(tupleAdapter);
            AssertValidWidthHeight(ItemPrefab);

            if (ContentPadding.left == -1 || ContentPadding.right == -1 || ContentPadding.top == -1 || ContentPadding.bottom == -1)
                throw new OSAException(typeof(TupleParams).Name + ": A Tuple's ContentPadding isn't allowed to have negative components in any direction. Set them to zero or positive values");

            if (Navigation.Enabled)
            {
                Debug.Log(typeof(TupleParams).Name + ": Navigation.Enabled is true, but this is not yet supported with a TupleAdapter. Setting back to false...");
                Navigation.Enabled = false;
            }
        }

        // PORTED_RVA: 0x90459dc
        private bool InitResizingNeeded(ITupleAdapter tupleAdapter)
        {
            var tupleParams = tupleAdapter.TupleParameters;
            var valuePrefab = tupleParams.ItemPrefab;
            var csf = valuePrefab.GetComponent<ContentSizeFitter>();
            var lg = valuePrefab.GetComponent<LayoutGroup>();

            if (_ResizingMode == TableResizingMode.AUTO_FIT_TUPLE_CONTENT)
            {
                if (_EdgeDragger && _EdgeDragger.gameObject.activeSelf)
                    _EdgeDragger.gameObject.SetActive(false);

                if (tupleParams.ItemTransversalSize != -1f)
                {
                    Debug.Log(typeof(TupleParams).Name + ": ItemTransversalSize needs to be -1, because ResizingMode is " + _ResizingMode + ". To avoid this message, manually set it in inspector");
                    tupleParams.ItemTransversalSize = -1f;
                }

                if (!csf)
                    csf = valuePrefab.gameObject.AddComponent<ContentSizeFitter>();

                csf.horizontalFit = tupleAdapter.IsHorizontal ? ContentSizeFitter.FitMode.Unconstrained : ContentSizeFitter.FitMode.PreferredSize;
                csf.verticalFit = tupleAdapter.IsHorizontal ? ContentSizeFitter.FitMode.PreferredSize : ContentSizeFitter.FitMode.Unconstrained;
                csf.enabled = false;
            }
            else
            {
                if (_EdgeDragger && !_EdgeDragger.gameObject.activeSelf)
                    _EdgeDragger.gameObject.SetActive(true);

                if (tupleParams.ItemTransversalSize == -1f)
                {
                    Debug.Log(typeof(TupleParams).Name + ": ItemTransversalSize set to -1 is not supported, because ResizingMode is not " + TableResizingMode.AUTO_FIT_TUPLE_CONTENT + ". To avoid this message, manually set it to something else in inspector");
                    tupleParams.ItemTransversalSize = 0f;
                }

                if (csf && csf.enabled)
                {
                    Debug.Log(typeof(TupleParams).Name + ": Found enabled ContentSizeFitter on tuple's value prefab, but ResizingMode is not " + TableResizingMode.AUTO_FIT_TUPLE_CONTENT + ". Disabling ContentSizeFitter...");
                    csf.enabled = false;
                }
            }

            if (_ResizingMode == TableResizingMode.NONE)
            {
                if (lg && lg.enabled)
                {
                    lg.enabled = false;
                    Debug.Log(typeof(TupleParams).Name + ": Found enabled LayoutGroup on tuple's value prefab, but ResizingMode is " + _ResizingMode + ". Disabling LayoutGroup...");
                }

                foreach (RectTransform ch in valuePrefab)
                {
                    var chLG = ch.GetComponent<LayoutGroup>();
                    if (chLG)
                        chLG.enabled = false;
                    var chLE = ch.GetComponent<LayoutElement>();
                    if (chLE)
                        chLE.enabled = false;
                }
            }
            else
            {
                if (lg && !lg.enabled)
                    lg.enabled = true;

                foreach (RectTransform ch in valuePrefab)
                {
                    var chLG = ch.GetComponent<LayoutGroup>();
                    if (chLG)
                        chLG.enabled = true;
                    var chLE = ch.GetComponent<LayoutElement>();
                    if (chLE)
                        chLE.enabled = true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x9046790
        public TupleParams()
        {
        }
    }
}
