// PORTED_CLASS: OneP.InfinityScrollView.InfinityScrollView`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.UI.InfinityScrollView.Script;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace OneP.InfinityScrollView
{
    public abstract class InfinityScrollView<T> : MonoBehaviour, IInfinityScrollView where T : InfinityBaseItem
    {
        [Header("Setting Reference object")]
        public T Prefab;
        public ScrollRect ScrollRect;
        public RectTransform Content;

        [Header("Setting For Custom Scroll View")]
        public InfinityType type;
        public VerticalType VerticalType;
        public HorizontalType HorizontalType;
        public DetemineLocationType LocationType;
        public float OverrideX;
        public float OverrideY;
        public float ExtraContentLength;
        public float TopPadding;
        public float LeftPadding;
        public float RightPadding;

        [Header("Setting For Custom Data")]
        public float itemSize = 100f;
        public int ItemGenerate = 10;
        public int TotalNumberItem = 100;

        [Header("Setting if want to skip some index item")]
        public List<int> list_skip_Index = new List<int>();
        public List<T> ListSkipObject = new List<T>();
        public int SkipItemHeight;

        [Header("flat check auto setup references")]
        public bool isAutoLinking = true;
        public bool isOverrideSettingScrollbar = true;
        public bool SetupOnAwake = true;

        private List<T> _itemsList = new List<T>();
        protected T[] _arrayCurrent;
        private int _cacheOld = -1;
        private bool _isInit;
        private GameManager _manager;
        private ICollection _collection;

        public List<T> ItemsList
        {
            // PORTED_RVA: 0x6cc618c
            get => _itemsList;
        }

        // PORTED_RVA: 0x6cc6194
        // PORTED_RVA: 0x6cc619c
        public object ViewModel { get; set; }

        // PORTED_RVA: 0x6cc7ee0
        protected InfinityScrollView()
        {
            LocationType = DetemineLocationType.OverrideLocation;
            TopPadding = 60f;
        }

        // PORTED_RVA: 0x6cc61a4
        private void Awake()
        {
            if (SetupOnAwake)
            {
                SetScroll(GetComponent<ScrollRect>());
                AttachCurrentScroll();
                ContentSetup();
            }
        }

        // PORTED_RVA: 0x6cc6244
        public float GetScrollWidth()
        {
            if (Content != null)
            {
                return Content.GetWidth();
            }

            return 0f;
        }

        // PORTED_RVA: 0x6cc62c4
        public void FitElementsWidth()
        {
            foreach (T item in _itemsList)
            {
                item.FitWidth();
            }
        }

        // PORTED_RVA: 0x6cc63b8
        public void SetCollection(GameManager manager, ICollection collection)
        {
            _manager = manager;
            _collection = collection;
        }

        // PORTED_RVA: 0x6cc63e8
        public ICollection GetCollection()
        {
            return _collection;
        }

        // PORTED_RVA: 0x6cc63f0
        public void Setup(int numberItem)
        {
            Vector3 currentPos = GetCurrentScrollPosition();
            TotalNumberItem = numberItem < 0 ? 0 : numberItem;
            DisposeItems();
            ContentSetup();
            SetCurrentScrollPosition(currentPos);
            _cacheOld = -1;
            UpdateByScrollPosition();
            OnSetup();
        }

        // PORTED_RVA: 0x6cc64b0
        public void DisposeItems()
        {
            foreach (T item in _itemsList)
            {
                item.Dispose();
            }
        }

        // PORTED_RVA: 0x6cc65a8
        private void ClearCacheOld()
        {
            _cacheOld = -1;
        }

        // PORTED_RVA: 0x6cc65b4
        protected virtual Vector3 GetCurrentScrollPosition()
        {
            if (Content == null)
            {
                return Vector3.zero;
            }

            return Content.anchoredPosition;
        }

        // PORTED_RVA: 0x6cc6670
        private void SetCurrentScrollPosition(Vector3 position)
        {
            if (Content != null)
            {
                Content.anchoredPosition = position;
            }
        }

        // PORTED_RVA: 0x6cc6710
        public void ReloadAllCurrentItems()
        {
            for (int i = 0; i < _arrayCurrent.Length; i++)
            {
                T item = _arrayCurrent[i];
                if (item != null)
                {
                    item.Reload(item.Index);
                }
            }
        }

        // PORTED_RVA: 0x6cc67d8
        private void ContentSetup()
        {
            if (!Prefab)
            {
                return;
            }

            SetContentSize(TotalNumberItem);
            _arrayCurrent = new T[TotalNumberItem];
            Vector2 anchoredPos = Content.anchoredPosition;
            anchoredPos.y = 0f;
            Content.anchoredPosition = anchoredPos;

            for (int i = 0; i < ItemGenerate; i++)
            {
                T item;
                if (!_isInit)
                {
                    if (i >= TotalNumberItem)
                    {
                        continue;
                    }

                    item = Instantiate(Prefab, Content.transform);
                    item.Go.name = "item_" + i;
                    item.RectTransform.localScale = Vector3.one;
                    item.Init(this, _manager, _collection);
                    _itemsList.Add(item);

                    if (type == InfinityType.Horizontal)
                    {
                        RectTransform rt = item.RectTransform;
                        if (rt != null)
                        {
                            float pivotY = rt.pivot.y;
                            if (HorizontalType == HorizontalType.RigthToLeft)
                            {
                                rt.anchorMin = new Vector2(1f, rt.anchorMin.y);
                                rt.anchorMax = new Vector2(1f, rt.anchorMax.y);
                                rt.pivot = new Vector2(1f, pivotY);
                            }
                            else
                            {
                                rt.pivot = new Vector2(0f, pivotY);
                            }
                        }
                    }
                    else if (type == InfinityType.Vertical)
                    {
                        RectTransform rt = item.RectTransform;
                        if (rt != null)
                        {
                            float pivotX = rt.pivot.x;
                            if (VerticalType == VerticalType.BottomToTop)
                            {
                                rt.anchorMin = new Vector2(rt.anchorMin.x, 0f);
                                rt.anchorMax = new Vector2(rt.anchorMax.x, 0f);
                                rt.pivot = new Vector2(pivotX, 0f);
                            }
                            else
                            {
                                rt.pivot = new Vector2(pivotX, 1f);
                            }
                        }
                    }
                }
                else
                {
                    if (i >= TotalNumberItem)
                    {
                        _itemsList[i].SetActive(false);
                        continue;
                    }

                    item = _itemsList[i];
                    item.SetActive(true);
                }

                Reload(item, i);
                _arrayCurrent[i] = item;
            }

            _isInit = true;

            int extraOffsetCount = 0;
            for (int i = 0; i < list_skip_Index.Count; i++)
            {
                if (i < ListSkipObject.Count && ListSkipObject[i] != null)
                {
                    int skipIndex = list_skip_Index[i];
                    if (skipIndex >= TotalNumberItem)
                    {
                        skipIndex = TotalNumberItem;
                    }

                    Vector3 localScale = ListSkipObject[i].transform.localScale;
                    if (!ListSkipObject[i].Go.activeInHierarchy)
                    {
                        T instantiated = Instantiate(ListSkipObject[i]);
                        instantiated.SetActive(true);
                        ListSkipObject[i] = instantiated;
                    }

                    ListSkipObject[i].RectTransform.SetParent(Content.transform);
                    ListSkipObject[i].RectTransform.localScale = localScale;

                    if (type == InfinityType.Horizontal)
                    {
                        RectTransform rt = ListSkipObject[i].RectTransform;
                        if (rt != null)
                        {
                            float pivotY = rt.pivot.y;
                            if (HorizontalType == HorizontalType.RigthToLeft)
                            {
                                rt.anchorMin = new Vector2(1f, rt.anchorMin.y);
                                rt.anchorMax = new Vector2(1f, rt.anchorMax.y);
                                rt.pivot = new Vector2(1f, pivotY);
                            }
                            else
                            {
                                rt.pivot = new Vector2(0f, pivotY);
                            }
                        }
                    }
                    else if (type == InfinityType.Vertical)
                    {
                        RectTransform rt = ListSkipObject[i].RectTransform;
                        if (rt != null)
                        {
                            float pivotX = rt.pivot.x;
                            if (VerticalType == VerticalType.BottomToTop)
                            {
                                rt.anchorMin = new Vector2(rt.anchorMin.x, 0f);
                                rt.anchorMax = new Vector2(rt.anchorMax.x, 0f);
                                rt.pivot = new Vector2(pivotX, 0f);
                            }
                            else
                            {
                                rt.pivot = new Vector2(pivotX, 1f);
                            }
                        }
                    }

                    Vector3 initPos = Vector3.zero;
                    if (LocationType == DetemineLocationType.BaseOnObjectCreate)
                    {
                        if (_itemsList.Count > 0 && _itemsList[0] != null)
                        {
                            initPos = _itemsList[0].transform.localPosition;
                        }
                    }
                    else
                    {
                        initPos = new Vector3(OverrideX, OverrideY, 0f);
                    }

                    ListSkipObject[i].transform.localPosition = GetLocationAppear(initPos, skipIndex + extraOffsetCount) - getSkipOffset(i);
                    extraOffsetCount++;
                }
            }
        }

        // PORTED_RVA: 0x6cc7254
        private Vector3 getSkipOffset(int index)
        {
            float offset = (SkipItemHeight - itemSize) * index;
            if (type == InfinityType.Vertical)
            {
                return new Vector3(0f, offset, 0f);
            }

            return new Vector3(offset, 0f, 0f);
        }

        // PORTED_RVA: 0x6cc7288
        private void ChangeContentSize()
        {
            SetContentSize(TotalNumberItem);
        }

        // PORTED_RVA: 0x6cc7294
        protected void SetContentSize(int numberItem, float customOffset = 0f)
        {
            float skipOffset = (SkipItemHeight - itemSize) * list_skip_Index.Count;
            if (type == InfinityType.Vertical)
            {
                int baseSize = (int)(TopPadding + itemSize * (list_skip_Index.Count + numberItem));
                Assets.Core.Extensions.RectTransformExtensions.SetHeight(Content, baseSize + skipOffset + customOffset);
            }
            else
            {
                int baseSize = (int)(LeftPadding + RightPadding + itemSize * (list_skip_Index.Count + numberItem));
                Assets.Core.Extensions.RectTransformExtensions.SetWidth(Content, baseSize + skipOffset + customOffset);
            }
        }

        // PORTED_RVA: 0x6cc73b0
        private float GetContentSize()
        {
            if (type == InfinityType.Vertical)
            {
                return Content.GetHeight();
            }

            return Content.GetWidth();
        }

        // PORTED_RVA: 0x6cc73c8
        public int GetLocationWithSkip(int index)
        {
            int result = index;
            for (int i = 0; i < list_skip_Index.Count; i++)
            {
                if (list_skip_Index[i] <= index)
                {
                    result++;
                }
            }

            return result;
        }

        // PORTED_RVA: 0x6cc7468
        public int GetIndexRejectSkip(int index)
        {
            int result = index;
            for (int i = 0; i < list_skip_Index.Count; i++)
            {
                if (list_skip_Index[i] <= index)
                {
                    result--;
                }
            }

            return result < 0 ? 0 : result;
        }

        // PORTED_RVA: 0x6cc750c
        public void SetScroll(ScrollRect scrollRect)
        {
            DetachCurrentScroll();
            ScrollRect = scrollRect;
        }

        // PORTED_RVA: 0x6cc7548
        public void AttachCurrentScroll()
        {
            DetachCurrentScroll();
            if (ScrollRect != null)
            {
                ScrollRect.onValueChanged.AddListener(OnScrollChange);
            }

            OnAttachScroll();
        }

        // PORTED_RVA: 0x6cc7634
        public void DetachCurrentScroll()
        {
            if (ScrollRect != null)
            {
                ScrollRect.onValueChanged.RemoveAllListeners();
            }

            OnDetachScroll();
        }

        // PORTED_RVA: 0x6cc76c8
        private void DisposeScroll()
        {
            DetachCurrentScroll();
            ScrollRect = null;
        }

        // PORTED_RVA: 0x6cc76e8
        public void OnScrollChange(Vector2 vec)
        {
            UpdateByScrollPosition();
        }

        // PORTED_RVA: 0x6cc76f8
        public void UpdateByScrollPosition()
        {
            if (_arrayCurrent == null || _arrayCurrent.Length <= 0)
            {
                return;
            }

            int index = GetIndexRejectSkip(GetCurrentIndex());
            OnUpdateByScrollPosition(index);
            if (_cacheOld == index)
            {
                return;
            }

            _cacheOld = index;
            if (FixFastReload(index))
            {
                return;
            }

            T currentItem = _arrayCurrent[index];
            if (currentItem == null)
            {
                int swapIndex = index + ItemGenerate;
                if (swapIndex > TotalNumberItem - 1)
                {
                    return;
                }

                T swapItem = _arrayCurrent[swapIndex];
                if (swapItem == null)
                {
                    return;
                }

                _arrayCurrent[swapIndex] = currentItem;
                _arrayCurrent[index] = swapItem;
            }
            else
            {
                int prevIndex = index - 1;
                if (prevIndex < 0)
                {
                    return;
                }

                T prevItem = _arrayCurrent[prevIndex];
                if (prevItem == null)
                {
                    return;
                }

                int swapIndex = prevIndex + ItemGenerate;
                if (swapIndex > TotalNumberItem - 1)
                {
                    return;
                }

                T swapItem = _arrayCurrent[swapIndex];
                if (swapItem != null)
                {
                    return;
                }

                _arrayCurrent[swapIndex] = prevItem;
                _arrayCurrent[prevIndex] = swapItem;
            }

            Reload(_arrayCurrent[index], index);
        }

        // PORTED_RVA: 0x6cc79b8
        protected virtual void OnUpdateByScrollPosition(int index)
        {
        }

        // PORTED_RVA: 0x6cc79bc
        protected virtual void OnAttachScroll()
        {
        }

        // PORTED_RVA: 0x6cc79c0
        protected virtual void OnDetachScroll()
        {
        }

        // PORTED_RVA: 0x6cc79c4
        protected virtual void OnSetup()
        {
        }

        // PORTED_RVA: 0x6cc79c8
        public bool FixFastReload(int index)
        {
            bool needFix = false;
            for (int i = index + 1; i < index - 1 + ItemGenerate; i++)
            {
                if (i >= TotalNumberItem)
                {
                    continue;
                }

                T item = _arrayCurrent[i];
                if (item == null || !item.name.Equals("item_" + i))
                {
                    needFix = true;
                    break;
                }
            }

            if (!needFix)
            {
                return false;
            }

            for (int i = 0; i < TotalNumberItem; i++)
            {
                _arrayCurrent[i] = null;
            }

            int start = index + ItemGenerate > TotalNumberItem ? TotalNumberItem - ItemGenerate : index;
            for (int i = 0; i < ItemGenerate; i++)
            {
                int targetIndex = start + i;
                _arrayCurrent[targetIndex] = _itemsList[i];
                Reload(_arrayCurrent[targetIndex], targetIndex);
            }

            return true;
        }

        // PORTED_RVA: 0x6cc7c2c
        protected void Reload(InfinityBaseItem itemGeneric, int indexReload)
        {
            itemGeneric.RectTransform.name = "item_" + indexReload;
            UpdateItemPosition(itemGeneric, indexReload);
            itemGeneric.Reload(indexReload);
        }

        // PORTED_RVA: 0x6cc7d08
        public void UpdateItemPosition(InfinityBaseItem itemGeneric, int index, float customOffset = 0f)
        {
            RectTransform rt = itemGeneric.RectTransform;
            int loc = GetLocationWithSkip(index);
            Vector2 initVec = LocationType == DetemineLocationType.BaseOnObjectCreate
                ? (Vector2)rt.localPosition
                : new Vector2(OverrideX, OverrideY);
            rt.localPosition = GetLocationAppear(initVec, loc, customOffset);
        }

        // PORTED_RVA: 0x6cc7d98
        private Vector3 GetLocationAppear(Vector2 initVec, int location, float customOffset = 0f)
        {
            if (type == InfinityType.Vertical)
            {
                float y = VerticalType == VerticalType.TopToBottom
                    ? -itemSize * location - TopPadding
                    : itemSize * location + TopPadding;
                return new Vector3(initVec.x + LeftPadding + RightPadding, y + customOffset, 0f);
            }
            else
            {
                float x = HorizontalType == HorizontalType.LeftToRight
                    ? itemSize * location + LeftPadding
                    : -itemSize * location - RightPadding;
                return new Vector3(x + customOffset, initVec.y + TopPadding, 0f);
            }
        }

        // PORTED_RVA: 0x6cc7e20
        protected int GetCurrentIndex()
        {
            float val;
            if (type == InfinityType.Vertical)
            {
                if (VerticalType == VerticalType.TopToBottom)
                {
                    val = (Content.anchoredPosition.y - TopPadding) / itemSize;
                }
                else
                {
                    val = (TopPadding - Content.anchoredPosition.y) / itemSize;
                }
            }
            else
            {
                if (HorizontalType == HorizontalType.LeftToRight)
                {
                    val = (-Content.anchoredPosition.x - LeftPadding) / itemSize;
                }
                else
                {
                    val = (Content.anchoredPosition.x + RightPadding) / itemSize;
                }
            }

            int idx = val == float.PositiveInfinity ? 0 : (int)val;
            if (idx < 0)
            {
                idx = 0;
            }

            int max = TotalNumberItem - 1;
            return idx < max ? idx : max;
        }
    }
}
