// PORTED_CLASS: Client.UI.Common.Scroll.ScrollToTargetController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game;
using Assets.Core.Models.Description;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI.Common.Scroll
{
    public class ScrollToTargetController : ControllerBase
    {
        [SerializeField]
        private Button _previousButton;

        [SerializeField]
        private Button _nextButton;

        [SerializeField]
        private ScrollRect _scrollRect;

        [SerializeField]
        private float _speed;

        public bool HorizontalScroll;
        public bool VerticalScroll;
        public Action<int, int> CurrentIndexChanged;

        private IList<int> _targetIndexes;
        private List<GameObject> _items;
        private Dictionary<int, RectTransform> _itemRects;
        private Coroutine _delayedCheck;
        private Coroutine _scrollAnimation;
        private int _currentPrevIndex;
        private int _currentNextIndex;
        private RectTransform _nextItem;
        private RectTransform _prevItem;

        // PORTED_RVA: 0x48efad8
        public void Init(IList<int> targetIndexes, List<GameObject> items)
        {
            _currentPrevIndex = 0;
            _currentNextIndex = 0;
            _items = items;
            _targetIndexes = targetIndexes;
            _delayedCheck = StartCoroutine(DelayedCheck());
            Attach();
        }

        // PORTED_RVA: 0x48efd80
        public override void Dispose()
        {
            StopAnimation();
            if (_delayedCheck != null)
            {
                StopCoroutine(_delayedCheck);
                _delayedCheck = null;
            }
            Detach();
            _items = null;
        }

        // PORTED_RVA: 0x48efdd8
        public void StopAnimation()
        {
            if (_scrollAnimation != null)
            {
                StopCoroutine(_scrollAnimation);
                _scrollAnimation = null;
            }
        }

        // PORTED_RVA: 0x48efbb4
        private void Attach()
        {
            if (_nextButton != null)
            {
                _nextButton.onClick.AddListener(handler_OnNextButtonClick);
            }
            if (_previousButton != null)
            {
                _previousButton.onClick.AddListener(handler_OnPrevButtonClick);
            }
            _scrollRect.onValueChanged.AddListener(handler_scrollChange);
        }

        // PORTED_RVA: 0x48efe1c
        private void Detach()
        {
            if (_nextButton != null)
            {
                _nextButton.onClick.RemoveListener(handler_OnNextButtonClick);
            }
            if (_previousButton != null)
            {
                _previousButton.onClick.RemoveListener(handler_OnPrevButtonClick);
            }
            _scrollRect.onValueChanged.RemoveListener(handler_scrollChange);
        }

        // PORTED_RVA: 0x48effe8
        private IEnumerator AnimationScrollTo(Vector2 targetSpellPositionSelector, Action action)
        {
            float elapsed = 0f;
            while ((_scrollRect.content.anchoredPosition - targetSpellPositionSelector).sqrMagnitude > 0.001)
            {
                elapsed += Time.deltaTime;
                _scrollRect.content.anchoredPosition = Vector2.Lerp(
                    _scrollRect.content.anchoredPosition,
                    targetSpellPositionSelector,
                    elapsed * _speed);
                yield return new WaitForEndOfFrame();
            }
            StopAnimation();
            action?.Invoke();
        }

        // PORTED_RVA: 0x48f008c
        private Vector2 CalcScrollPosition(RectTransform target)
        {
            float viewportWidth = _scrollRect.viewport.rect.width;
            RectTransform content = _scrollRect.content;
            float contentWidth = content.rect.width;
            float targetX = target.anchoredPosition.x;
            float halfViewport = viewportWidth * 0.5f;
            float clamped = Math.Min(Math.Max(targetX, halfViewport), contentWidth - halfViewport);
            return new Vector2(halfViewport - clamped, content.anchoredPosition.y);
        }

        // PORTED_RVA: 0x48f019c
        private void handler_OnNextButtonClick()
        {
            if (_nextItem != null)
            {
                Vector2 targetPosition = CalcScrollPosition(_nextItem);
                _scrollAnimation = StartCoroutine(AnimationScrollTo(targetPosition, delegate
                {
                    CheckBounds();
                }));
            }
        }

        // PORTED_RVA: 0x48f02a4
        private void handler_OnPrevButtonClick()
        {
            if (_prevItem != null)
            {
                Vector2 targetPosition = CalcScrollPosition(_prevItem);
                _scrollAnimation = StartCoroutine(AnimationScrollTo(targetPosition, delegate
                {
                    CheckBounds();
                }));
            }
        }

        // PORTED_RVA: 0x48efb40
        private IEnumerator DelayedCheck()
        {
            yield return new WaitForEndOfFrame();
            _itemRects = new DebugDictionary<int, RectTransform>();
            foreach (int index in _targetIndexes)
            {
                _itemRects[index] = _items[index].GetComponent<RectTransform>();
            }
            CheckBounds();
        }

        // PORTED_RVA: 0x48f03ac
        private void CheckBounds()
        {
            _nextItem = null;
            _prevItem = null;
            if (_scrollAnimation != null)
            {
                return;
            }
            int prevIndex = _currentPrevIndex;
            int nextIndex = _currentNextIndex;
            float maxBefore = float.MinValue;
            float minAfter = float.MaxValue;
            foreach (KeyValuePair<int, RectTransform> pair in _itemRects)
            {
                if (pair.Value == null)
                {
                    continue;
                }
                if (HorizontalScroll)
                {
                    float pos = pair.Value.anchoredPosition.x + _scrollRect.content.anchoredPosition.x;
                    if (pos < 0f && pos > maxBefore)
                    {
                        _prevItem = pair.Value;
                        prevIndex = pair.Key;
                        maxBefore = pos;
                    }
                    if (pos > _scrollRect.viewport.rect.width && pos < minAfter)
                    {
                        _nextItem = pair.Value;
                        nextIndex = pair.Key;
                        minAfter = pos;
                    }
                }
                else if (VerticalScroll)
                {
                    float pos = pair.Value.anchoredPosition.y + _scrollRect.content.anchoredPosition.y;
                    if (pos < 0f && pos > maxBefore)
                    {
                        _prevItem = pair.Value;
                        prevIndex = pair.Key;
                        maxBefore = pos;
                    }
                    if (pos > _scrollRect.viewport.rect.height && pos < minAfter)
                    {
                        _nextItem = pair.Value;
                        nextIndex = pair.Key;
                        minAfter = pos;
                    }
                }
            }
            if (_nextButton != null)
            {
                if (_nextItem != null)
                {
                    if (!_nextButton.gameObject.activeSelf)
                    {
                        _nextButton.gameObject.SetActive(true);
                    }
                }
                else if (_nextButton.gameObject.activeSelf)
                {
                    _nextButton.gameObject.SetActive(false);
                }
            }
            if (_previousButton != null)
            {
                if (_prevItem != null)
                {
                    if (!_previousButton.gameObject.activeSelf)
                    {
                        _previousButton.gameObject.SetActive(true);
                    }
                }
                else if (_previousButton.gameObject.activeSelf)
                {
                    _previousButton.gameObject.SetActive(false);
                }
            }
            if (_currentNextIndex != nextIndex || _currentPrevIndex != prevIndex)
            {
                _currentPrevIndex = prevIndex;
                _currentNextIndex = nextIndex;
                CurrentIndexChanged(prevIndex, nextIndex);
            }
        }

        // PORTED_RVA: 0x48f09b0
        private void handler_scrollChange(Vector2 value)
        {
            CheckBounds();
        }

        // PORTED_RVA: 0x48f09b4
        public ScrollToTargetController()
        {
        }
    }
}
